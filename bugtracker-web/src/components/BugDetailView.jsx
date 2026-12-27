import { useCallback, useEffect, useState } from 'react';
import api, { errorMessage } from '../api/axiosClient';
import { useBugHub } from '../api/useBugHub';
import { formatDate, SEVERITY, STATUS } from '../labels';

const TYPE_LABEL = { TestFeedback: 'Test geri bildirimi', StatusChange: 'Hareket', Comment: 'Yorum' };

export default function BugDetailView({ bugId, user, onBack }) {
  const [bug, setBug] = useState(null);
  const [releases, setReleases] = useState([]);
  const [developers, setDevelopers] = useState([]);
  const [fixedInReleaseId, setFixedInReleaseId] = useState('');
  const [note, setNote] = useState('');
  const [text, setText] = useState('');
  const [error, setError] = useState('');

  const load = useCallback(() => {
    api.get(`/bugs/${bugId}`).then((res) => setBug(res.data)).catch((err) => setError(errorMessage(err)));
  }, [bugId]);

  useEffect(load, [load]);

  const projectId = bug?.projectId;
  useEffect(() => {
    if (!projectId) return;
    api.get('/projects')
      .then((res) => setReleases(res.data.find((p) => p.id === projectId)?.releases ?? []))
      .catch((err) => setError(errorMessage(err)));
  }, [projectId, bug?.status]);

  useEffect(() => {
    if (user.role !== 'ADMIN') return;
    api.get('/users')
      .then((res) => setDevelopers(res.data.filter((u) => u.role === 'DEVELOPER')))
      .catch((err) => setError(errorMessage(err)));
  }, [user.role]);

  // Aynı yorum iki kez gelirse (HTTP yanıtı + canlı olay) bir kez eklenir
  const addComment = (comment) =>
    setBug((current) => !current || current.comments.some((c) => c.id === comment.id)
      ? current
      : { ...current, comments: [...current.comments, comment] });

  // Canlı: yeni yorum anında eklenir; durum değişince kayıt yeniden okunur
  useBugHub({ bugId, events: { CommentAdded: addComment, BugUpdated: load }, onSync: load });

  const run = async (action) => {
    setError('');
    try {
      await action();
    } catch (err) {
      setError(errorMessage(err));
    }
  };

  const changeStatus = (status) => run(async () => {
    const res = await api.patch(`/bugs/${bugId}/status`, {
      status,
      note: note.trim() || null,
      fixedInReleaseId: fixedInReleaseId ? Number(fixedInReleaseId) : null,
    });
    setBug(res.data);
    setNote('');
  });

  const assign = (developerId) => run(async () => {
    const res = await api.patch(`/bugs/${bugId}/assignee`, { developerId: Number(developerId) });
    setBug(res.data);
  });

  const sendComment = (e) => {
    e.preventDefault();
    run(async () => {
      const res = await api.post(`/bugs/${bugId}/comments`, { text });
      addComment(res.data);
      setText('');
    });
  };

  const back = <button className="ikincil" onClick={onBack}>‹ Listeye dön</button>;
  if (!bug) return <>{back}{error && <p className="hata">{error}</p>}</>;

  return (
    <section>
      {back}
      <div className="kutu">
        <h2>{bug.projectCode}-{bug.id} · {bug.title}</h2>
        <p>
          <span className={`etiket ${bug.severity}`}>{SEVERITY[bug.severity]}</span>{' '}
          <strong>{STATUS[bug.status]}</strong>
        </p>
        <dl>
          <dt>Bulunduğu sürüm</dt><dd>{bug.foundInVersion}</dd>
          <dt>Çözüldüğü sürüm</dt><dd>{bug.fixedInVersion || '-'}</dd>
          <dt>Bildiren</dt><dd>{bug.reporterName}</dd>
          <dt>Geliştirici</dt><dd>{bug.assigneeName || 'Atanmadı'}</dd>
          <dt>Ortam</dt><dd>{bug.environment}</dd>
          <dt>Açıklama</dt><dd>{bug.description}</dd>
          <dt>Tekrarlama adımları</dt><dd>{bug.stepsToReproduce}</dd>
        </dl>

        {user.role === 'ADMIN' && bug.status !== 'Closed' && (
          <select value={bug.assigneeId ?? ''} onChange={(e) => e.target.value && assign(e.target.value)} aria-label="Geliştirici ata">
            <option value="">Geliştirici ata</option>
            {developers.map((d) => <option key={d.id} value={d.id}>{d.fullName}</option>)}
          </select>
        )}
        {user.role === 'DEVELOPER' && !bug.assigneeId && bug.status !== 'Closed' && (
          <button className="ikincil" onClick={() => assign(user.userId)}>Bana ata</button>
        )}
      </div>

      {error && <p className="hata">{error}</p>}

      {bug.allowedStatuses.length > 0 && (
        <div className="kutu">
          <h3>Durumu değiştir</h3>
          {bug.allowedStatuses.includes('ReadyForTest') && (
            <label>Çözüm sürümü (teste gönderirken)
              <select value={fixedInReleaseId} onChange={(e) => setFixedInReleaseId(e.target.value)}>
                <option value="">Seçin</option>
                {releases.map((r) => <option key={r.id} value={r.id}>{r.version}</option>)}
              </select>
            </label>
          )}
          <label>Not (reddetme ve yeniden açmada zorunlu)
            <textarea value={note} onChange={(e) => setNote(e.target.value)} rows="2" />
          </label>
          <div className="satir sol">
            {bug.allowedStatuses.map((s) => <button key={s} onClick={() => changeStatus(s)}>{STATUS[s]}</button>)}
          </div>
        </div>
      )}

      <div className="kutu">
        <h3>Geçmiş ve geri bildirimler</h3>
        <ul className="akis">
          {bug.comments.map((c) => (
            <li key={c.id} className={c.type}>
              <small>{TYPE_LABEL[c.type]} · {c.authorName} · {formatDate(c.createdAt)}</small>
              <div>{c.type === 'StatusChange' ? c.text.replace(/\b[A-Z][A-Za-z]+\b/g, (w) => STATUS[w] ?? w) : c.text}</div>
            </li>
          ))}
          {bug.comments.length === 0 && <li>Henüz kayıt yok.</li>}
        </ul>
        {bug.status === 'Closed' ? (
          <p>Bu hata kapandı; yeni yorum eklenemez.</p>
        ) : (
          <form onSubmit={sendComment}>
            <textarea value={text} onChange={(e) => setText(e.target.value)} rows="2" maxLength="2000"
              placeholder="Yorum veya test geri bildirimi" required />
            <button type="submit">Gönder</button>
          </form>
        )}
      </div>
    </section>
  );
}

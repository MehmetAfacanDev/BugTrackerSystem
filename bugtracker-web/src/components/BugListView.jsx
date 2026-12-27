import { useCallback, useEffect, useState } from 'react';
import api, { errorMessage } from '../api/axiosClient';
import { useBugHub } from '../api/useBugHub';
import { SEVERITY, STATUS } from '../labels';

const PAGE_SIZE = 10;

export default function BugListView({ user, query, onQuery, onOpen, onNew }) {
  const [page, setPage] = useState(null);
  const [projects, setProjects] = useState([]);
  const [error, setError] = useState('');

  const load = useCallback(() => {
    const { pageNumber, status, projectId } = query;
    api.get('/bugs', { params: { pageNumber, pageSize: PAGE_SIZE, status: status || undefined, projectId: projectId || undefined } })
      .then((res) => { setPage(res.data); setError(''); })
      .catch((err) => setError(errorMessage(err)));
  }, [query]);

  useEffect(load, [load]);
  useEffect(() => {
    api.get('/projects').then((res) => setProjects(res.data)).catch((err) => setError(errorMessage(err)));
  }, []);

  // Yeni hata veya durum değişikliği: bulunulan sayfa yeniden çekilir
  useBugHub({ events: { BugCreated: load, BugListChanged: load }, onSync: load });

  const filter = (field) => (e) => onQuery({ ...query, [field]: e.target.value, pageNumber: 1 });

  return (
    <section>
      <div className="satir">
        <div className="satir">
          <select value={query.projectId} onChange={filter('projectId')} aria-label="Proje">
            <option value="">Tüm projeler</option>
            {projects.map((p) => <option key={p.id} value={p.id}>{p.name}</option>)}
          </select>
          <select value={query.status} onChange={filter('status')} aria-label="Durum">
            <option value="">Tüm durumlar</option>
            {Object.entries(STATUS).map(([key, text]) => <option key={key} value={key}>{text}</option>)}
          </select>
        </div>
        {user.role !== 'DEVELOPER' && <button onClick={onNew}>Yeni hata</button>}
      </div>

      {error && <p className="hata">{error}</p>}

      <div className="tablo">
        <table>
          <thead>
            <tr><th>No</th><th>Başlık</th><th>Önem</th><th>Durum</th><th>Sürüm</th><th>Geliştirici</th></tr>
          </thead>
          <tbody>
            {page?.items.map((b) => (
              <tr key={b.id}>
                <td>{b.projectCode}-{b.id}</td>
                <td><button className="baglanti" onClick={() => onOpen(b.id)}>{b.title}</button></td>
                <td><span className={`etiket ${b.severity}`}>{SEVERITY[b.severity]}</span></td>
                <td>{STATUS[b.status]}</td>
                <td>{b.foundInVersion}{b.fixedInVersion && ` → ${b.fixedInVersion}`}</td>
                <td>{b.assigneeName || '-'}</td>
              </tr>
            ))}
            {page?.items.length === 0 && <tr><td colSpan="6">Kayıt bulunamadı.</td></tr>}
          </tbody>
        </table>
      </div>

      {page && (
        <div className="satir orta">
          <button className="ikincil" disabled={!page.hasPreviousPage}
            onClick={() => onQuery({ ...query, pageNumber: query.pageNumber - 1 })}>‹ Geri</button>
          <span>Sayfa {page.pageNumber} / {Math.max(page.totalPages, 1)} ({page.totalCount} kayıt)</span>
          <button className="ikincil" disabled={!page.hasNextPage}
            onClick={() => onQuery({ ...query, pageNumber: query.pageNumber + 1 })}>İleri ›</button>
        </div>
      )}
    </section>
  );
}

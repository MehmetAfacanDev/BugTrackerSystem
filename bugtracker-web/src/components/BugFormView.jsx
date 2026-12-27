import { useEffect, useState } from 'react';
import api, { errorMessage } from '../api/axiosClient';
import { SEVERITY } from '../labels';

const EMPTY = {
  projectId: '', foundInReleaseId: '', title: '', description: '',
  stepsToReproduce: '', environment: '', severity: 'Medium',
};

// Kontrollü bileşenler: her alanın değeri state'te tutulur
export default function BugFormView({ onCancel, onCreated }) {
  const [form, setForm] = useState(EMPTY);
  const [projects, setProjects] = useState([]);
  const [error, setError] = useState('');
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    api.get('/projects').then((res) => setProjects(res.data)).catch((err) => setError(errorMessage(err)));
  }, []);

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value });
  const releases = projects.find((p) => p.id === Number(form.projectId))?.releases ?? [];

  const submit = async (e) => {
    e.preventDefault();
    setError('');
    setSaving(true);
    try {
      const res = await api.post('/bugs', {
        ...form,
        projectId: Number(form.projectId),
        foundInReleaseId: Number(form.foundInReleaseId),
      });
      onCreated(res.data.id);
    } catch (err) {
      setError(errorMessage(err));
      setSaving(false);
    }
  };

  return (
    <form className="kutu" onSubmit={submit}>
      <h2>Yeni hata</h2>
      {error && <p className="hata">{error}</p>}

      <label>Proje
        <select value={form.projectId} required
          onChange={(e) => setForm({ ...form, projectId: e.target.value, foundInReleaseId: '' })}>
          <option value="">Seçin</option>
          {projects.map((p) => <option key={p.id} value={p.id}>{p.name}</option>)}
        </select>
      </label>
      <label>Hatanın görüldüğü sürüm
        <select value={form.foundInReleaseId} onChange={set('foundInReleaseId')} required>
          <option value="">Seçin</option>
          {releases.map((r) => <option key={r.id} value={r.id}>{r.version}</option>)}
        </select>
      </label>
      <label>Başlık
        <input value={form.title} onChange={set('title')} maxLength="150" required />
      </label>
      <label>Açıklama (beklenen ve görülen davranış)
        <textarea value={form.description} onChange={set('description')} rows="3" required />
      </label>
      <label>Tekrarlama adımları
        <textarea value={form.stepsToReproduce} onChange={set('stepsToReproduce')} rows="3" required />
      </label>
      <label>Ortam
        <input value={form.environment} onChange={set('environment')} placeholder="Chrome / Windows 11" maxLength="100" required />
      </label>
      <label>Önem derecesi
        <select value={form.severity} onChange={set('severity')}>
          {Object.entries(SEVERITY).map(([key, text]) => <option key={key} value={key}>{text}</option>)}
        </select>
      </label>

      <div className="satir">
        <button type="submit" disabled={saving}>Kaydet</button>
        <button type="button" className="ikincil" onClick={onCancel}>Vazgeç</button>
      </div>
    </form>
  );
}

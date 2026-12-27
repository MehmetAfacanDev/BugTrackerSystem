import { useCallback, useEffect, useState } from 'react';
import api, { errorMessage } from '../api/axiosClient';
import { ROLE } from '../labels';

// Geliştirici sürüm açar; yönetici ayrıca proje ve rol yönetir
export default function AdminView({ user }) {
  const isAdmin = user.role === 'ADMIN';
  const [projects, setProjects] = useState([]);
  const [users, setUsers] = useState([]);
  const [project, setProject] = useState({ name: '', code: '' });
  const [release, setRelease] = useState({ projectId: '', version: '', notes: '' });
  const [error, setError] = useState('');

  const load = useCallback(async () => {
    try {
      setProjects((await api.get('/projects')).data);
      if (isAdmin) setUsers((await api.get('/users')).data);
    } catch (err) {
      setError(errorMessage(err));
    }
  }, [isAdmin]);

  useEffect(() => { load(); }, [load]);

  const save = async (request, reset) => {
    setError('');
    try {
      await request();
      reset?.();
      await load();
    } catch (err) {
      setError(errorMessage(err));
    }
  };

  const addProject = (e) => {
    e.preventDefault();
    save(() => api.post('/projects', project), () => setProject({ name: '', code: '' }));
  };

  const addRelease = (e) => {
    e.preventDefault();
    save(() => api.post(`/projects/${release.projectId}/releases`, release),
      () => setRelease({ ...release, version: '', notes: '' }));
  };

  return (
    <section>
      {error && <p className="hata">{error}</p>}

      <div className="kutu">
        <h3>Projeler ve sürümler</h3>
        <ul>
          {projects.map((p) => (
            <li key={p.id}><strong>{p.code}</strong> {p.name}: {p.releases.map((r) => r.version).join(', ') || 'sürüm yok'}</li>
          ))}
        </ul>
        <form onSubmit={addRelease}>
          <select value={release.projectId} onChange={(e) => setRelease({ ...release, projectId: e.target.value })} required>
            <option value="">Proje seçin</option>
            {projects.map((p) => <option key={p.id} value={p.id}>{p.name}</option>)}
          </select>
          <input placeholder="Sürüm (1.2.0)" value={release.version} onChange={(e) => setRelease({ ...release, version: e.target.value })} required />
          <input placeholder="Sürüm notu" value={release.notes} onChange={(e) => setRelease({ ...release, notes: e.target.value })} />
          <button type="submit">Sürüm ekle</button>
        </form>
      </div>

      {isAdmin && (
        <>
          <form className="kutu" onSubmit={addProject}>
            <h3>Yeni proje</h3>
            <input placeholder="Proje adı" value={project.name} onChange={(e) => setProject({ ...project, name: e.target.value })} required />
            <input placeholder="Kod (WEB)" value={project.code} onChange={(e) => setProject({ ...project, code: e.target.value })} required />
            <button type="submit">Proje ekle</button>
          </form>

          <div className="kutu">
            <h3>Kullanıcı rolleri</h3>
            <div className="tablo">
              <table>
                <thead><tr><th>Ad</th><th>E-posta</th><th>Rol</th></tr></thead>
                <tbody>
                  {users.map((u) => (
                    <tr key={u.id}>
                      <td>{u.fullName}</td>
                      <td>{u.email}</td>
                      <td>
                        <select value={u.role} disabled={u.id === user.userId}
                          onChange={(e) => save(() => api.patch(`/users/${u.id}/role`, { role: e.target.value }))}>
                          {Object.entries(ROLE).map(([key, text]) => <option key={key} value={key}>{text}</option>)}
                        </select>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </>
      )}
    </section>
  );
}

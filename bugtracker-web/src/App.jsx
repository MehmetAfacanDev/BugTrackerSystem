import { useState } from 'react';
import LoginView from './components/LoginView';
import BugListView from './components/BugListView';
import BugDetailView from './components/BugDetailView';
import BugFormView from './components/BugFormView';
import AdminView from './components/AdminView';
import { ROLE } from './labels';

const readUser = () => JSON.parse(localStorage.getItem('user') || 'null');

export default function App() {
  const [user, setUser] = useState(readUser);
  const [view, setView] = useState({ name: 'list' });
  // Liste konumu burada tutulur: detaydan dönünce aynı sayfa ve filtre açılır
  const [listQuery, setListQuery] = useState({ pageNumber: 1, status: '', projectId: '' });

  if (!user) return <LoginView onLogin={() => { setUser(readUser()); setView({ name: 'list' }); }} />;

  const logout = () => {
    localStorage.clear();
    setUser(null);
    setListQuery({ pageNumber: 1, status: '', projectId: '' });
  };
  const goList = () => setView({ name: 'list' });
  const openBug = (id) => setView({ name: 'detail', id });

  return (
    <div className="sayfa">
      <header className="satir">
        <h1>Hata ve Sürüm Takibi</h1>
        <nav className="satir">
          <span>{user.fullName} · {ROLE[user.role]}</span>
          <button className="ikincil" onClick={goList}>Hatalar</button>
          {user.role !== 'TESTER' && (
            <button className="ikincil" onClick={() => setView({ name: 'admin' })}>Yönetim</button>
          )}
          <button className="ikincil" onClick={logout}>Çıkış</button>
        </nav>
      </header>

      {view.name === 'list' && (
        <BugListView user={user} query={listQuery} onQuery={setListQuery}
          onOpen={openBug} onNew={() => setView({ name: 'new' })} />
      )}
      {view.name === 'new' && <BugFormView onCancel={goList} onCreated={openBug} />}
      {view.name === 'detail' && <BugDetailView key={view.id} bugId={view.id} user={user} onBack={goList} />}
      {view.name === 'admin' && <AdminView user={user} />}
    </div>
  );
}

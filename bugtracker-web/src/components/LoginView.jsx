import { useState } from 'react';
import api, { errorMessage } from '../api/axiosClient';

export default function LoginView({ onLogin }) {
  const [isRegister, setIsRegister] = useState(false);
  const [form, setForm] = useState({ fullName: '', email: '', password: '' });
  const [error, setError] = useState('');

  const set = (field) => (e) => setForm({ ...form, [field]: e.target.value });

  const submit = async (e) => {
    e.preventDefault();
    setError('');
    try {
      if (isRegister) await api.post('/auth/register', form);
      const res = await api.post('/auth/login', { email: form.email, password: form.password });

      const { token, ...user } = res.data;
      localStorage.setItem('token', token);
      localStorage.setItem('user', JSON.stringify(user));
      onLogin();
    } catch (err) {
      setError(errorMessage(err));
    }
  };

  return (
    <div className="sayfa dar">
      <div className="kutu">
        <h2>{isRegister ? 'Test uzmanı kaydı' : 'Giriş'}</h2>
        {error && <p className="hata">{error}</p>}
        <form onSubmit={submit}>
          {isRegister && <input placeholder="Ad Soyad" value={form.fullName} onChange={set('fullName')} required />}
          <input type="email" placeholder="E-posta" value={form.email} onChange={set('email')} required />
          <input type="password" placeholder="Parola" value={form.password} onChange={set('password')} required />
          <button type="submit">{isRegister ? 'Kayıt ol' : 'Giriş yap'}</button>
        </form>
        <button className="baglanti" onClick={() => { setIsRegister(!isRegister); setError(''); }}>
          {isRegister ? 'Hesabın var mı? Giriş yap' : 'Hesabın yok mu? Kayıt ol'}
        </button>
      </div>
    </div>
  );
}

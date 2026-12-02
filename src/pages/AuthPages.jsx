import { useState } from 'react';
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext.jsx';
import http, { getErrorMessage } from '../api/http.js';
import '../styles/auth.css';

export function AuthFormPage({ register = false }) {
  const { login, user, checking, sessionError } = useAuth();
  const navigate = useNavigate();
  const { state } = useLocation();
  const [email, setEmail] = useState(state?.email ?? '');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  const title = register ? 'Đăng ký' : 'Đăng nhập';

  if (user && !checking && !sessionError) return <Navigate to="/account" replace />;

  async function submit(event) {
    event.preventDefault();
    if (busy) return;
    setError('');
    setBusy(true);
    try {
      const credentials = { email: email.trim(), password };
      if (register) {
        await http.post('/auth/register', credentials);
        navigate('/login', { replace: true, state: { registered: true, email: credentials.email } });
      } else {
        await login(credentials);
        navigate('/account', { replace: true });
      }
    } catch (failure) {
      setError(getErrorMessage(failure));
    } finally {
      setBusy(false);
    }
  }

  return (
    <section className="auth-panel">
      <h1>{title}</h1>
      {!register && state?.registered && <p role="status">Tài khoản đã được tạo. Hãy đăng nhập bằng email vừa đăng ký.</p>}
      <form onSubmit={submit}>
        <label htmlFor="email">Email</label>
        <input id="email" name="email" type="email" autoComplete="email" required maxLength={254}
          value={email} onChange={(event) => setEmail(event.target.value)} />
        <label htmlFor="password">Mật khẩu</label>
        <input id="password" name="password" type="password" autoComplete={register ? 'new-password' : 'current-password'}
          required minLength={8} maxLength={128}
          aria-describedby={register ? 'password-hint' : undefined}
          value={password} onChange={(event) => setPassword(event.target.value)} />
        {register && <small id="password-hint">Dùng từ 8 đến 128 ký tự.</small>}
        {error && <p role="alert">{error}</p>}
        <button className="button" disabled={busy}>{busy ? 'Đang gửi…' : title}</button>
      </form>
      <p>{register ? 'Đã có tài khoản? ' : 'Chưa có tài khoản? '}
        <Link to={register ? '/login' : '/register'}>{register ? 'Đăng nhập' : 'Đăng ký'}</Link>
      </p>
    </section>
  );
}

export function AccountPage() {
  const { user, checking, sessionError, checkSession, logout } = useAuth();
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);
  if (checking) return <section className="auth-panel" role="status">Đang kiểm tra phiên đăng nhập…</section>;
  if (sessionError) return (
    <section className="auth-panel">
      <h1>Tài khoản</h1><p role="alert">{sessionError}</p>
      <button className="button" onClick={checkSession}>Thử lại</button>
    </section>
  );
  if (!user) return <Navigate to="/login" replace />;

  async function signOut() {
    setBusy(true);
    setError('');
    try { await logout(); }
    catch (failure) { setError(getErrorMessage(failure)); }
    finally { setBusy(false); }
  }

  return (
    <section className="auth-panel">
      <h1>Tài khoản của bạn</h1>
      <p>Email đăng nhập<br /><strong>{user.email}</strong></p>
      {error && <p role="alert">{error}</p>}
      <button className="button button--secondary" onClick={signOut} disabled={busy}>Đăng xuất</button>
    </section>
  );
}

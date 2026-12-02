import { createContext, useCallback, useContext, useEffect, useRef, useState } from 'react';
import http, { getErrorMessage } from '../api/http.js';

const AuthContext = createContext(null);
const profileKey = 'aura.profile';

function readProfile() {
  try {
    const profile = JSON.parse(localStorage.getItem(profileKey));
    return Number.isInteger(profile?.id) && typeof profile.email === 'string' ? profile : null;
  } catch {
    return null;
  }
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(readProfile);
  const [checking, setChecking] = useState(true);
  const [sessionError, setSessionError] = useState('');
  const version = useRef(0);

  const remember = useCallback((profile) => {
    setUser(profile);
    setSessionError('');
    try {
      if (profile) localStorage.setItem(profileKey, JSON.stringify(profile));
      else localStorage.removeItem(profileKey);
    } catch {
      // Context vẫn hoạt động khi trình duyệt chặn localStorage.
    }
  }, []);

  const checkSession = useCallback(async () => {
    const request = ++version.current;
    setChecking(true);
    setSessionError('');
    try {
      const { data } = await http.get('/auth/me');
      if (request === version.current) remember(data);
    } catch (error) {
      if (request !== version.current) return;
      if (error.response?.status === 401) remember(null);
      else setSessionError(getErrorMessage(error));
    } finally {
      if (request === version.current) setChecking(false);
    }
  }, [remember]);

  useEffect(() => {
    checkSession();
    function sync(event) {
      if (event.key === profileKey || event.key === null) checkSession();
    }
    window.addEventListener('storage', sync);
    return () => {
      version.current++;
      window.removeEventListener('storage', sync);
    };
  }, [checkSession]);

  function finish(profile) {
    version.current++;
    remember(profile);
    setChecking(false);
  }

  async function login(credentials) {
    const { data } = await http.post('/auth/login', credentials);
    finish(data);
  }

  async function logout() {
    await http.delete('/auth/session');
    finish(null);
  }

  return (
    <AuthContext.Provider value={{ user, checking, sessionError, checkSession, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}

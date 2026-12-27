import axios from 'axios';

// Boş adres = aynı sunucu (Vite proxy veya Nginx yönlendirir)
export const API_URL = import.meta.env.VITE_API_URL || '';

const api = axios.create({ baseURL: `${API_URL}/api` });

// Her isteğe JWT ekle
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

// Oturum süresi dolduysa girişe dön
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401 && localStorage.getItem('token')) {
      localStorage.clear();
      window.location.reload();
    }
    return Promise.reject(error);
  }
);

// ProblemDetails (detail) veya FluentValidation (errors) yanıtından okunur mesaj
export const errorMessage = (error) => {
  const data = error.response?.data;
  if (data?.errors) return Object.values(data.errors).flat().join(' ');
  return data?.detail || data?.message || 'İşlem başarısız. Sunucuya ulaşılamıyor olabilir.';
};

export default api;

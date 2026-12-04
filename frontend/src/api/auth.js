import { saveToken } from './session.js';

// Берем базовый адрес из переменных окружения (как в tickets.js)
const baseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export async function login(username, password) {
  // Убираем /api из хардкода, добавляем его к baseUrl
  const response = await fetch(`${baseUrl}/api/Auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ username, password }),
  });

  if (!response.ok) {
    if (response.status === 401) {
      throw new Error('Неверный логин или пароль');
    }
    throw new Error('Ошибка сервера при входе');
  }

  const data = await response.json();
  
  if (data.token) {
    saveToken(data.token);
    localStorage.setItem('user_role', data.role);
  }
  
  return data;
}
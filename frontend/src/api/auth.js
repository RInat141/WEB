import { saveToken } from './session.js';

const API_URL = 'http://localhost:5000/api'; // Убедись, что порт совпадает с твоим Program.cs

export async function login(username, password) {
  const response = await fetch(`${API_URL}/Auth/login`, {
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
  
  // Бэкенд возвращает { token: "...", role: "..." }
  if (data.token) {
    saveToken(data.token);
    // Сохраняем роль для удобства отображения
    localStorage.setItem('user_role', data.role);
  }
  
  return data;
}
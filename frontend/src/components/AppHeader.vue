<script setup>
import { useRouter } from 'vue-router'
import { removeToken } from '../api/session'

const router = useRouter()

function logout() {
  removeToken() // Удаляем токен из localStorage
  localStorage.removeItem('user_role') // Удаляем роль
  router.push('/login') // Перенаправляем на вход
}
</script>

<template>
  <header>
    <h1>Учёт системного оборудования</h1>
    <nav>
      <router-link to="/">Список</router-link>
      <router-link to="/new">Создать</router-link>
      <router-link to="/login">Вход</router-link>
      
      <!-- Кнопка выхода -->
      <button @click="logout" style="margin-left: 15px; cursor: pointer;">
        Выйти
      </button>
    </nav>
  </header>
</template>

<style scoped>
header {
  padding: 12px 16px;
  border-bottom: 1px solid #ccc;
}
h1 {
  margin: 0 0 8px;
  font-size: 20px;
}
nav a {
  margin-right: 12px;
  text-decoration: none;
  color: #1a4d8f;
}
nav a.router-link-active {
  font-weight: 700;
  text-decoration: underline;
}
</style>
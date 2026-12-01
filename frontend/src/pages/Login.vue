<script setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { login } from '../api/auth.js'

const router = useRouter()
const route = useRoute()

const credentials = ref({ login: '', password: '' })
const errorText = ref('')
const isSubmitting = ref(false)

async function submit() {
  if (isSubmitting.value) return
  errorText.value = ''
  
  if (!credentials.value.login || !credentials.value.password) {
    errorText.value = 'Введите логин и пароль'
    return
  }
  
  isSubmitting.value = true
  try {
    // Передаем значения из полей ввода
    await login(credentials.value.login, credentials.value.password)
    
    // Проверяем, куда перенаправить после входа
    const redirect = typeof route.query.redirect === 'string' && route.query.redirect.startsWith('/')
      ? route.query.redirect : '/'
    router.push(redirect)
  } catch (error) {
    errorText.value = error.message
    credentials.value.password = '' // Очищаем пароль при ошибке
  } finally {
    isSubmitting.value = false
  }
}

// Директива для автофокуса на поле логина
const vFocus = { mounted: (el) => el.focus() }
</script>

<template>
  <main>
    <h2>Вход</h2>
    <form @submit.prevent="submit">
      <p>
        <label for="login">Логин</label><br />
        <input id="login" v-model="credentials.login" v-focus name="login" autocomplete="username" />
      </p>
      <p>
        <label for="password">Пароль</label><br />
        <input id="password" v-model="credentials.password" name="password" type="password" autocomplete="current-password" />
      </p>
      <!-- Блок вывода ошибки -->
      <p v-if="errorText" style="color: #b00020">{{ errorText }}</p>
      
      <!-- Кнопка блокируется во время запроса -->
      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Входим...' : 'Войти' }}
      </button>
    </form>
  </main>
</template>
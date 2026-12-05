import { createRouter, createWebHistory } from 'vue-router'

import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'

const routes = [
  { path: '/', component: TicketList },
  { path: '/new', component: TicketNew },
  { path: '/login', component: Login }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// ЗАЩИТА МАРШРУТОВ (Guard)
router.beforeEach((to, from, next) => {
  const token = localStorage.getItem('auth_token')
  
  // Если пользователь идет на страницу логина, пропускаем
  if (to.path === '/login') {
    return next()
  }

  // Если токена нет, а он идет на защищенную страницу — редирект на логин
  if (!token) {
    return next(`/login?redirect=${to.path}`)
  }

  // Иначе пропускаем
  next()
})

export default router
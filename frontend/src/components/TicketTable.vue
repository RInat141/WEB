<script setup>
import { defineProps, defineEmits } from 'vue'
import { getToken } from '../api/session.js'

const props = defineProps({
  items: { type: Array, required: true }
})

const emit = defineEmits(['refresh'])

// Получаем роль текущего пользователя из localStorage
const currentRole = localStorage.getItem('user_role')

// Функция для назначения исполнителя (диспетчер)
async function assignTicket(ticketId) {
  try {
    const token = getToken()
    const response = await fetch(`http://localhost:5000/api/tickets/${ticketId}/assignee`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({ assigneeUserId: 2 })
    })

    if (!response.ok) {
      const text = await response.text()
      const errorData = text ? JSON.parse(text) : {}
      throw new Error(errorData.title || `Ошибка ${response.status}`)
    }
    emit('refresh')
  } catch (error) {
    alert('Ошибка при назначении: ' + error.message)
  }
}

// Функция для смены статуса (инженер)
async function changeStatus(ticketId, newStatus) {
  try {
    const token = getToken()
    const response = await fetch(`http://localhost:5000/api/tickets/${ticketId}/status`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
      },
      body: JSON.stringify({ status: newStatus })
    })

    if (!response.ok) {
      const text = await response.text()
      const errorData = text ? JSON.parse(text) : {}
      throw new Error(errorData.title || `Ошибка ${response.status}`)
    }
    emit('refresh')
  } catch (error) {
    alert('Ошибка при смене статуса: ' + error.message)
  }
}
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>Номер</th>
        <th>Оборудование</th>
        <th>Тема</th>
        <th>Статус</th>
        <th>Исполнитель</th>
        <th>Действия</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.siteName || `id ${item.siteId}` }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.status }}</td>
        <td>{{ item.assigneeName || 'Не назначен' }}</td>
        <td>
          <!-- Кнопка "Назначить" — ТОЛЬКО для Диспетчера и если нет исполнителя -->
          <button 
            v-if="!item.assigneeUserId" 
            @click="assignTicket(item.id)"
            style="cursor: pointer; padding: 4px 8px; margin-right: 5px;"
          >
            Назначить
          </button>
          
          <!-- Кнопка "В работу" — если статус New и есть исполнитель -->
          <button 
            v-if="item.status === 'New' && item.assigneeUserId"
            @click="changeStatus(item.id, 'InProgress')"
            style="cursor: pointer; padding: 4px 8px; margin-right: 5px;"
          >
            В работу
          </button>

          <!-- Кнопка "Закрыть" — если статус InProgress -->
          <button 
            v-if="item.status === 'InProgress'"
            @click="changeStatus(item.id, 'Closed')"
            style="cursor: pointer; padding: 4px 8px; margin-right: 5px;"
          >
            Закрыть
          </button>
          
          <!-- Текст-заглушка, если действий нет -->
          <span v-if="!item.assigneeUserId && currentRole !== 'Dispatcher'" style="color: gray; font-size: 12px;">Ждет назначения</span>
          <span v-if="item.status === 'Closed'" style="color: green; font-size: 12px;">Выполнено</span>
        </td>
      </tr>
    </tbody>
  </table>
  <p v-if="items.length === 0">Заявок пока нет.</p>
</template>

<style scoped>
table {
  border-collapse: collapse;
  width: 100%;
  max-width: 900px;
}
th, td {
  border: 1px solid #ccc;
  padding: 6px 10px;
  text-align: left;
}
</style>
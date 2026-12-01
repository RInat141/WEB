<script setup>
defineProps({
  items: { type: Array, required: true }
})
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
      </tr>
    </thead>
    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <!-- Если siteName пришло с бэкенда, показываем его, иначе fallback на ID -->
        <td>{{ item.siteName || `id ${item.siteId}` }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.status }}</td>
        <!-- Если исполнитель не назначен, пишем "Не назначен" -->
        <td>{{ item.assigneeName || 'Не назначен' }}</td>
      </tr>
    </tbody>
  </table>
  <p v-if="items.length === 0">Заявок пока нет.</p>
</template>

<style scoped>
table {
  border-collapse: collapse;
  width: 100%;
  max-width: 720px;
}
th,
td {
  border: 1px solid #ccc;
  padding: 6px 10px;
  text-align: left;
}
</style>
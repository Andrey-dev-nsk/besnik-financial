<script setup>
import { ref, onMounted } from 'vue'

const API_URL = 'http://localhost:5198/api/cards'
const applications = ref([])
const form = ref({ fullName: '', email: '', phone: '' })

// Загружаем заявки с C# сервера
const loadApplications = async () => {
  const res = await fetch(API_URL)
  applications.value = await res.json()
}

// Отправляем новую заявку в C# + PostgreSQL
const submitForm = async () => {
  if (!form.value.fullName || !form.value.email) return

  await fetch(API_URL, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(form.value)
  })

  form.value = { fullName: '', email: '', phone: '' }
  await loadApplications()
}

onMounted(loadApplications)
</script>

<template>
  <div style="max-width: 500px; margin: 40px auto; font-family: sans-serif;">
    <h2>Besnik — Заявка на карту</h2>

    <form @submit.prevent="submitForm" style="display: flex; flex-direction: column; gap: 10px; margin-bottom: 30px;">
      <input v-model="form.fullName" placeholder="Ваше имя" required style="padding: 8px;" />
      <input v-model="form.email" type="email" placeholder="Email" required style="padding: 8px;" />
      <input v-model="form.phone" placeholder="Телефон" style="padding: 8px;" />
      <button type="submit" style="padding: 10px; background: #222; color: #fff; cursor: pointer;">
        Get your card
      </button>
    </form>

    <h3>Заявки в базе PostgreSQL ({{ applications.length }}):</h3>
    <ul>
      <li v-for="item in applications" :key="item.id">
        <strong>{{ item.fullName }}</strong> — {{ item.email }} ({{ item.phone }})
      </li>
    </ul>
  </div>
</template>

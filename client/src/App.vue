<script setup>
import { ref } from 'vue'
import FooterSection from './components/FooterSection.vue'

const HOST = 'localhost:5198'
const API_URL = `http://${HOST}/api/cards`

const isModalOpen = ref(false)
const isLoading = ref(false)
const statusText = ref('')
const isError = ref(false)

const form = ref({
  fullName: '',
  email: '',
  phone: ''
})

const handleSubmit = async () => {
  isLoading.value = true
  statusText.value = ''
  isError.value = false

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(form.value)
    })

    if (!response.ok) {
      const errData = await response.json().catch(() => ({}))
      throw new Error(errData.message || 'Ошибка при отправке заявки')
    }

    statusText.value = 'Заявка успешно отправлена! Ожидайте одобрения.'
    form.value = { fullName: '', email: '', phone: '' }

    setTimeout(() => {
      isModalOpen.value = false
      statusText.value = ''
    }, 1500)
  } catch (error) {
    isError.value = true
    statusText.value = error.message
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <UApp>
    <div class="min-h-screen bg-[#F8F9FA] text-[#1A1A1A] font-sans">
      <!-- Шапка с настоящими маршрутами -->
      <header class="max-w-7xl mx-auto px-6 py-8 flex items-center justify-between">
        <nav class="hidden sm:flex gap-8 text-xs font-semibold tracking-wider uppercase text-gray-500">
          <RouterLink to="/about" active-class="text-[#1A1A1A] underline underline-offset-4"
            class="hover:text-[#1A1A1A] transition">
            About
          </RouterLink>
          <RouterLink to="/how-it-works" active-class="text-[#1A1A1A] underline underline-offset-4"
            class="hover:text-[#1A1A1A] transition">
            How it works
          </RouterLink>
          <RouterLink to="/contact" active-class="text-[#1A1A1A] underline underline-offset-4"
            class="hover:text-[#1A1A1A] transition">
            Contact
          </RouterLink>
        </nav>

        <RouterLink to="/" class="text-xl font-extrabold tracking-tight text-[#1A1A1A]">
          Besnik
        </RouterLink>

        <!-- Справа: переход в кабинет админа и быстрая заявка -->
        <div class="flex items-center gap-3">
          <RouterLink to="/admin"
            class="text-xs font-semibold text-gray-500 hover:text-[#1A1A1A] px-3 py-1.5 rounded-full border border-gray-200 bg-white transition">
            Admin
          </RouterLink>

          <UButton icon="i-lucide-shopping-bag" color="neutral" variant="outline"
            class="rounded-full bg-white text-[#1A1A1A] border-gray-200 hover:bg-gray-100 cursor-pointer"
            @click="isModalOpen = true" />
        </div>
      </header>

      <!-- Сюда vue-router подставляет текущую страницу -->
      <RouterView @back="$router.push('/')" @open-modal="isModalOpen = true" />

      <!-- Общий футер -->
      <FooterSection @open-modal="isModalOpen = true" />

      <!-- Модальное окно заявки на карту -->
      <div v-if="isModalOpen" class="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50"
        @click.self="isModalOpen = false">
        <div class="bg-white rounded-2xl max-w-md w-full p-6 space-y-5 shadow-2xl">
          <div class="flex justify-between items-center">
            <h3 class="text-lg font-bold text-[#1A1A1A]">Оформление карты Besnik</h3>
            <button type="button" @click="isModalOpen = false"
              class="text-gray-400 hover:text-black cursor-pointer">✕</button>
          </div>

          <form @submit.prevent="handleSubmit" class="space-y-4">
            <div>
              <label class="block text-xs font-medium text-gray-700 mb-1">Имя и фамилия</label>
              <UInput v-model="form.fullName" placeholder="Андрей Смирнов" required class="w-full" />
            </div>
            <div>
              <label class="block text-xs font-medium text-gray-700 mb-1">Email</label>
              <UInput v-model="form.email" type="email" placeholder="andrew@example.com" required class="w-full" />
            </div>
            <div>
              <label class="block text-xs font-medium text-gray-700 mb-1">Телефон</label>
              <UInput v-model="form.phone" type="tel" placeholder="+7 (999) 123-45-67" required class="w-full" />
            </div>

            <p v-if="statusText" :class="isError ? 'text-red-600' : 'text-emerald-600'"
              class="text-xs font-medium text-center">
              {{ statusText }}
            </p>

            <div class="flex justify-end gap-2 pt-2">
              <UButton type="button" label="Отмена" color="neutral" variant="ghost" @click="isModalOpen = false" />
              <UButton type="submit" label="Отправить" color="neutral" :loading="isLoading" />
            </div>
          </form>
        </div>
      </div>
    </div>
  </UApp>
</template>

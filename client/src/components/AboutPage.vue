<script setup>
import { ref, onMounted } from 'vue'

defineEmits(['back', 'open-modal'])

const HOST = 'localhost:5198'
const aboutData = ref(null)
const isLoading = ref(true)
const error = ref('')

const fetchAboutData = async () => {
  try {
    const res = await fetch(`http://${HOST}/api/about`)
    if (!res.ok) throw new Error('Failed to load company info')
    aboutData.value = await res.json()
  } catch (err) {
    error.value = 'Не удалось загрузить информацию о компании с сервера.'
  } finally {
    isLoading.value = false
  }
}

onMounted(fetchAboutData)
</script>

<template>
  <section class="max-w-7xl mx-auto px-6 py-12 min-h-[70vh]">
    <!-- Кнопка возврата на главную -->
    <button
      type="button"
      @click="$emit('back')"
      class="inline-flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-gray-500 hover:text-[#1A1A1A] mb-8 transition cursor-pointer"
    >
      <UIcon name="i-lucide-arrow-left" class="w-4 h-4" />
      <span>Back to Home</span>
    </button>

    <!-- Состояние загрузки -->
    <div v-if="isLoading" class="py-20 text-center text-gray-500 text-sm">
      Loading company profile from server...
    </div>

    <!-- Ошибка -->
    <div v-else-if="error" class="p-6 bg-red-50 text-red-600 rounded-2xl text-sm">
      {{ error }}
    </div>

    <!-- Данные с бэкенда -->
    <div v-else-if="aboutData" class="space-y-16">
      <!-- Заголовок и описание -->
      <div class="grid grid-cols-1 lg:grid-cols-12 gap-12 items-start">
        <div class="lg:col-span-7 space-y-6">
          <div class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-[#FFD147]/30 text-xs font-bold text-[#1A1A1A]">
            <span>Est. {{ aboutData.foundedYear }}</span>
            <span>•</span>
            <span>{{ aboutData.headquarters }}</span>
          </div>

          <h1 class="text-4xl sm:text-6xl font-bold tracking-tight text-[#1A1A1A] leading-tight">
            {{ aboutData.title }}
          </h1>

          <p class="text-lg font-medium text-gray-700 leading-relaxed">
            {{ aboutData.subtitle }}
          </p>

          <p class="text-sm text-gray-500 leading-relaxed">
            {{ aboutData.description }}
          </p>
        </div>

        <!-- Карточка лицензии и быстрого действия -->
        <div class="lg:col-span-5 bg-white p-8 rounded-3xl border border-gray-100 shadow-sm space-y-6">
          <div class="w-12 h-12 rounded-2xl bg-[#5AB2E8]/20 text-[#5AB2E8] flex items-center justify-center">
            <UIcon name="i-lucide-shield-check" class="w-6 h-6" />
          </div>
          <div class="space-y-2">
            <h3 class="font-bold text-base text-[#1A1A1A]">Official Registration</h3>
            <p class="text-xs text-gray-500 leading-relaxed">{{ aboutData.license }}</p>
          </div>
          <button
            type="button"
            @click="$emit('open-modal')"
            class="w-full bg-[#1A1A1A] text-white text-xs font-semibold py-3.5 rounded-xl hover:bg-black/85 transition cursor-pointer"
          >
            Open Corporate Account
          </button>
        </div>
      </div>

      <!-- Метрики (4 карточки) -->
      <div class="grid grid-cols-2 lg:grid-cols-4 gap-6">
        <div
          v-for="(item, idx) in aboutData.metrics"
          :key="idx"
          class="bg-white p-6 rounded-2xl border border-gray-100 space-y-1"
        >
          <div class="text-2xl sm:text-3xl font-extrabold text-[#1A1A1A]">{{ item.value }}</div>
          <div class="text-xs font-medium text-gray-400 uppercase tracking-wider">{{ item.label }}</div>
        </div>
      </div>

      <!-- Ценности компании (3 карточки) -->
      <div class="space-y-6">
        <h2 class="text-2xl font-bold text-[#1A1A1A]">Our Core Values</h2>
        <div class="grid grid-cols-1 md:grid-cols-3 gap-8">
          <div
            v-for="(val, idx) in aboutData.values"
            :key="idx"
            class="bg-[#D8EFFC]/40 p-8 rounded-3xl space-y-3"
          >
            <h3 class="font-bold text-lg text-[#1A1A1A]">{{ val.title }}</h3>
            <p class="text-xs text-gray-600 leading-relaxed">{{ val.Text || val.text }}</p>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ref, onMounted } from 'vue'

defineEmits(['back', 'open-modal'])

const HOST = 'localhost:5198'
const pageData = ref(null)
const isLoading = ref(true)
const error = ref('')

const fetchSteps = async () => {
  try {
    const res = await fetch(`http://${HOST}/api/how-it-works`)
    if (!res.ok) throw new Error('Failed to load steps')
    pageData.value = await res.json()
  } catch (err) {
    error.value = 'Не удалось загрузить инструкцию с сервера.'
  } finally {
    isLoading.value = false
  }
}

onMounted(fetchSteps)
</script>

<template>
  <section class="max-w-7xl mx-auto px-6 py-12 min-h-[70vh]">
    <!-- Кнопка возврата -->
    <button
      type="button"
      @click="$emit('back')"
      class="inline-flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-gray-500 hover:text-[#1A1A1A] mb-8 transition cursor-pointer"
    >
      <UIcon name="i-lucide-arrow-left" class="w-4 h-4" />
      <span>Back to Home</span>
    </button>

    <div v-if="isLoading" class="py-20 text-center text-gray-500 text-sm">
      Loading steps from server...
    </div>

    <div v-else-if="error" class="p-6 bg-red-50 text-red-600 rounded-2xl text-sm">
      {{ error }}
    </div>

    <div v-else-if="pageData" class="space-y-14">
      <!-- Заголовок -->
      <div class="max-w-2xl space-y-4">
        <h1 class="text-4xl sm:text-6xl font-bold tracking-tight text-[#1A1A1A]">
          {{ pageData.title }}
        </h1>
        <p class="text-base text-gray-500 leading-relaxed">
          {{ pageData.subtitle }}
        </p>
      </div>

      <!-- Сетка из 4 шагов с бэкенда -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <div
          v-for="step in pageData.steps"
          :key="step.stepNumber"
          class="bg-white p-7 rounded-3xl border border-gray-100 shadow-sm flex flex-col justify-between space-y-6 hover:shadow-md transition"
        >
          <div class="space-y-4">
            <div class="flex items-center justify-between">
              <span class="text-2xl font-black text-[#5AB2E8]">{{ step.stepNumber }}</span>
              <span class="px-2.5 py-1 rounded-full bg-[#FFD147]/30 text-[10px] font-bold text-[#1A1A1A] uppercase">
                {{ step.badge }}
              </span>
            </div>

            <div class="w-10 h-10 rounded-xl bg-[#F8F9FA] flex items-center justify-center text-[#1A1A1A]">
              <UIcon :name="step.icon" class="w-5 h-5" />
            </div>

            <h3 class="font-bold text-lg text-[#1A1A1A] leading-snug">
              {{ step.title }}
            </h3>

            <p class="text-xs text-gray-500 leading-relaxed">
              {{ step.description }}
            </p>
          </div>
        </div>
      </div>

      <!-- Нижний призыв к действию -->
      <div class="bg-[#1A1A1A] text-white rounded-3xl p-8 sm:p-10 flex flex-col sm:flex-row items-center justify-between gap-6">
        <div class="space-y-1">
          <h3 class="text-xl font-bold">Ready to start step 01?</h3>
          <p class="text-xs text-gray-400">Apply now and get your virtual corporate card in 30 seconds.</p>
        </div>
        <button
          type="button"
          @click="$emit('open-modal')"
          class="bg-[#FFD147] text-[#1A1A1A] text-xs font-bold px-7 py-3.5 rounded-xl hover:bg-[#f5c431] transition cursor-pointer shrink-0"
        >
          Get your card →
        </button>
      </div>
    </div>
  </section>
</template>

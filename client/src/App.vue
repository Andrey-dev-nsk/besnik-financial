<script setup>
import { ref, onMounted } from 'vue'
import AboutPage from './components/AboutPage.vue'
import HowItWorksPage from './components/HowItWorksPage.vue'

import StatsSection from './components/StatsSection.vue'
import HandoffSection from './components/HandoffSection.vue'
import FooterSection from './components/FooterSection.vue'


const HOST = 'localhost:5198'
const API_URL = `http://${HOST}/api/cards`

const currentTab = ref('home')

const isModalOpen = ref(false)
const isLoading = ref(false)
const applicationsCount = ref(0)
const statusText = ref('')
const isError = ref(false)

const form = ref({
  fullName: '',
  email: '',
  phone: ''
})

const loadApplications = async () => {
  try {
    const response = await fetch(API_URL)
    if (response.ok) {
      const data = await response.json()
      applicationsCount.value = data.length
    }
  } catch (error) {
    console.error('Ошибка при загрузке заявок:', error)
  }
}

const handleSubmit = async () => {
  isLoading.value = true
  statusText.value = ''
  isError.value = false

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(form.value)
    })

    if (!response.ok) {
      throw new Error('Ошибка сервера при сохранении')
    }

    statusText.value = 'Заявка успешно отправлена!'
    form.value = { fullName: '', email: '', phone: '' }
    await loadApplications()

    setTimeout(() => {
      isModalOpen.value = false
      statusText.value = ''
    }, 1000)
  } catch (error) {
    isError.value = true
    statusText.value = 'Ошибка отправки. Проверьте сервер или CORS.'
  } finally {
    isLoading.value = false
  }
}

onMounted(loadApplications)
</script>



<template>
  <UApp>
    <div class="min-h-screen bg-[#F8F9FA] text-[#1A1A1A] font-sans scroll-smooth">
      <!-- Шапка -->
      <header class="max-w-7xl 3xl:max-w-[1800px] mx-auto px-6 py-8 flex items-center justify-between">

             <nav class="hidden sm:flex gap-8 text-xs font-semibold tracking-wider uppercase text-gray-500">
          <button
            type="button"
            @click="currentTab = 'about'"
            :class="currentTab === 'about' ? 'text-[#1A1A1A] underline underline-offset-4' : 'hover:text-[#1A1A1A]'"
            class="transition cursor-pointer uppercase"
          >
            About
          </button>
         <button
        type="button"
        @click="currentTab = 'how'"
        :class="currentTab === 'how' ? 'text-[#1A1A1A] underline underline-offset-4' : 'hover:text-[#1A1A1A]'"
        class="transition cursor-pointer uppercase"
      >
        How it works
      </button>

          <a href="#contact" @click="currentTab = 'home'" class="hover:text-[#1A1A1A] transition">Contact</a>
        </nav>

         <button
          type="button"
          @click="currentTab = 'home'"
          class="text-xl font-extrabold tracking-tight text-[#1A1A1A] cursor-pointer"
        >
          Besnik
        </button>



        <!-- Иконка сумки со счётчиком -->
        <div class="relative">
          <UButton
            icon="i-lucide-shopping-bag"
            color="neutral"
            variant="outline"
            class="rounded-full bg-white text-[#1A1A1A] border-gray-200 hover:bg-gray-100 cursor-pointer"
            @click="isModalOpen = true"
          />
          <span
            v-if="applicationsCount > 0"
            class="absolute -top-1.5 -right-1.5 bg-[#1A1A1A] text-white text-[10px] font-bold w-4 h-4 rounded-full flex items-center justify-center"
          >
            {{ applicationsCount }}
          </span>
        </div>
      </header>

            <AboutPage v-if="currentTab === 'about'" @back="currentTab = 'home'" @open-modal="isModalOpen = true" />
            <HowItWorksPage v-else-if="currentTab === 'how'" @back="currentTab = 'home'" @open-modal="isModalOpen = true" />
            <div v-else>


      <!-- Главный блок (начало) -->
      <main id="about" class="max-w-7xl 3xl:max-w-[1800px] mx-auto px-6 pt-6 pb-20">

        <div class="grid grid-cols-1 lg:grid-cols-12 gap-12 items-center">
          <!-- Левая колонка -->
          <div class="lg:col-span-5 space-y-6">
            <h1 class="text-5xl sm:text-6xl 3xl:text-8xl font-bold leading-[1.12] tracking-tight text-[#1A1A1A]">

              Banking <br />
              <span class="inline-block border-2 border-[#FF8A00] rounded-full px-5 py-0.5 my-1">
                more
              </span>
              smart
            </h1>

            <p class="text-gray-500 text-sm 3xl:text-lg leading-relaxed max-w-xs 3xl:max-w-md">

              Meet the only spend management platform and corporate card.
            </p>

            <div class="pt-2">
              <button
                type="button"
                @click="isModalOpen = true"
                class="group inline-flex items-center gap-4 text-sm font-semibold text-[#1A1A1A] cursor-pointer"
              >
                <span class="w-11 h-11 bg-[#1A1A1A] text-white flex items-center justify-center group-hover:translate-x-1 transition-transform">
                  <UIcon name="i-lucide-arrow-right" class="w-5 h-5" />
                </span>
                <span>Get your card</span>
              </button>
            </div>
          </div>
          <!-- Правая колонка: Карта VISA и жёлтый блок -->
          <div class="lg:col-span-7">
            <div class="grid grid-cols-12 rounded-2xl overflow-hidden shadow-sm">
              <div class="col-span-12 sm:col-span-8 bg-[#5AB2E8] p-8 sm:p-10 min-h-75 flex items-center justify-center">
                <div class="w-full max-w-72.5 bg-white rounded-xl shadow-xl overflow-hidden -rotate-12 hover:rotate-0 transition-transform duration-300">
                  <div class="bg-[#222222] text-white px-5 py-3 flex justify-between items-center">
                    <div class="w-7 h-5 bg-[#E5C158] rounded-sm"></div>
                    <span class="font-mono text-xs tracking-widest">3524 5730</span>
                  </div>
                  <div class="p-5 space-y-6">
                    <div class="text-center text-gray-300 font-bold italic text-2xl tracking-wider py-2">VISA</div>
                    <div class="flex justify-between items-center text-[10px] text-gray-500 font-semibold tracking-wider">
                      <span>JOHN SMITH</span>
                      <div class="flex -space-x-1.5">
                        <span class="w-4 h-4 rounded-full bg-red-500 opacity-80"></span>
                        <span class="w-4 h-4 rounded-full bg-yellow-400 opacity-80"></span>
                      </div>
                    </div>
                  </div>
                </div>
              </div>

              <div class="col-span-12 sm:col-span-4 bg-[#FFD147] p-6 flex flex-col justify-center items-center">
                <div class="grid grid-cols-3 sm:grid-cols-2 gap-3.5">
                  <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm"><UIcon name="i-lucide-file-text" class="w-4 h-4" /></div>
                  <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm"><UIcon name="i-lucide-info" class="w-4 h-4" /></div>
                  <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm"><UIcon name="i-lucide-bar-chart-2" class="w-4 h-4" /></div>
                  <div class="w-10 h-10 rounded-full bg-[#1A1A1A] text-white flex items-center justify-center shadow-sm"><UIcon name="i-lucide-user" class="w-4 h-4" /></div>
                  <div class="w-10 h-10 rounded-full bg-[#1A1A1A] text-white flex items-center justify-center shadow-sm"><UIcon name="i-lucide-mail" class="w-4 h-4" /></div>
                  <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm"><UIcon name="i-lucide-help-circle" class="w-4 h-4" /></div>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- Секция преимуществ (Hot deals for you) -->
        <section id="how" class="mt-24 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8">
          <div>
            <h2 class="text-2xl font-bold leading-snug text-[#1A1A1A]">Hot 🔥 <br /> deals for you</h2>
            <p class="text-xs text-gray-500 mt-3 leading-relaxed">Online shopping for retail sales direct to consumers</p>
          </div>
          <div class="space-y-2.5">
            <UIcon name="i-lucide-credit-card" class="w-6 h-6 text-[#1A1A1A]" />
            <h3 class="font-bold text-sm text-[#1A1A1A]">1.5% cashback</h3>
            <p class="text-xs text-gray-500 leading-relaxed">Online shopping for retail sales direct to consumers</p>
          </div>
          <div class="space-y-2.5">
            <UIcon name="i-lucide-calendar-check" class="w-6 h-6 text-[#1A1A1A]" />
            <h3 class="font-bold text-sm text-[#1A1A1A]">30-day terms</h3>
            <p class="text-xs text-gray-500 leading-relaxed">Online shopping for retail sales direct to consumers</p>
          </div>
          <div class="space-y-2.5">
            <UIcon name="i-lucide-wallet" class="w-6 h-6 text-[#1A1A1A]" />
            <h3 class="font-bold text-sm text-[#1A1A1A]">Save Money</h3>
            <p class="text-xs text-gray-500 leading-relaxed">Online shopping for retail sales direct to consumers</p>
          </div>
        </section>
      </main>

      <StatsSection :customers-count="applicationsCount" />
      <HandoffSection />
            </div>

      <FooterSection @open-modal="isModalOpen = true" />


      <!-- Модальное окно заявки -->
      <div v-if="isModalOpen" class="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50" @click.self="isModalOpen = false">
        <div class="bg-white rounded-2xl max-w-md w-full p-6 space-y-5 shadow-2xl">
          <div class="flex justify-between items-center">
            <h3 class="text-lg font-bold text-[#1A1A1A]">Оформление карты Besnik</h3>
            <button type="button" @click="isModalOpen = false" class="text-gray-400 hover:text-black cursor-pointer">✕</button>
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

            <p v-if="statusText" :class="isError ? 'text-red-600' : 'text-emerald-600'" class="text-xs font-medium text-center">{{ statusText }}</p>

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

<script setup>
import { ref } from 'vue'

defineEmits(['open-modal'])

const HOST = 'localhost:5198'
const isSubscribing = ref(false)
const email = ref('')
const subscribeMessage = ref('')
const isError = ref(false)

const handleSubscribe = async () => {
  if (!email.value) return
  subscribeMessage.value = ''
  isError.value = false

  try {
    const res = await fetch(`http://${HOST}/api/subscribers`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: email.value })
    })

    const data = await res.json().catch(() => ({}))

    if (!res.ok) {
      throw new Error(data.message || 'Subscription failed')
    }

    subscribeMessage.value = 'Thank you! You are subscribed.'
    email.value = ''
    setTimeout(() => {
      isSubscribing.value = false
      subscribeMessage.value = ''
    }, 2000)
  } catch (err) {
    isError.value = true
    subscribeMessage.value = err.message
  }
}
</script>


<template>
  <footer id="contact">
    <!-- 1. Голубой баннер подписки (Subscribe Our Newsletter) -->
    <section class="bg-[#4EB2EC] py-20 px-6 overflow-hidden">
      <div class="max-w-7xl mx-auto grid grid-cols-1 lg:grid-cols-12 gap-12 items-center">

        <!-- Левая колонка: Текст и круговой бейдж -->
        <div class="lg:col-span-3 space-y-6">
          <p class="text-sm font-bold text-[#1A1A1A] leading-snug max-w-35">
            Subscribe <br />
            to get updated <br />
            news
          </p>

          <!-- Декоративный кружок -->
          <div class="w-16 h-16 rounded-full border border-dashed border-[#1A1A1A]/40 flex items-center justify-center">
            <UIcon name="i-lucide-play" class="w-4 h-4 text-[#1A1A1A] fill-current" />
          </div>
        </div>

        <!-- Центральная колонка: Заголовок и оранжевая кнопка Subscribe -->
        <div class="lg:col-span-5 space-y-6">
          <h2 class="text-4xl sm:text-5xl 3xl:text-6xl font-bold leading-tight text-[#1A1A1A]">

            Subscribe Our <br />
            Newsletter
          </h2>

          <div v-if="!isSubscribing">
            <button
              type="button"
              @click="isSubscribing = true"
              class="bg-[#E85D2A] hover:bg-[#d44e1d] text-white text-xs font-semibold px-8 py-3.5 transition cursor-pointer shadow-sm"
            >
              Subscribe
            </button>
          </div>

          <!-- Поле ввода Email при клике на Subscribe -->
          <form v-else @submit.prevent="handleSubscribe" class="flex flex-col sm:flex-row gap-2 max-w-sm">
            <UInput
              v-model="email"
              type="email"
              placeholder="Ваш email..."
              required
              class="flex-1 bg-white rounded-md"
            />
            <button
              type="submit"
              class="bg-[#1A1A1A] text-white text-xs font-semibold px-5 py-2.5 rounded-md hover:bg-black/85 transition cursor-pointer"
            >
              OK
            </button>
          </form>

          <p v-if="subscribeMessage" :class="isError ? 'text-red-900' : 'text-[#1A1A1A]'">
            {{ subscribeMessage }}
          </p>
        </div>

        <!-- Правая колонка: Вертикальная карта VISA -->
        <div class="lg:col-span-4 flex justify-center lg:justify-end">
          <div class="w-56 h-80 bg-white rounded-2xl shadow-2xl overflow-hidden flex flex-col justify-between relative">
            <!-- Левая чёрная магнитная полоса -->
            <div class="flex h-full">
              <div class="w-14 bg-[#222222] text-white flex flex-col justify-between items-center py-6">
                <span class="font-mono text-xs tracking-widest [writing-mode:vertical-rl] rotate-180">
                  3524 5730
                </span>
                <div class="w-6 h-8 bg-[#E5C158] rounded-sm"></div>
              </div>

              <!-- Правая светлая часть карты -->
              <div class="flex-1 p-6 flex flex-col justify-between items-center">
                <div class="flex-1 flex items-center justify-center">
                  <span class="text-gray-200 font-bold italic text-3xl tracking-wider -rotate-90">
                    VISA
                  </span>
                </div>

                <div class="self-end flex flex-col -space-y-1.5">
                  <span class="w-4 h-4 rounded-full bg-red-500 opacity-85"></span>
                  <span class="w-4 h-4 rounded-full bg-yellow-400 opacity-85"></span>
                </div>
              </div>
            </div>
          </div>
        </div>

      </div>
    </section>

        <!-- 2. Информативный нижний футер -->
    <div class="bg-[#F8F9FA] pt-16 pb-10 px-6 border-t border-gray-200/80">
      <div class="max-w-7xl mx-auto">
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-12 gap-8 pb-12 border-b border-gray-200 items-start">

          <!-- Бренд -->
          <div class="lg:col-span-4 space-y-4">
            <div class="flex items-center gap-3">
              <span class="text-xl font-extrabold tracking-tight text-[#1A1A1A]">Besnik</span>
              <span class="inline-flex items-center px-2.5 py-0.5 rounded-full text-[11px] font-medium bg-emerald-100 text-emerald-800">
                API Online
              </span>
            </div>
            <p class="text-xs text-gray-500 max-w-xs leading-relaxed">
              Corporate cards and smart spend management platform. Control limits, cashback, and analytics in one place.
            </p>
            <div class="flex items-center gap-3 pt-1">
              <a href="#contact" class="w-8 h-8 rounded-full bg-white border border-gray-200 flex items-center justify-center text-[#1A1A1A] hover:bg-[#1A1A1A] hover:text-white transition">
                <UIcon name="i-lucide-send" class="w-3.5 h-3.5" />
              </a>
              <a href="#contact" class="w-8 h-8 rounded-full bg-white border border-gray-200 flex items-center justify-center text-[#1A1A1A] hover:bg-[#1A1A1A] hover:text-white transition">
                <UIcon name="i-lucide-github" class="w-3.5 h-3.5" />
              </a>
              <a href="mailto:support@besnik.dev" class="w-8 h-8 rounded-full bg-white border border-gray-200 flex items-center justify-center text-[#1A1A1A] hover:bg-[#1A1A1A] hover:text-white transition">
                <UIcon name="i-lucide-mail" class="w-3.5 h-3.5" />
              </a>
            </div>
          </div>

          <!-- Продукты -->
          <div class="lg:col-span-2 space-y-3">
            <h4 class="text-xs font-bold uppercase tracking-wider text-[#1A1A1A]">Products</h4>
            <ul class="space-y-2.5 text-xs text-gray-500">
              <li><button type="button" @click="$emit('open-modal')" class="hover:text-[#1A1A1A] transition cursor-pointer">Virtual Cards</button></li>
              <li><button type="button" @click="$emit('open-modal')" class="hover:text-[#1A1A1A] transition cursor-pointer">1.5% Cashback</button></li>
              <li><a href="#how" class="hover:text-[#1A1A1A] transition">Pricing & Limits</a></li>
            </ul>
          </div>

          <!-- Документы -->
          <div class="lg:col-span-3 space-y-3">
            <h4 class="text-xs font-bold uppercase tracking-wider text-[#1A1A1A]">Legal</h4>
            <ul class="space-y-2.5 text-xs text-gray-500">
              <li><a href="#contact" class="hover:text-[#1A1A1A] transition">Terms of Service</a></li>
              <li><a href="#contact" class="hover:text-[#1A1A1A] transition">Privacy Policy</a></li>
              <li><a href="#contact" class="hover:text-[#1A1A1A] transition">PCI DSS Security</a></li>
            </ul>
          </div>

          <!-- Кабинет -->
          <div class="lg:col-span-3 space-y-3">
            <h4 class="text-xs font-bold uppercase tracking-wider text-[#1A1A1A]">Account</h4>
            <div class="flex flex-col items-start gap-2.5">
              <button type="button" @click="$emit('open-modal')" class="inline-flex items-center gap-2 bg-[#1A1A1A] text-white text-xs font-semibold px-4 py-2 rounded-lg hover:bg-black/85 transition cursor-pointer">
                <UIcon name="i-lucide-credit-card" class="w-3.5 h-3.5" />
                <span>Get your card</span>
              </button>
              <button type="button" @click="$emit('open-modal')" class="text-xs font-medium text-gray-500 hover:text-[#1A1A1A] transition cursor-pointer">
                Sign in to dashboard →
              </button>
            </div>
          </div>

        </div>

        <div class="pt-6 flex flex-col sm:flex-row justify-between items-center gap-4 text-[11px] text-gray-400">
          <span>© 2026 Besnik Financial. All rights reserved.</span>
          <span>Powered by ASP.NET Core & Vue 3</span>
        </div>
      </div>
    </div>
  </footer>
</template>

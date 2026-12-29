<script setup>
import StatsSection from '../components/StatsSection.vue'
import HandoffSection from '../components/HandoffSection.vue'

defineProps({
  applicationsCount: {
    type: Number,
    default: 0
  }
})

defineEmits(['open-modal'])
</script>

<template>
  <div>
    <!-- Главный блок (Hero) -->
    <main class="max-w-7xl mx-auto px-6 pt-6 pb-20">
      <div class="grid grid-cols-1 lg:grid-cols-12 gap-12 items-center">
        <!-- Левая часть -->
        <div class="lg:col-span-5 space-y-6">
          <h1 class="text-5xl sm:text-6xl font-bold leading-[1.12] tracking-tight text-[#1A1A1A]">
            Banking <br />
            <span class="inline-block border-2 border-[#FF8A00] rounded-full px-5 py-0.5 my-1">
              more
            </span>
            smart
          </h1>

          <p class="text-gray-500 text-sm leading-relaxed max-w-xs">
            Meet the only spend management platform and corporate card.
          </p>

          <div class="pt-2">
            <button type="button" @click="$emit('open-modal')"
              class="group inline-flex items-center gap-4 text-sm font-semibold text-[#1A1A1A] cursor-pointer">
              <span
                class="w-11 h-11 bg-[#1A1A1A] text-white flex items-center justify-center group-hover:translate-x-1 transition-transform">
                <UIcon name="i-lucide-arrow-right" class="w-5 h-5" />
              </span>
              <span>Get your card</span>
            </button>
          </div>
        </div>

        <!-- Правая часть: Визуал карты -->
        <div class="lg:col-span-7">
          <div class="grid grid-cols-12 rounded-2xl overflow-hidden shadow-sm">
            <div
              class="col-span-12 sm:col-span-8 bg-[#5AB2E8] p-8 sm:p-10 min-h-75 flex items-center justify-center">
              <div
                class="w-full max-w-72.5 bg-white rounded-xl shadow-xl overflow-hidden -rotate-12 hover:rotate-0 transition-transform duration-300">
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
                <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-file-text" class="w-4 h-4" />
                </div>
                <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-info" class="w-4 h-4" />
                </div>
                <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-bar-chart-2" class="w-4 h-4" />
                </div>
                <div class="w-10 h-10 rounded-full bg-[#1A1A1A] text-white flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-user" class="w-4 h-4" />
                </div>
                <div class="w-10 h-10 rounded-full bg-[#1A1A1A] text-white flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-mail" class="w-4 h-4" />
                </div>
                <div class="w-10 h-10 rounded-full bg-white text-[#1A1A1A] flex items-center justify-center shadow-sm">
                  <UIcon name="i-lucide-help-circle" class="w-4 h-4" />
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Секция преимуществ -->
      <section class="mt-24 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8">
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
</template>

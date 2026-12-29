<script setup>
defineProps({
  customersCount: {
    type: Number,
    default: 0
  }
})
</script>

<template>
  <div>
    <!-- 1. Голубой блок (Social uniqueness) -->
    <section class="relative bg-[#D8EFFC] py-20 px-6">
      <!-- Декоративный синий круг на границе секций -->
      <div class="hidden sm:block w-12 h-12 rounded-full bg-[#52AEE5] absolute -top-6 left-1/2 -translate-x-1/2"></div>

      <div class="max-w-5xl mx-auto grid grid-cols-1 md:grid-cols-2 gap-12">
        <div class="space-y-3 max-w-xs mx-auto md:mx-0">
          <h3 class="text-xl font-bold leading-snug text-[#1A1A1A]">
            We Building <br />
            Social uniqueness
          </h3>
          <p class="text-xs text-gray-600 leading-relaxed">
            The marketing strategy lays out target markets and the value.
          </p>
        </div>

        <div class="space-y-3 max-w-xs mx-auto md:mx-0">
          <h3 class="text-xl font-bold leading-snug text-[#1A1A1A]">
            Social Media <br />
            beyond probability
          </h3>
          <p class="text-xs text-gray-600 leading-relaxed">
            Essentially a formula for how a business is going to compete,
          </p>
        </div>
      </div>
    </section>

    <!-- 2. Белый блок (1000+ Customer и сетка цифр) -->
    <section class="bg-white py-24 px-6 border-b border-gray-100">
      <div class="max-w-4xl mx-auto text-center space-y-5">
        <h2 class="text-4xl sm:text-5xl 3xl:text-7xl font-extrabold tracking-tight text-[#1A1A1A]">

          1000+ Customer
        </h2>

        <p class="text-xs text-gray-500 max-w-xl mx-auto leading-relaxed">
          Analyze any Business or Creator account—including your competitors—to find the imagery,
          visuals, and captions that drive audience engagement. Get social calendars planned faster
          and spend less time testing content strategies.
        </p>

        <!-- Таблица показателей -->
        <div class="mt-14 pt-2 border-y border-gray-300 grid grid-cols-2 md:grid-cols-4 divide-y md:divide-y-0 md:divide-x divide-gray-300">
          <div class="py-8 px-4 space-y-2">
            <div class="text-[10px] font-semibold tracking-[0.2em] uppercase text-gray-400">
              Product
            </div>
            <div class="text-xl font-bold text-[#1A1A1A]">
              10,0000+
            </div>
          </div>

          <div class="py-8 px-4 space-y-2">
            <div class="text-[10px] font-semibold tracking-[0.2em] uppercase text-gray-400">
              Likes
            </div>
            <div class="text-xl font-bold text-[#1A1A1A]">
              45600
            </div>
          </div>

          <div class="py-8 px-4 space-y-2">
            <div class="text-[10px] font-semibold tracking-[0.2em] uppercase text-gray-400">
              Sale
            </div>
            <div class="text-xl font-bold text-[#1A1A1A]">
              576864
            </div>
          </div>

          <div class="py-8 px-4 space-y-2">
            <div class="text-[10px] font-semibold tracking-[0.2em] uppercase text-gray-400">
              Customers
            </div>
            <div class="text-xl font-bold text-[#1A1A1A]">
              {{ customersCount > 0 ? `${947444 + customersCount}` : '947444' }}
            </div>
          </div>
        </div>
      </div>
    </section>
  </div>
</template>

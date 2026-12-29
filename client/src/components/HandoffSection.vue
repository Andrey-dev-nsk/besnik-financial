<template>
  <section class="bg-[#F8F9FA] py-24 px-6">
    <div class="max-w-7xl mx-auto grid grid-cols-1 lg:grid-cols-12 gap-16 items-center">

      <!-- Левая часть: Реальный виджет контроля лимитов команды -->
      <div class="lg:col-span-6 relative">
        <div class="bg-[#D8EFFC] rounded-3xl p-6 sm:p-10">
          <div class="bg-white rounded-2xl p-6 sm:p-8 shadow-xl space-y-8">
            <!-- Верхняя строка виджета -->
            <div class="flex justify-between items-start">
              <div>
                <h4 class="font-bold text-lg text-[#1A1A1A]">Corporate Spend</h4>
                <p class="text-xs text-gray-400">December 2026 • Active Team Limits</p>
              </div>
              <span
                class="inline-flex items-center px-2.5 py-1 rounded-full text-[11px] font-bold bg-emerald-100 text-emerald-800">
                +1.5% Cashback
              </span>
            </div>

            <!-- Шкала использования месячного лимита 85% -->
            <div class="flex flex-wrap items-center justify-between gap-4">
              <div class="text-xs space-y-1">
                <div><span class="font-bold text-[#1A1A1A]">85,000 ₽</span> <span class="text-gray-400">spent</span>
                </div>
                <div><span class="font-bold text-[#1A1A1A]">100,000 ₽</span> <span class="text-gray-400">limit</span>
                </div>
              </div>

              <div class="text-xs font-bold text-emerald-600">
                +1,275 ₽ <span class="text-gray-400 font-normal">earned</span>
              </div>

              <div class="w-full sm:w-44 space-y-1">
                <div class="text-right text-[10px] font-bold text-[#1A1A1A]">85% of limit</div>
                <div class="h-3 bg-orange-100 rounded-full overflow-hidden">
                  <div class="h-full w-[85%] bg-linear-to-r from-[#FF8A00] to-[#FFD147] rounded-full"></div>
                </div>
              </div>
            </div>

            <!-- Карточки держателей корпоративных карт -->
            <div class="grid grid-cols-3 gap-3 pt-2">
              <div class="border border-gray-100 rounded-xl p-3.5 space-y-5">
                <div class="flex justify-between items-center">
                  <span
                    class="w-7 h-7 rounded-full bg-indigo-600 text-white text-[10px] flex items-center justify-center font-bold">IP</span>
                  <span class="text-[9px] text-emerald-600 font-bold">ACTIVE</span>
                </div>
                <div>
                  <div class="text-xs font-bold text-[#1A1A1A] truncate">Ivan Petrov</div>
                  <div class="text-[10px] text-gray-400">•••• 5380</div>
                </div>
              </div>

              <div class="bg-[#1A1A1A] text-white rounded-xl p-3.5 space-y-5 shadow-md">
                <div class="flex justify-between items-center">
                  <span
                    class="w-7 h-7 rounded-full bg-purple-500 text-white text-[10px] flex items-center justify-center font-bold">AS</span>
                  <span class="text-[9px] text-[#FFD147] font-bold">ACTIVE</span>
                </div>
                <div>
                  <div class="text-xs font-bold truncate">Alex Smirnov</div>
                  <div class="text-[10px] text-gray-400">•••• 8412</div>
                </div>
              </div>

              <div class="border border-gray-100 rounded-xl p-3.5 space-y-5">
                <div class="flex justify-between items-center">
                  <span
                    class="w-7 h-7 rounded-full bg-fuchsia-600 text-white text-[10px] flex items-center justify-center font-bold">MK</span>
                  <span class="text-[9px] text-blue-500 font-bold">FROZEN</span>
                </div>
                <div>
                  <div class="text-xs font-bold text-[#1A1A1A] truncate">Maria Kim</div>
                  <div class="text-[10px] text-gray-400">•••• 1904</div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Правая часть: Реальное описание ценности финансового сервиса -->
      <div class="lg:col-span-6 space-y-8 lg:pl-8">
        <div class="space-y-4">
          <h2 class="text-4xl sm:text-5xl font-bold leading-tight text-[#1A1A1A]">
            Control team spend <br />
            in real time
          </h2>
          <p class="text-sm text-gray-500 max-w-md leading-relaxed">
            Issue virtual VISA cards for employees in seconds, set custom monthly budgets, and track every transaction
            automatically.
          </p>
        </div>

        <div class="space-y-6 pt-2">
          <div class="flex items-start gap-4">
            <div
              class="w-11 h-11 rounded-full bg-white shadow-sm flex items-center justify-center text-indigo-600 shrink-0">
              <UIcon name="i-lucide-shield-check" class="w-5 h-5" />
            </div>
            <div>
              <h3 class="font-bold text-base text-[#1A1A1A]">Smart Spend Limits</h3>
              <p class="text-xs text-gray-500 mt-1 max-w-xs leading-relaxed">
                Set individual monthly caps per card and freeze any card instantly with a single click.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-4">
            <div
              class="w-11 h-11 rounded-full bg-white shadow-sm flex items-center justify-center text-rose-500 shrink-0">
              <UIcon name="i-lucide-percent" class="w-5 h-5" />
            </div>
            <div>
              <h3 class="font-bold text-base text-[#1A1A1A]">Automated 1.5% Cashback</h3>
              <p class="text-xs text-gray-500 mt-1 max-w-xs leading-relaxed">
                Every business purchase automatically earns 1.5% cashback credited directly to your corporate balance.
              </p>
            </div>
          </div>
        </div>
      </div>

    </div>
  </section>
</template>

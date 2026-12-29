<template>
  <section class="bg-[#F8F9FA] py-24 px-6">
    <div class="max-w-7xl 3xl:max-w-[1720px] mx-auto grid grid-cols-1 lg:grid-cols-12 gap-16 items-center">

      <!-- Левая часть: Карточка дашборда -->
      <div class="lg:col-span-6 relative">
        <div class="bg-[#D8EFFC] rounded-3xl p-6 sm:p-10">
          <div class="bg-white rounded-2xl p-6 sm:p-8 shadow-xl space-y-8">
            <div class="flex justify-between items-start">
              <div>
                <h4 class="font-bold text-lg text-[#1A1A1A]">Custom . F</h4>
                <p class="text-xs text-gray-400">All years activity</p>
              </div>
              <span class="text-xs font-medium text-gray-400">Veyron speed</span>
            </div>

            <!-- Шкала прогресса 85% -->
            <div class="flex flex-wrap items-center justify-between gap-4">
              <div class="text-xs space-y-1">
                <div><span class="font-bold">2012</span> <span class="text-gray-400">start</span></div>
                <div><span class="font-bold">2019</span> <span class="text-gray-400">now</span></div>
              </div>

              <div class="text-xs font-bold text-[#1A1A1A]">
                80 mph <span class="text-gray-300 mx-1">•</span> 1254 nm
              </div>

              <div class="w-full sm:w-44 space-y-1">
                <div class="text-right text-[10px] font-bold text-[#1A1A1A]">85%</div>
                <div class="h-3 bg-orange-100 rounded-full overflow-hidden">
                  <div class="h-full w-[85%] bg-linear-to-r from-[#FF8A00] to-[#FFD147] rounded-full"></div>
                </div>
              </div>
            </div>

            <!-- Нижние мини-карточки участников -->
            <div class="grid grid-cols-3 gap-3 pt-2">
              <div class="border border-gray-100 rounded-xl p-3.5 space-y-6">
                <div class="flex justify-between items-center">
                  <span class="w-7 h-7 rounded-full bg-indigo-600 text-white text-[10px] flex items-center justify-center font-bold">U</span>
                  <span class="text-[9px] text-gray-400 font-semibold">DESIGN</span>
                </div>
                <div class="text-xs font-bold text-transparent select-none">User</div>
              </div>

              <div class="bg-[#1A1A1A] text-white rounded-xl p-3.5 space-y-6 shadow-md">
                <div class="flex justify-between items-center">
                  <span class="w-7 h-7 rounded-full bg-purple-500 text-white text-[10px] flex items-center justify-center font-bold">EB</span>
                  <span class="text-[9px] text-gray-400 font-semibold">DESIGN</span>
                </div>
                <div class="text-xs font-bold truncate">Emlen Beaver</div>
              </div>

              <div class="border border-gray-100 rounded-xl p-3.5 space-y-6">
                <div class="flex justify-between items-center">
                  <span class="w-7 h-7 rounded-full bg-fuchsia-600 text-white text-[10px] flex items-center justify-center font-bold">JH</span>
                  <span class="text-[9px] text-gray-400 font-semibold">MEKT</span>
                </div>
                <div class="text-xs font-bold text-[#1A1A1A] truncate">Jaquon Hart</div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Правая часть: Текст и пункты -->
      <div class="lg:col-span-6 space-y-8 lg:pl-8">
        <div class="space-y-4">
          <h2 class="text-4xl sm:text-5xl 3xl:text-6xl font-bold leading-tight text-[#1A1A1A]">
            Handoff your work <br />
            smarter now
          </h2>
          <p class="text-sm text-gray-500 max-w-md leading-relaxed">
            Create documentation for the collaborators (i.e. designers or devs) directly in your design file.
          </p>
        </div>

        <div class="space-y-6 pt-2">
          <div class="flex items-start gap-4">
            <div class="w-11 h-11 rounded-full bg-white shadow-sm flex items-center justify-center text-indigo-600 shrink-0">
              <UIcon name="i-lucide-file-text" class="w-5 h-5" />
            </div>
            <div>
              <h3 class="font-bold text-base text-[#1A1A1A]">Strategic</h3>
              <p class="text-xs text-gray-500 mt-1 max-w-xs leading-relaxed">
                Suggests that the component spacing between cards and elements.
              </p>
            </div>
          </div>

          <div class="flex items-start gap-4">
            <div class="w-11 h-11 rounded-full bg-white shadow-sm flex items-center justify-center text-rose-500 shrink-0">
              <UIcon name="i-lucide-calendar" class="w-5 h-5" />
            </div>
            <div>
              <h3 class="font-bold text-base text-[#1A1A1A]">Work schedule</h3>
              <p class="text-xs text-gray-500 mt-1 max-w-xs leading-relaxed">
                Work schedule is the time an employee is expected to be on the job
              </p>
            </div>
          </div>
        </div>
      </div>

    </div>
  </section>
</template>

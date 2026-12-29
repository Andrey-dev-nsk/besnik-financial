<script setup>
import { ref, onMounted } from 'vue'

const HOST = 'localhost:5198'
const token = ref(localStorage.getItem('besnik_token') || '')
const loginForm = ref({ username: 'admin', password: 'AdminPassword123!' })
const showPassword = ref(false)

const loginError = ref('')

const summary = ref(null)
const applications = ref([])
const issuedCards = ref([])
const payAmount = ref({})
const payMerchant = ref({})

const authHeaders = () => ({
  'Content-Type': 'application/json',
  'Authorization': `Bearer ${token.value}`
})

const login = async () => {
  loginError.value = ''
  try {
    const res = await fetch(`http://${HOST}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(loginForm.value)
    })
    const text = await res.text()
    const data = text ? JSON.parse(text) : {}
    if (!res.ok) throw new Error(data.message || `Ошибка сервера (код ${res.status})`)

    token.value = data.token
    localStorage.setItem('besnik_token', data.token)
    await loadAllData()
  } catch (err) {
    loginError.value = err.message
  }
}

const logout = () => {
  token.value = ''
  localStorage.removeItem('besnik_token')
}

const loadAllData = async () => {
  if (!token.value) return
  try {
    const [sumRes, appRes, cardRes] = await Promise.all([
      fetch(`http://${HOST}/api/analytics/summary`, { headers: authHeaders() }),
      fetch(`http://${HOST}/api/cards`, { headers: authHeaders() }),
      fetch(`http://${HOST}/api/issued-cards`, { headers: authHeaders() })
    ])

    if (sumRes.status === 401) return logout()

    summary.value = await sumRes.json()
    applications.value = await appRes.json()
    issuedCards.value = await cardRes.json()
  } catch (err) {
    console.error('Ошибка загрузки админки:', err)
  }
}

const approveApplication = async (id) => {
  await fetch(`http://${HOST}/api/cards/${id}/status`, {
    method: 'PATCH',
    headers: authHeaders(),
    body: JSON.stringify({ status: 'Approved' })
  })
  await loadAllData()
}

const deleteApplication = async (id) => {
  await fetch(`http://${HOST}/api/cards/${id}`, {
    method: 'DELETE',
    headers: authHeaders()
  })
  await loadAllData()
}

const processPayment = async (cardId) => {
  const amount = Number(payAmount.value[cardId] || 0)
  const merchant = payMerchant.value[cardId] || 'Cloud Service'
  if (amount <= 0) return

  const res = await fetch(`http://${HOST}/api/issued-cards/${cardId}/pay`, {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify({ merchant, amount })
  })

  if (!res.ok) {
    const err = await res.json()
    alert(err.message || 'Ошибка оплаты')
    return
  }

  payAmount.value[cardId] = ''
  payMerchant.value[cardId] = ''
  await loadAllData()
}

const toggleFreeze = async (card) => {
  const nextStatus = card.status === 'Active' ? 'Frozen' : 'Active'
  await fetch(`http://${HOST}/api/issued-cards/${card.id}/status`, {
    method: 'PATCH',
    headers: authHeaders(),
    body: JSON.stringify({ status: nextStatus })
  })
  await loadAllData()
}

onMounted(loadAllData)
</script>
<template>
  <section class="max-w-7xl mx-auto px-6 py-12 min-h-[75vh]">
    <!-- 1. Форма входа, если нет JWT-токена -->
    <div v-if="!token" class="max-w-md mx-auto bg-white p-8 rounded-3xl border border-gray-100 shadow-sm space-y-6">
      <div class="space-y-1">
        <h1 class="text-2xl font-bold text-[#1A1A1A]">Besnik Admin Panel</h1>
        <p class="text-xs text-gray-500">Войдите для управления картами и финансовым процессингом</p>
      </div>

      <form @submit.prevent="login" class="space-y-4">
        <div>
          <label class="block text-xs font-semibold text-gray-700 mb-1">Логин</label>
          <UInput v-model="loginForm.username" required class="w-full" />
        </div>

        <div>
          <label class="block text-xs font-semibold text-gray-700 mb-1">Пароль</label>
          <div class="relative">
            <UInput v-model="loginForm.password" :type="showPassword ? 'text' : 'password'" required class="w-full" />
            <button type="button" @click="showPassword = !showPassword"
              class="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-white transition cursor-pointer flex items-center"
              aria-label="Показать или скрыть пароль">
              <UIcon :name="showPassword ? 'i-lucide-eye-off' : 'i-lucide-eye'" class="w-4 h-4" />
            </button>
          </div>
        </div>

        <p v-if="loginError" class="text-xs text-red-600 font-medium">{{ loginError }}</p>

        <button type="submit"
          class="w-full bg-[#1A1A1A] text-white text-xs font-semibold py-3 rounded-xl hover:bg-black/85 transition cursor-pointer">
          Войти по JWT
        </button>
      </form>

    </div>

    <!-- 2. Закрытый кабинет администратора -->
    <div v-else class="space-y-10">
      <div class="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 class="text-3xl font-bold text-[#1A1A1A]">Financial Processing Dashboard</h1>
          <p class="text-xs text-gray-500">Управление корпоративными картами, лимитами и кэшбэком 1.5%</p>
        </div>
        <button type="button" @click="logout"
          class="text-xs font-semibold px-4 py-2 rounded-lg border border-gray-300 hover:bg-gray-100 transition cursor-pointer">
          Выйти
        </button>
      </div>

      <!-- Сводная финансовая аналитика из PostgreSQL -->
      <div v-if="summary" class="grid grid-cols-2 lg:grid-cols-4 gap-5">
        <div class="bg-white p-6 rounded-2xl border border-gray-100">
          <div class="text-[11px] font-semibold text-gray-400 uppercase">Заявки (Одобрено / Всего)</div>
          <div class="text-2xl font-extrabold text-[#1A1A1A] mt-1">
            {{ summary.applications.approved }} / {{ summary.applications.total }}
          </div>
        </div>
        <div class="bg-white p-6 rounded-2xl border border-gray-100">
          <div class="text-[11px] font-semibold text-gray-400 uppercase">Активных карт VISA</div>
          <div class="text-2xl font-extrabold text-[#5AB2E8] mt-1">{{ summary.cards.active }}</div>
        </div>
        <div class="bg-white p-6 rounded-2xl border border-gray-100">
          <div class="text-[11px] font-semibold text-gray-400 uppercase">Общий оборот</div>
          <div class="text-2xl font-extrabold text-[#1A1A1A] mt-1">{{ summary.finances.totalTurnover }} ₽</div>
        </div>
        <div class="bg-white p-6 rounded-2xl border border-gray-100">
          <div class="text-[11px] font-semibold text-gray-400 uppercase">Выплачено кэшбэка (1.5%)</div>
          <div class="text-2xl font-extrabold text-emerald-600 mt-1">{{ summary.finances.totalCashbackPaid }} ₽</div>
        </div>
      </div>
      <!-- Список заявок на выпуск карт -->
      <div class="bg-white p-6 sm:p-8 rounded-3xl border border-gray-100 space-y-5">
        <h2 class="text-lg font-bold text-[#1A1A1A]">Заявки на выпуск карт ({{ applications.length }})</h2>

        <div class="overflow-x-auto">
          <table class="w-full text-left text-xs">
            <thead class="border-b border-gray-200 text-gray-400 uppercase">
              <tr>
                <th class="py-3">Клиент</th>
                <th class="py-3">Контакты</th>
                <th class="py-3">Статус</th>
                <th class="py-3 text-right">Действия</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-gray-100">
              <tr v-for="app in applications" :key="app.id">
                <td class="py-3.5 font-bold text-[#1A1A1A]">{{ app.fullName }}</td>
                <td class="py-3.5 text-gray-500">{{ app.email }} • {{ app.phone }}</td>
                <td class="py-3.5">
                  <span
                    :class="app.status === 'Approved' ? 'bg-emerald-100 text-emerald-800' : 'bg-amber-100 text-amber-800'"
                    class="px-2.5 py-0.5 rounded-full text-[11px] font-semibold">
                    {{ app.status }}
                  </span>
                </td>
                <td class="py-3.5 text-right space-x-2">
                  <button v-if="app.status !== 'Approved'" type="button" @click="approveApplication(app.id)"
                    class="bg-[#1A1A1A] text-white px-3 py-1.5 rounded-lg font-semibold hover:bg-black/80 cursor-pointer">
                    Одобрить и выпустить VISA
                  </button>
                  <button type="button" @click="deleteApplication(app.id)"
                    class="text-red-500 hover:underline px-2 py-1 cursor-pointer">
                    Удалить
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Выпущенные корпоративные карты VISA и процессинг -->
      <div class="space-y-5">
        <h2 class="text-lg font-bold text-[#1A1A1A]">Выпущенные карты VISA ({{ issuedCards.length }})</h2>

        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div v-for="card in issuedCards" :key="card.id"
            class="bg-white p-6 rounded-3xl border border-gray-100 shadow-sm space-y-5">
            <div class="flex justify-between items-start">
              <div>
                <div class="font-mono text-base font-bold tracking-wider text-[#1A1A1A]">
                  {{ card.cardNumber.replace(/(.{4})/g, '$1 ').trim() }}
                </div>
                <div class="text-xs text-gray-500 mt-0.5">
                  {{ card.holderName }} • EXP {{ card.expiryDate }} • CVV {{ card.cvv }}
                </div>
              </div>

              <button type="button" @click="toggleFreeze(card)"
                :class="card.status === 'Active' ? 'bg-emerald-100 text-emerald-800' : 'bg-blue-100 text-blue-800'"
                class="px-3 py-1 rounded-full text-xs font-bold cursor-pointer">
                {{ card.status === 'Active' ? 'Active (Заморозить)' : 'Frozen (Разморозить)' }}
              </button>
            </div>

            <!-- Лимиты и кэшбэк -->
            <div class="grid grid-cols-3 gap-3 bg-[#F8F9FA] p-4 rounded-2xl text-xs">
              <div>
                <div class="text-gray-400">Потрачено</div>
                <div class="font-bold text-[#1A1A1A] mt-0.5">{{ card.spentThisMonth }} ₽</div>
              </div>
              <div>
                <div class="text-gray-400">Лимит / мес</div>
                <div class="font-bold text-[#1A1A1A] mt-0.5">{{ card.monthlyLimit }} ₽</div>
              </div>
              <div>
                <div class="text-gray-400">Кэшбэк 1.5%</div>
                <div class="font-bold text-emerald-600 mt-0.5">+{{ card.cashbackBalance }} ₽</div>
              </div>
            </div>

            <!-- Форма проведения тестового платежа -->
            <form @submit.prevent="processPayment(card.id)" class="flex gap-2">
              <UInput v-model="payMerchant[card.id]" placeholder="Магазин (напр. AWS)" class="flex-1" />
              <UInput v-model="payAmount[card.id]" type="number" placeholder="Сумма ₽" class="w-28" />
              <button type="submit"
                class="bg-[#1A1A1A] text-white text-xs font-semibold px-4 py-2 rounded-lg hover:bg-black/85 cursor-pointer">
                Оплатить
              </button>
            </form>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>

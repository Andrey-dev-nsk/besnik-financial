<script setup>
import { ref } from 'vue'

defineEmits(['back'])

const HOST = 'localhost:5198'
const isLoading = ref(false)
const statusMessage = ref('')
const isError = ref(false)

const form = ref({
  name: '',
  email: '',
  message: ''
})

const sendMessage = async () => {
  isLoading.value = true
  statusMessage.value = ''
  isError.value = false

  try {
    const res = await fetch(`http://${HOST}/api/contacts`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(form.value)
    })

    if (!res.ok) throw new Error('Ошибка сервера')

    statusMessage.value = 'Message sent! Our corporate support team will contact you shortly.'
    form.value = { name: '', email: '', message: '' }
  } catch (err) {
    isError.value = true
    statusMessage.value = 'Failed to send message. Please check server connection.'
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <section class="max-w-7xl mx-auto px-6 py-12 min-h-[70vh]">
    <button type="button" @click="$emit('back')"
      class="inline-flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-gray-500 hover:text-[#1A1A1A] mb-8 transition cursor-pointer">
      <UIcon name="i-lucide-arrow-left" class="w-4 h-4" />
      <span>Back to Home</span>
    </button>

    <div class="grid grid-cols-1 lg:grid-cols-12 gap-12 items-start">
      <div class="lg:col-span-5 space-y-6">
        <h1 class="text-4xl sm:text-5xl font-bold tracking-tight text-[#1A1A1A]">
          Get in touch with Besnik
        </h1>
        <p class="text-sm text-gray-500 leading-relaxed">
          Have questions about corporate card limits, API integration, or custom cashback rates for your team? Send us a
          message directly.
        </p>

        <div class="space-y-4 pt-4 text-xs text-gray-600">
          <div class="flex items-center gap-3">
            <UIcon name="i-lucide-mail" class="w-4 h-4 text-[#1A1A1A]" />
            <span>support@besnik.dev</span>
          </div>
          <div class="flex items-center gap-3">
            <UIcon name="i-lucide-map-pin" class="w-4 h-4 text-[#1A1A1A]" />
            <span>Novosibirsk / Moscow, Financial District</span>
          </div>
        </div>
      </div>

      <div class="lg:col-span-7 bg-white p-8 rounded-3xl border border-gray-100 shadow-sm">
        <form @submit.prevent="sendMessage" class="space-y-5">
          <div>
            <label class="block text-xs font-semibold text-gray-700 mb-1.5">Your Name</label>
            <UInput v-model="form.name" placeholder="Alexey Smirnov" required class="w-full" />
          </div>

          <div>
            <label class="block text-xs font-semibold text-gray-700 mb-1.5">Corporate Email</label>
            <UInput v-model="form.email" type="email" placeholder="alex@company.ru" required class="w-full" />
          </div>

          <div>
            <label class="block text-xs font-semibold text-gray-700 mb-1.5">Message</label>
            <UTextarea v-model="form.message" placeholder="Tell us about your team size and card needs..." :rows="4"
              required class="w-full" />
          </div>

          <p v-if="statusMessage" :class="isError ? 'text-red-600' : 'text-emerald-600'" class="text-xs font-medium">
            {{ statusMessage }}
          </p>

          <button type="submit" :disabled="isLoading"
            class="bg-[#1A1A1A] text-white text-xs font-semibold px-8 py-3.5 rounded-xl hover:bg-black/85 transition cursor-pointer disabled:opacity-50">
            {{ isLoading ? 'Sending...' : 'Send Message' }}
          </button>
        </form>
      </div>
    </div>
  </section>
</template>

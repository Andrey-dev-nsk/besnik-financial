import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'
import ui from "@nuxt/ui/vite"

export default defineConfig({
  plugins: [
    vue(),
    ui()
  ]
})

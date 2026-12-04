import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'
import { fileURLToPath, URL } from 'node:url'

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
  },
  server: {
    // 之後串接 API 時使用：/api、/uploads、/images 轉給後端（CarShop 的 http 位址）
    proxy: {
      '/api': 'http://localhost:5054',
      '/uploads': 'http://localhost:5054',
      '/images': 'http://localhost:5054',
    },
  },
})

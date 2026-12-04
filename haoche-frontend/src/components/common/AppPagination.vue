<script setup lang="ts">
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
// 頁碼計算（含 … 省略）之後寫互動時再做，先固定顯示
defineProps<{ page: number; totalPages: number }>()
</script>

<template>
  <nav class="flex items-center justify-center gap-1.5 mt-10" aria-label="分頁">
    <button type="button" :disabled="page <= 1" aria-label="上一頁" class="w-10 h-10 rounded-full bg-white border border-gray-200 flex items-center justify-center disabled:opacity-30"><ChevronLeft class="w-4 h-4" /></button>
    <button type="button" aria-current="page" class="w-10 h-10 rounded-full bg-brand-black text-white text-sm font-semibold">1</button>
    <button type="button" class="w-10 h-10 rounded-full bg-white border border-gray-200 text-sm font-medium hover:border-brand-black">2</button>
    <button type="button" class="w-10 h-10 rounded-full bg-white border border-gray-200 text-sm font-medium hover:border-brand-black">3</button>
    <span class="w-10 text-center text-gray-400">…</span>
    <button type="button" class="w-10 h-10 rounded-full bg-white border border-gray-200 text-sm font-medium hover:border-brand-black">{{ totalPages }}</button>
    <button type="button" :disabled="page >= totalPages" aria-label="下一頁" class="w-10 h-10 rounded-full bg-white border border-gray-200 flex items-center justify-center hover:border-brand-black disabled:opacity-30"><ChevronRight class="w-4 h-4" /></button>
  </nav>
</template>

<script setup lang="ts">
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
defineProps<{ page: number; totalPages: number }>()
const emit = defineEmits<{change:[page:number]}>()
</script>

<template>
  <nav class="flex items-center justify-center gap-1.5 mt-10" aria-label="分頁">
    <button type="button" :disabled="page <= 1" @click="emit('change', page - 1)" aria-label="上一頁" class="w-10 h-10 rounded-full bg-white border border-gray-200 flex items-center justify-center disabled:opacity-30"><ChevronLeft class="w-4 h-4" /></button>
    <button
      type="button"
      v-for="n in totalPages"
      :key="n"
      @click="emit('change', n)"
      :aria-current="n === page ? 'page' : undefined"
      class="w-10 h-10 rounded-full text-sm font-semibold"
      :class="n === page ? 'bg-brand-black text-white' : 'bg-white border border-gray-200 hover:border-brand-black'"
    >
      {{ n }}
    </button>
    <button type="button" :disabled="page >= totalPages" @click="emit('change', page + 1)" aria-label="下一頁" class="w-10 h-10 rounded-full bg-white border border-gray-200 flex items-center justify-center hover:border-brand-black disabled:opacity-30"><ChevronRight class="w-4 h-4" /></button>
  </nav>
</template>

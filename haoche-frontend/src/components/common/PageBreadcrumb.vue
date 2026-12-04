<script setup lang="ts">
import { ChevronRight, ArrowLeft } from 'lucide-vue-next'
defineProps<{ items: { label: string; to?: string }[]; back?: { label: string; to: string } }>()
</script>

<template>
  <div class="bg-white border-b border-gray-200">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex flex-wrap items-center justify-between gap-3">
      <nav class="flex flex-wrap items-center gap-2 text-xs sm:text-sm text-gray-500 min-w-0" aria-label="麵包屑">
        <template v-for="(item, i) in items" :key="i">
          <RouterLink v-if="item.to" :to="item.to" class="hover:text-brand-black transition-colors">{{ item.label }}</RouterLink>
          <span v-else class="text-brand-black font-semibold truncate max-w-[220px] sm:max-w-md">{{ item.label }}</span>
          <ChevronRight v-if="i < items.length - 1" class="w-3.5 h-3.5 text-gray-400" />
        </template>
      </nav>
      <RouterLink v-if="back" :to="back.to" class="inline-flex items-center gap-1.5 text-xs sm:text-sm font-semibold text-gray-700 hover:text-brand-accent transition-colors">
        <ArrowLeft class="w-4 h-4" />{{ back.label }}
      </RouterLink>
    </div>
  </div>
</template>

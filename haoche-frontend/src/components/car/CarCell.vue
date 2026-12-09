<script setup lang="ts">
import type { CarBrief } from '@/types'
import { imageOrDefault } from '@/utils/car'
defineProps<{ car: CarBrief; sub?: string }>()
</script>

<template>
  <RouterLink :to="`/cars/${car.id}`" class="flex items-center gap-4 group min-w-0">
    <img :src="imageOrDefault(car.primaryImageUrl)" alt="" class="w-24 h-16 sm:w-28 sm:h-[72px] rounded-xl object-cover bg-gray-100 shrink-0" />
    <span class="min-w-0">
      <span class="block text-[11px] font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</span>
      <span class="block font-bold group-hover:text-brand-accent transition-colors truncate">{{ car.model }}</span>
      <span class="block text-xs text-gray-500 mt-0.5">{{ sub ?? `${car.productionYear} 年式 · ${car.branchName}` }}</span>
    </span>
  </RouterLink>
</template>

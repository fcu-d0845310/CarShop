<script setup lang="ts">
import type { Car } from '@/types'
import { branchById } from '@/mock'
import { primaryImage } from '@/utils/format'
defineProps<{ car: Car; sub?: string }>()
</script>

<template>
  <RouterLink :to="`/cars/${car.id}`" class="flex items-center gap-4 group min-w-0">
    <img :src="primaryImage(car)" alt="" class="w-24 h-16 sm:w-28 sm:h-[72px] rounded-xl object-cover bg-gray-100 shrink-0" />
    <span class="min-w-0">
      <span class="block text-[11px] font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</span>
      <span class="block font-bold group-hover:text-brand-accent transition-colors truncate">{{ car.model }}</span>
      <span class="block text-xs text-gray-500 mt-0.5">{{ sub ?? `${car.productionYear} 年式 · ${branchById(car.branchId).name}` }}</span>
    </span>
  </RouterLink>
</template>

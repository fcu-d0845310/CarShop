<script setup lang="ts">
import type { CarBrief } from '@/types'
import { formatPrice } from '@/utils/format'
import { imageOrDefault } from '@/utils/car'
defineProps<{ car: CarBrief }>()
</script>

<template>
  <div class="flex items-center gap-4 p-3 rounded-2xl bg-brand-gray/80 border border-gray-200/70">
    <img :src="imageOrDefault(car.primaryImageUrl)" alt="" class="w-24 h-16 rounded-xl object-cover bg-gray-200 shrink-0" />
    <div class="min-w-0">
      <p class="text-[11px] font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</p>
      <p class="font-bold text-brand-black truncate">{{ car.model }}</p>
      <p class="text-xs text-gray-500 mt-0.5">{{ car.productionYear }} 年式 · {{ car.branchName }}<template v-if="car.sellingPrice !== undefined"> · <b class="text-brand-black">{{ formatPrice(car.sellingPrice) }}</b></template></p>
    </div>
  </div>
</template>

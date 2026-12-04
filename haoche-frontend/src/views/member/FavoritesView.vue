<script setup lang="ts">
import { Heart, ArrowRight } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import { branchById, carById, favorites } from '@/mock'
import { formatDate, formatMileageWan, formatPrice, primaryImage } from '@/utils/format'

// 之後：GET /api/me/favorites（含車輛目前狀態）、DELETE /api/cars/{id}/favorite
const list = favorites.map((f) => ({ ...f, car: carById(f.carId) }))
</script>

<template>
  <SectionCard title="我的收藏" description="收藏的車輛會顯示目前狀態，可以隨時回來查看。">
    <div v-if="list.length" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
      <article v-for="{ car, createdAt } in list" :key="car.id" :class="{ 'opacity-60': car.status === 'Sold' }" class="rounded-2xl border border-gray-200 overflow-hidden flex flex-col">
        <RouterLink :to="`/cars/${car.id}`" class="relative aspect-[16/9] bg-gray-100">
          <img :src="primaryImage(car)" alt="" class="w-full h-full object-cover" />
          <StatusBadge :status="car.status" class="absolute top-3 left-3 shadow-sm" />
        </RouterLink>
        <div class="p-5 flex-1 flex flex-col">
          <p class="text-[11px] font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</p>
          <p class="font-bold">{{ car.model }}</p>
          <p class="text-xs text-gray-500 mt-1">{{ car.productionYear }} 年式 · {{ formatMileageWan(car.mileage) }} · {{ branchById(car.branchId).name }}</p>
          <div class="flex items-end justify-between gap-3 mt-auto pt-4">
            <div><p class="text-[11px] text-gray-400">售價</p><p class="text-lg font-bold whitespace-nowrap">{{ formatPrice(car.sellingPrice) }}</p></div>
            <div class="flex gap-2">
              <button type="button" class="px-3 py-2 rounded-xl border border-gray-200 hover:border-brand-accent hover:text-brand-accent text-xs font-semibold text-gray-600">移除</button>
              <RouterLink :to="`/cars/${car.id}`" class="px-4 py-2 rounded-xl bg-brand-black hover:bg-brand-accent text-white text-xs font-semibold">查看</RouterLink>
            </div>
          </div>
          <p class="text-[11px] text-gray-400 mt-3">收藏於 {{ formatDate(createdAt) }}</p>
        </div>
      </article>
    </div>
    <EmptyState v-else :icon="Heart" title="還沒有收藏的車輛" description="在車輛卡片或車輛頁按愛心，就能收藏追蹤。">
      <RouterLink to="/cars" class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold">去逛車輛<ArrowRight class="w-4 h-4" /></RouterLink>
    </EmptyState>
  </SectionCard>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { Heart, MapPin, ChevronRight } from 'lucide-vue-next'
import type { CarListItem } from '@/types'
import { FUEL_LABEL, TRANSMISSION_LABEL } from '@/constants'
import { formatMileageWan, formatPrice } from '@/utils/format'
import { carName, imageOrDefault } from '@/utils/car'
import { getErrorMessage } from '@/api/errors'
import { useFavoriteStore } from '@/stores/favorites'
import { useToastStore } from '@/stores/toast'
import { useRequireLogin } from '@/composables/useRequireLogin'

const props = defineProps<{ car: CarListItem }>()
const favorites = useFavoriteStore()
const toast = useToastStore()
const requireLogin = useRequireLogin()

const favorited = computed(() => favorites.has(props.car.id))
const specs = computed(() => [
  TRANSMISSION_LABEL[props.car.transmission],
  `${props.car.seats} 人座`,
])

// 收藏或取消收藏；未登入時開啟登入彈窗
function toggleFavorite() {
  requireLogin(async () => {
    try {
      await favorites.toggle(props.car.id)
    } catch (e) {
      toast.show(getErrorMessage(e))
    }
  })
}
</script>

<template>
  <article class="group rounded-2xl overflow-hidden bg-white shadow-sm hover:shadow-xl border border-gray-100 transition-all duration-300 flex flex-col justify-between">
    <div>
      <div class="relative">
        <RouterLink :to="`/cars/${car.id}`" class="block relative aspect-[16/10] bg-gray-100 overflow-hidden">
          <img :src="imageOrDefault(car.primaryImageUrl)" :alt="carName(car)" class="w-full h-full object-cover card-image-zoom" />
          <div class="absolute top-3 left-3 flex items-center gap-1.5">
            <span class="bg-brand-black/90 backdrop-blur-sm text-white text-xs font-medium px-3 py-1 rounded-full">{{ car.productionYear }} 年式</span>
            <span class="bg-white/95 text-brand-black text-xs font-semibold px-3 py-1 rounded-full shadow-sm">{{ formatMileageWan(car.mileage) }}</span>
          </div>
          <span class="absolute bottom-3 right-3 bg-brand-accent text-white text-xs font-medium px-3 py-1 rounded-md shadow-sm">{{ FUEL_LABEL[car.fuelType] }}</span>
        </RouterLink>
        <button
          type="button"
          @click="toggleFavorite"
          :aria-label="favorited ? '取消收藏' : '加入收藏'"
          :class="favorited ? 'bg-brand-accent text-white' : 'bg-white/95 text-brand-black hover:text-brand-accent'"
          class="absolute top-3 right-3 w-9 h-9 rounded-full shadow-sm flex items-center justify-center transition-colors"
        >
          <Heart :class="favorited && 'fill-current'" class="w-4 h-4" />
        </button>
      </div>
      <div class="p-5 sm:p-6">
        <div class="flex items-center justify-between gap-2 mb-1">
          <span class="text-xs font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</span>
          <span class="text-[11px] text-gray-400 flex items-center gap-1"><MapPin class="w-3 h-3" />{{ car.branchName }}</span>
        </div>
        <RouterLink :to="`/cars/${car.id}`" class="block text-lg font-bold text-brand-black hover:text-brand-accent transition-colors truncate mb-3.5">{{ car.model }}</RouterLink>
        <div class="flex flex-wrap gap-1.5">
          <span v-for="s in specs" :key="s" class="bg-gray-100 text-gray-700 text-xs px-2.5 py-1 rounded font-medium">{{ s }}</span>
        </div>
      </div>
    </div>
    <div class="px-5 sm:px-6 pb-5 sm:pb-6 pt-4 border-t border-gray-100 flex items-center justify-between gap-2">
      <div>
        <p class="text-[11px] text-gray-400 font-medium mb-0.5">售價</p>
        <p class="text-xl font-bold text-brand-black tracking-tight whitespace-nowrap">{{ formatPrice(car.sellingPrice) }}</p>
      </div>
      <RouterLink :to="`/cars/${car.id}`" class="bg-brand-black hover:bg-brand-accent text-white text-xs sm:text-sm font-semibold px-4 py-2.5 rounded-full transition-colors inline-flex items-center gap-1.5 shrink-0 shadow-sm">
        查看詳情<ChevronRight class="w-4 h-4" />
      </RouterLink>
    </div>
  </article>
</template>

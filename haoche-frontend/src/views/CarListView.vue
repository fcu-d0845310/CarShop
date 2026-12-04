<script setup lang="ts">
import { computed } from 'vue'
import { ChevronRight, ChevronDown, Filter, SlidersHorizontal, X, Car as CarIcon, RotateCcw } from 'lucide-vue-next'
import CarCard from '@/components/car/CarCard.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import { branches, cars, favorites } from '@/mock'
import { CAR_SORTS, FUEL_LABEL, PRICE_PRESETS, TRANSMISSION_LABEL } from '@/constants'
import { usePreview } from '@/composables/usePreview'

// 篩選條件（REQUIREMENTS 里程碑 1）：分店、品牌、價格區間、燃料、變速箱、座位數；只顯示上架中的車
const { isLoggedIn, state } = usePreview()
const available = cars.filter((c) => c.status === 'Available')
const brands = [...new Set(available.map((c) => c.brand))].sort()

// ---- 版面預覽：?state=filter 有套用篩選、?state=empty 沒有結果 ----
const filtered = computed(() => state.value === 'filter')
const list = computed(() => (state.value === 'empty' ? [] : filtered.value ? available.filter((c) => c.fuelType === 'Hybrid') : available))
const tags = computed(() => (filtered.value || state.value === 'empty' ? ['燃料：油電', '價格：50–100 萬'] : []))
const isFav = (id: number) => isLoggedIn.value && favorites.some((f) => f.carId === id)
const chip = (on: boolean) => (on ? 'bg-brand-black text-white' : 'bg-brand-gray text-gray-700 hover:bg-gray-200')
</script>

<template>
  <main class="pt-20 min-h-screen">
    <div class="bg-brand-black text-white border-b border-white/10">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10 md:py-12 flex flex-col md:flex-row md:items-end justify-between gap-4">
        <div>
          <nav class="flex items-center gap-2 text-xs text-gray-400 mb-3"><RouterLink to="/" class="hover:text-white">首頁</RouterLink><ChevronRight class="w-3.5 h-3.5" /><span class="text-white font-medium">車輛列表</span></nav>
          <h1 class="text-3xl sm:text-4xl font-bold tracking-tight">車輛列表</h1>
          <p class="text-gray-400 text-sm sm:text-base mt-2">三家分店的上架車輛，點進去可以預約賞車、議價或線上付訂。</p>
        </div>
        <button type="button" class="lg:hidden inline-flex items-center justify-center gap-2 bg-white text-brand-black font-semibold text-sm px-5 py-3 rounded-xl shadow-sm">
          <SlidersHorizontal class="w-4 h-4 text-brand-accent" />條件篩選
          <span v-if="tags.length" class="px-2 py-0.5 text-xs rounded-full bg-brand-accent text-white">{{ tags.length }}</span>
        </button>
      </div>
    </div>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-12 flex flex-col lg:flex-row items-start gap-8">
      <div class="w-full lg:w-3/4 order-2 lg:order-1">
        <div class="bg-white rounded-2xl p-4 sm:p-5 shadow-sm border border-gray-100 mb-6">
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <p class="flex items-center gap-2.5 text-sm sm:text-base text-gray-700"><span class="w-2.5 h-2.5 rounded-full bg-brand-accent"></span>共 <span class="text-xl font-bold text-brand-black mx-1">{{ list.length }}</span> 輛車</p>
            <div class="flex items-center gap-2.5">
              <label for="sort" class="text-xs font-medium text-gray-500 whitespace-nowrap">排序：</label>
              <select id="sort" class="bg-brand-gray border border-gray-200 text-sm font-medium rounded-xl px-3.5 py-2 focus:outline-none focus:border-brand-black cursor-pointer">
                <option v-for="s in CAR_SORTS" :key="s.key" :value="s.key">{{ s.label }}</option>
              </select>
            </div>
          </div>
          <div v-if="tags.length" class="flex flex-wrap items-center gap-2 mt-4 pt-3.5 border-t border-gray-100">
            <span class="text-xs text-gray-400 mr-1">已套用篩選：</span>
            <span v-for="t in tags" :key="t" class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-brand-gray text-xs font-medium border border-gray-200">
              {{ t }}<button type="button" aria-label="移除篩選" class="w-4 h-4 rounded-full hover:bg-gray-300 flex items-center justify-center text-gray-500"><X class="w-3 h-3" /></button>
            </span>
            <button type="button" class="text-xs text-brand-accent hover:underline font-medium ml-auto">重設全部</button>
          </div>
        </div>

        <div v-if="list.length" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6">
          <CarCard v-for="car in list" :key="car.id" :car="car" :favorited="isFav(car.id)" />
        </div>
        <div v-else class="bg-white rounded-2xl border border-gray-100 shadow-sm">
          <EmptyState :icon="CarIcon" title="找不到符合條件的車輛" description="放寬價格或其他條件試試看，或重設篩選瀏覽全部車輛。">
            <button type="button" class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold"><RotateCcw class="w-4 h-4" />重設所有篩選</button>
          </EmptyState>
        </div>
      </div>

      <aside class="hidden lg:block w-full lg:w-1/4 order-1 lg:order-2 lg:sticky lg:top-24">
        <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 space-y-6">
          <div class="flex items-center justify-between pb-4 border-b border-gray-100">
            <h2 class="flex items-center gap-2 text-base font-bold"><Filter class="w-4 h-4 text-brand-accent" />條件篩選</h2>
            <button type="button" class="text-xs font-medium text-gray-500 hover:text-brand-accent underline underline-offset-2">清除全部</button>
          </div>
          <div>
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-2.5">分店</p>
            <div class="relative">
              <select class="w-full appearance-none bg-brand-gray border border-gray-200 text-sm font-medium rounded-xl px-3.5 py-2.5 pr-9 focus:outline-none focus:border-brand-black cursor-pointer">
                <option value="">全部分店</option>
                <option v-for="b in branches" :key="b.id" :value="b.id">{{ b.name }}（{{ available.filter((c) => c.branchId === b.id).length }}）</option>
              </select>
              <ChevronDown class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none" />
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">品牌</p>
            <div class="space-y-2.5">
              <label v-for="b in brands" :key="b" class="flex items-center justify-between cursor-pointer group">
                <span class="flex items-center gap-2.5"><input type="checkbox" class="brand-checkbox w-4 h-4 rounded border-gray-300" /><span class="text-sm font-medium text-gray-700 group-hover:text-brand-black">{{ b }}</span></span>
                <span class="text-xs text-gray-400 bg-brand-gray px-2 py-0.5 rounded-full">{{ available.filter((c) => c.brand === b).length }}</span>
              </label>
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">價格區間</p>
            <div class="grid grid-cols-2 gap-2 mb-3">
              <button v-for="p in PRICE_PRESETS" :key="p.key" type="button" :class="chip(filtered && p.key === '50to100')" class="px-3 py-2 rounded-xl text-xs font-medium">{{ p.label }}</button>
            </div>
            <div class="flex items-center gap-2">
              <input type="number" min="0" step="10" placeholder="最低（萬）" class="w-full bg-brand-gray border border-gray-200 rounded-lg px-3 py-2 text-xs focus:bg-white focus:outline-none focus:border-brand-black" />
              <span class="text-gray-400 text-xs">—</span>
              <input type="number" min="0" step="10" placeholder="最高（萬）" class="w-full bg-brand-gray border border-gray-200 rounded-lg px-3 py-2 text-xs focus:bg-white focus:outline-none focus:border-brand-black" />
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">燃料</p>
            <div class="grid grid-cols-2 gap-2"><button v-for="(l, k) in FUEL_LABEL" :key="k" type="button" :class="chip(filtered && k === 'Hybrid')" class="px-3 py-2 rounded-xl text-xs font-medium">{{ l }}</button></div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">變速箱</p>
            <div class="grid grid-cols-2 gap-2"><button v-for="(l, k) in TRANSMISSION_LABEL" :key="k" type="button" :class="chip(false)" class="px-3 py-2 rounded-xl text-xs font-medium">{{ l }}</button></div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">座位數</p>
            <div class="grid grid-cols-4 gap-2"><button v-for="s in ['2', '4', '5', '7+']" :key="s" type="button" :class="chip(false)" class="px-3 py-2 rounded-xl text-xs font-medium">{{ s }}</button></div>
          </div>
        </div>
      </aside>
    </div>
  </main>
</template>

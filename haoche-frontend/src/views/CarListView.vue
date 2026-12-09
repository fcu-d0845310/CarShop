<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { ChevronRight, ChevronDown, Filter, SlidersHorizontal, X, Car as CarIcon, RotateCcw } from 'lucide-vue-next'
import CarCard from '@/components/car/CarCard.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import AppPagination from '@/components/common/AppPagination.vue'
import ChipGroup from '@/components/common/ChipGroup.vue'
import { getBranches, getCarBrands, getCars } from '@/api/cars'
import { getErrorMessage } from '@/api/errors'
import { CAR_SORTS, FUEL_LABEL, PRICE_PRESETS, SEAT_OPTIONS, TRANSMISSION_LABEL } from '@/constants'
import { useQueryFilters } from '@/composables/useQueryFilters'
import type { BranchItem, CarListItem, PageResult } from '@/types'

// 篩選條件（REQUIREMENTS 里程碑 1）：分店、品牌、價格區間、燃料、變速箱、座位數；後端只回傳上架中的車
const PAGE_SIZE = 12
const route = useRoute()
const { get, update, param, clear } = useQueryFilters()

const branchId = param('branchId')
const brand = param('brand')
const fuelType = param('fuelType')
const transmission = param('transmission')
const seats = param('seats')
const minWan = param('min')   // 價格下限（萬）
const maxWan = param('max')   // 價格上限（萬）
const sort = computed({
  get: () => get('sort') || 'newest',
  set: (value: string) => update({ sort: value === 'newest' ? undefined : value, page: undefined }),
})
const page = computed(() => Number(get('page')) || 1)

// 下拉選單、按鈕群組的選項
const branches = ref<BranchItem[]>([])
const brands = ref<string[]>([])
const fuelOptions = Object.entries(FUEL_LABEL).map(([value, label]) => ({ value, label }))
const transmissionOptions = Object.entries(TRANSMISSION_LABEL).map(([value, label]) => ({ value, label }))
const seatOptions = SEAT_OPTIONS.map((s) => ({ value: s, label: s }))

const result = ref<PageResult<CarListItem>>({ items: [], page: 1, pageSize: PAGE_SIZE, totalCount: 0 })
const loading = ref(false)
const error = ref('')
const totalPages = computed(() => Math.ceil(result.value.totalCount / PAGE_SIZE))

// 萬元轉成元；空白或不是數字時不帶條件
const wanToYuan = (wan: string) => (wan && !isNaN(Number(wan)) ? Math.round(Number(wan) * 10000) : undefined)

async function loadCars() {
  loading.value = true
  error.value = ''
  try {
    result.value = await getCars({
      branchId: Number(branchId.value) || undefined,
      brand: brand.value || undefined,
      fuelType: fuelType.value || undefined,
      transmission: transmission.value || undefined,
      seats: Number(seats.value) || undefined,
      minPrice: wanToYuan(minWan.value),
      maxPrice: wanToYuan(maxWan.value),
      sort: sort.value,
      page: page.value,
      pageSize: PAGE_SIZE,
    })
  } catch (e) {
    error.value = getErrorMessage(e)
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  try {
    ;[branches.value, brands.value] = await Promise.all([getBranches(), getCarBrands()])
  } catch {
    // 選項載入失敗不影響列表，篩選維持空白
  }
})
watch(() => route.query, loadCars, { immediate: true })

// 價格區間按鈕：一次設定上下限；再按一次取消
const isPreset = (p: (typeof PRICE_PRESETS)[number]) => minWan.value === p.min && maxWan.value === p.max
function pickPrice(p: (typeof PRICE_PRESETS)[number]) {
  if (isPreset(p)) update({ min: undefined, max: undefined, page: undefined })
  else update({ min: p.min, max: p.max, page: undefined })
}

// 已套用的篩選標籤，按 X 移除該條件
const tags = computed(() => {
  const list: { keys: string[]; label: string }[] = []
  const branch = branches.value.find((b) => String(b.id) === branchId.value)
  if (branchId.value) list.push({ keys: ['branchId'], label: `分店：${branch?.name ?? branchId.value}` })
  if (brand.value) list.push({ keys: ['brand'], label: `品牌：${brand.value}` })
  if (minWan.value || maxWan.value) list.push({ keys: ['min', 'max'], label: `價格：${minWan.value || 0}–${maxWan.value || '不限'} 萬` })
  if (fuelType.value) list.push({ keys: ['fuelType'], label: `燃料：${FUEL_LABEL[fuelType.value as keyof typeof FUEL_LABEL] ?? fuelType.value}` })
  if (transmission.value) list.push({ keys: ['transmission'], label: `變速箱：${TRANSMISSION_LABEL[transmission.value as keyof typeof TRANSMISSION_LABEL] ?? transmission.value}` })
  if (seats.value) list.push({ keys: ['seats'], label: `座位：${seats.value} 人座` })
  return list
})
function removeTag(keys: string[]) {
  update({ ...Object.fromEntries(keys.map((k) => [k, undefined])), page: undefined })
}

// 手機版：按「條件篩選」展開側欄
const showFilters = ref(false)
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
        <button type="button" @click="showFilters = !showFilters" class="lg:hidden inline-flex items-center justify-center gap-2 bg-white text-brand-black font-semibold text-sm px-5 py-3 rounded-xl shadow-sm">
          <SlidersHorizontal class="w-4 h-4 text-brand-accent" />條件篩選
          <span v-if="tags.length" class="px-2 py-0.5 text-xs rounded-full bg-brand-accent text-white">{{ tags.length }}</span>
        </button>
      </div>
    </div>

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-12 flex flex-col lg:flex-row items-start gap-8">
      <div class="w-full lg:w-3/4 order-2 lg:order-1">
        <div class="bg-white rounded-2xl p-4 sm:p-5 shadow-sm border border-gray-100 mb-6">
          <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
            <p class="flex items-center gap-2.5 text-sm sm:text-base text-gray-700"><span class="w-2.5 h-2.5 rounded-full bg-brand-accent"></span>共 <span class="text-xl font-bold text-brand-black mx-1">{{ result.totalCount }}</span> 輛車</p>
            <div class="flex items-center gap-2.5">
              <label for="sort" class="text-xs font-medium text-gray-500 whitespace-nowrap">排序：</label>
              <select id="sort" v-model="sort" class="bg-brand-gray border border-gray-200 text-sm font-medium rounded-xl px-3.5 py-2 focus:outline-none focus:border-brand-black cursor-pointer">
                <option v-for="s in CAR_SORTS" :key="s.key" :value="s.key">{{ s.label }}</option>
              </select>
            </div>
          </div>
          <div v-if="tags.length" class="flex flex-wrap items-center gap-2 mt-4 pt-3.5 border-t border-gray-100">
            <span class="text-xs text-gray-400 mr-1">已套用篩選：</span>
            <span v-for="t in tags" :key="t.label" class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-brand-gray text-xs font-medium border border-gray-200">
              {{ t.label }}<button type="button" @click="removeTag(t.keys)" aria-label="移除篩選" class="w-4 h-4 rounded-full hover:bg-gray-300 flex items-center justify-center text-gray-500"><X class="w-3 h-3" /></button>
            </span>
            <button type="button" @click="clear" class="text-xs text-brand-accent hover:underline font-medium ml-auto">重設全部</button>
          </div>
        </div>

        <AlertBox v-if="error" class="mb-6">{{ error }}</AlertBox>
        <div v-if="result.items.length" :class="{ 'opacity-60': loading }" class="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-6 transition-opacity">
          <CarCard v-for="car in result.items" :key="car.id" :car="car" />
        </div>
        <p v-else-if="loading" class="text-center py-20 text-sm text-gray-400">載入中…</p>
        <div v-else-if="!error" class="bg-white rounded-2xl border border-gray-100 shadow-sm">
          <EmptyState :icon="CarIcon" title="找不到符合條件的車輛" description="放寬價格或其他條件試試看，或重設篩選瀏覽全部車輛。">
            <button type="button" @click="clear" class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold"><RotateCcw class="w-4 h-4" />重設所有篩選</button>
          </EmptyState>
        </div>
        <AppPagination v-if="totalPages > 1" :page="page" :total-pages="totalPages" @change="(n) => update({ page: n })" />
      </div>

      <aside :class="showFilters ? 'block' : 'hidden'" class="lg:block w-full lg:w-1/4 order-1 lg:order-2 lg:sticky lg:top-24">
        <div class="bg-white rounded-2xl p-6 shadow-sm border border-gray-100 space-y-6">
          <div class="flex items-center justify-between pb-4 border-b border-gray-100">
            <h2 class="flex items-center gap-2 text-base font-bold"><Filter class="w-4 h-4 text-brand-accent" />條件篩選</h2>
            <button type="button" @click="clear" class="text-xs font-medium text-gray-500 hover:text-brand-accent underline underline-offset-2">清除全部</button>
          </div>
          <div>
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-2.5">分店</p>
            <div class="relative">
              <select v-model="branchId" class="w-full appearance-none bg-brand-gray border border-gray-200 text-sm font-medium rounded-xl px-3.5 py-2.5 pr-9 focus:outline-none focus:border-brand-black cursor-pointer">
                <option value="">全部分店</option>
                <option v-for="b in branches" :key="b.id" :value="String(b.id)">{{ b.name }}</option>
              </select>
              <ChevronDown class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none" />
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">品牌</p>
            <div class="space-y-2.5">
              <label class="flex items-center gap-2.5 cursor-pointer group">
                <input v-model="brand" type="radio" name="brand" value="" class="brand-checkbox w-4 h-4 border-gray-300" /><span class="text-sm font-medium text-gray-700 group-hover:text-brand-black">全部品牌</span>
              </label>
              <label v-for="b in brands" :key="b" class="flex items-center gap-2.5 cursor-pointer group">
                <input v-model="brand" type="radio" name="brand" :value="b" class="brand-checkbox w-4 h-4 border-gray-300" /><span class="text-sm font-medium text-gray-700 group-hover:text-brand-black">{{ b }}</span>
              </label>
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">價格區間</p>
            <div class="grid grid-cols-2 gap-2 mb-3">
              <button v-for="p in PRICE_PRESETS" :key="p.key" type="button" @click="pickPrice(p)" :class="isPreset(p) ? 'bg-brand-black text-white' : 'bg-brand-gray text-gray-700 hover:bg-gray-200'" class="px-3 py-2 rounded-xl text-xs font-medium">{{ p.label }}</button>
            </div>
            <div class="flex items-center gap-2">
              <input v-model.lazy="minWan" type="number" min="0" step="10" placeholder="最低（萬）" class="w-full bg-brand-gray border border-gray-200 rounded-lg px-3 py-2 text-xs focus:bg-white focus:outline-none focus:border-brand-black" />
              <span class="text-gray-400 text-xs">—</span>
              <input v-model.lazy="maxWan" type="number" min="0" step="10" placeholder="最高（萬）" class="w-full bg-brand-gray border border-gray-200 rounded-lg px-3 py-2 text-xs focus:bg-white focus:outline-none focus:border-brand-black" />
            </div>
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">燃料</p>
            <ChipGroup v-model="fuelType" :options="fuelOptions" />
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">變速箱</p>
            <ChipGroup v-model="transmission" :options="transmissionOptions" />
          </div>
          <div class="pt-4 border-t border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-700 mb-3">座位數</p>
            <ChipGroup v-model="seats" :options="seatOptions" cols="grid-cols-4" />
          </div>
        </div>
      </aside>
    </div>
  </main>
</template>

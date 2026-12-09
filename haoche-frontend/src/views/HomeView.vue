<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { ArrowRight, Award, CarFront, MessageSquare } from 'lucide-vue-next'
import CarCard from '@/components/car/CarCard.vue'
import { getCars } from '@/api/cars'
import { getPosts } from '@/api/posts'
import { CATEGORY_LABEL } from '@/constants'
import { formatDate } from '@/utils/format'
import { useModalStore } from '@/stores/modal'
import { useRequireLogin } from '@/composables/useRequireLogin'
import type { CarListItem, PostListItem } from '@/types'

// 主視覺與介紹區的裝飾照片
const HERO_IMAGE = 'https://images.unsplash.com/photo-1617788138017-80ad40651399?auto=format&fit=crop&w=2000&q=80'
const ABOUT_IMAGE = 'https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?auto=format&fit=crop&w=1200&q=80'

const modal = useModalStore()
const requireLogin = useRequireLogin()

// 最新上架：依燃料分頁，切換分頁時重新查詢
const fuelTabs = [['', '全部'], ['Gasoline', '汽油'], ['Hybrid', '油電'], ['Electric', '電動'], ['Diesel', '柴油']]
const fuel = ref('')
const latest = ref<CarListItem[]>([])
const totalAvailable = ref(0)
const latestPosts = ref<PostListItem[]>([])

async function loadLatest() {
  try {
    const result = await getCars({ fuelType: fuel.value || undefined, sort: 'newest', pageSize: 6 })
    latest.value = result.items
    if (!fuel.value) totalAvailable.value = result.totalCount
  } catch {
    latest.value = []
  }
}
watch(fuel, loadLatest, { immediate: true })

onMounted(async () => {
  try {
    latestPosts.value = (await getPosts({ pageSize: 3 })).items
  } catch {
    latestPosts.value = []
  }
})

const stats = [
  ['3', ' 家', '台北、台中、高雄分店', '預約時間到店賞車'],
  ['5', '%', '線上付訂訂金', '付款後車輛為你保留'],
  ['賣車', '', '線上估價申請', '上傳照片，分店幫你估價'],
]
</script>

<template>
  <main>
    <!-- 主視覺 -->
    <section class="relative w-full min-h-[88vh] lg:min-h-[92vh] flex items-center pt-20 overflow-hidden bg-brand-black">
      <img :src="HERO_IMAGE" alt="" class="absolute inset-0 w-full h-full object-cover" />
      <div class="absolute inset-0 bg-gradient-to-b md:bg-gradient-to-r from-brand-black/90 via-brand-black/60 to-brand-black/20"></div>
      <div class="relative z-10 max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 w-full py-16 md:py-24">
        <div class="max-w-2xl">
          <div class="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-white/10 backdrop-blur-md border border-white/15 text-xs font-medium tracking-widest text-gray-200 uppercase mb-6">
            <span class="w-2 h-2 rounded-full bg-brand-accent"></span>PRE-OWNED CARS · 3 BRANCHES
          </div>
          <h1 class="text-4xl sm:text-5xl lg:text-6xl font-bold text-white tracking-tight leading-[1.18] mb-6">
            駕馭非凡，<br /><span class="text-transparent bg-clip-text bg-gradient-to-r from-white via-gray-200 to-gray-400">嚴選每一哩信任</span>
          </h1>
          <p class="text-base sm:text-lg text-gray-300 font-light leading-relaxed mb-10 max-w-xl">台北、台中、高雄三家分店的二手車，線上看車況、預約賞車、議價，喜歡就直接付訂保留。</p>
          <div class="flex flex-col sm:flex-row items-stretch sm:items-center gap-4">
            <RouterLink to="/cars" class="inline-flex items-center justify-center gap-3 bg-white text-brand-black hover:bg-gray-100 font-semibold px-8 py-4 rounded-xl shadow-lg transition-all">看全部車輛<ArrowRight class="w-4 h-4" /></RouterLink>
            <button type="button" @click="requireLogin(() => modal.open('booking'))" class="inline-flex items-center justify-center gap-3 text-white border border-white/40 hover:border-white hover:bg-white/10 font-medium px-8 py-4 rounded-xl transition-all">預約賞車</button>
          </div>
        </div>
      </div>
    </section>

    <!-- 最新上架 -->
    <section id="featured" class="py-20 lg:py-28 bg-brand-gray scroll-mt-20">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex flex-col lg:flex-row lg:items-end justify-between gap-6 mb-12">
          <div>
            <p class="text-xs font-bold tracking-[0.25em] text-brand-accent uppercase mb-2">NEW ARRIVALS</p>
            <h2 class="text-3xl sm:text-4xl font-bold tracking-tight">最新上架車輛</h2>
            <p class="text-gray-600 mt-2 text-sm sm:text-base">點擊卡片查看車況說明、預約賞車或線上付訂。</p>
          </div>
          <div class="flex items-center gap-2 overflow-x-auto no-scrollbar pb-1" role="tablist">
            <button v-for="[key, label] in fuelTabs" :key="key" type="button" role="tab" :aria-selected="fuel === key" @click="fuel = key"
              :class="fuel === key ? 'bg-brand-black text-white shadow-sm' : 'bg-white text-gray-700 hover:bg-gray-200'"
              class="px-5 py-2.5 rounded-full text-sm font-medium whitespace-nowrap transition-all">{{ label }}</button>
          </div>
        </div>
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-8">
          <CarCard v-for="car in latest" :key="car.id" :car="car" />
        </div>
        <p v-if="!latest.length" class="text-center py-10 text-sm text-gray-400">目前沒有符合的車輛。</p>
        <div class="mt-12 text-center">
          <RouterLink to="/cars" class="inline-flex items-center gap-3 px-8 py-4 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold shadow-md transition-all">
            看全部車輛（共 {{ totalAvailable }} 輛上架中）<ArrowRight class="w-4 h-4" />
          </RouterLink>
        </div>
      </div>
    </section>

    <!-- 關於 -->
    <section id="about" class="py-20 lg:py-28 bg-white scroll-mt-20">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 grid grid-cols-1 lg:grid-cols-12 gap-12 lg:gap-16 items-center">
        <div class="lg:col-span-6 relative">
          <div class="relative rounded-2xl overflow-hidden shadow-2xl aspect-[4/3] bg-gray-100">
            <img :src="ABOUT_IMAGE" alt="" class="w-full h-full object-cover" />
            <div class="absolute inset-0 bg-gradient-to-t from-black/50 via-transparent to-transparent"></div>
            <div class="absolute bottom-6 left-6 right-6 flex items-center justify-between text-white">
              <div><p class="text-xs tracking-widest uppercase text-gray-300">OUR BRANCHES</p><p class="text-lg font-semibold">台北、台中、高雄三家分店</p></div>
              <span class="px-3 py-1 rounded-full bg-white/20 backdrop-blur-md text-xs font-medium">預約賞車</span>
            </div>
          </div>
          <div class="hidden sm:flex items-center gap-4 bg-brand-black text-white p-5 rounded-2xl shadow-xl absolute -bottom-6 -right-6 max-w-xs border border-white/10">
            <div class="w-12 h-12 rounded-xl bg-brand-accent/20 text-brand-accent flex items-center justify-center shrink-0"><Award class="w-7 h-7" /></div>
            <div><p class="text-sm font-bold">線上付訂，車輛為你保留</p><p class="text-xs text-gray-400 mt-0.5">訂金為售價 5%，由綠界安全付款</p></div>
          </div>
        </div>
        <div class="lg:col-span-6">
          <p class="text-xs font-bold tracking-[0.25em] text-brand-accent uppercase mb-3">ABOUT HAOCHE</p>
          <h2 class="text-3xl sm:text-4xl font-bold tracking-tight leading-tight mb-6">買二手車，<br />從看得清楚開始。</h2>
          <p class="text-gray-600 leading-relaxed mb-6">每台車都標出年份、里程、排氣量、燃料與所在分店，價格公開透明。想看車就線上預約，覺得價格可以談就送出議價。</p>
          <p class="text-gray-600 leading-relaxed mb-10">看中了就線上付訂，付款完成後車輛會為你保留；也可以到車主論壇看看其他車主的心得與保養紀錄。</p>
          <div class="grid grid-cols-1 sm:grid-cols-3 gap-6 pt-8 border-t border-gray-200">
            <div v-for="[n, unit, title, desc] in stats" :key="title" class="p-4 rounded-xl bg-brand-gray/70">
              <div class="text-2xl sm:text-3xl font-bold mb-1">{{ n }}<span class="text-brand-accent">{{ unit }}</span></div>
              <div class="text-sm font-semibold text-gray-900">{{ title }}</div>
              <p class="text-xs text-gray-500 mt-1">{{ desc }}</p>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- 車主論壇最新討論 -->
    <section id="social" class="py-20 lg:py-28 bg-brand-black text-white scroll-mt-20">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div class="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-12">
          <div>
            <p class="text-xs font-bold tracking-[0.25em] text-brand-accent uppercase mb-2">OWNERS COMMUNITY</p>
            <h2 class="text-3xl sm:text-4xl font-bold tracking-tight">車主論壇最新討論</h2>
            <p class="text-gray-400 mt-2 text-sm sm:text-base">買車前的疑問、開過的心得與保養紀錄，看看其他車主怎麼說。</p>
          </div>
          <RouterLink to="/forum" class="inline-flex items-center gap-2 px-5 py-2.5 rounded-full bg-white/10 hover:bg-white hover:text-brand-black text-sm font-semibold transition-colors self-start sm:self-auto">前往車主論壇<ArrowRight class="w-4 h-4" /></RouterLink>
        </div>
        <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <RouterLink v-for="p in latestPosts" :key="p.id" :to="`/forum/${p.id}`" class="bg-brand-dark border border-white/10 rounded-2xl p-6 flex flex-col hover:border-white/30 transition-all">
            <div class="flex items-center justify-between gap-2 mb-4">
              <span class="px-2.5 py-0.5 rounded-full bg-white/10 text-xs font-semibold">{{ CATEGORY_LABEL[p.category] }}</span>
              <span class="text-xs text-gray-500">{{ formatDate(p.createdAt) }}</span>
            </div>
            <h3 class="text-lg font-bold leading-snug">{{ p.title }}</h3>
            <p v-if="p.carName" class="text-xs text-gray-400 mt-2 flex items-center gap-1.5"><CarFront class="w-3.5 h-3.5" />{{ p.carName }}</p>
            <div class="mt-auto pt-6 flex items-center justify-between text-sm text-gray-400">
              <span>{{ p.authorName }}</span>
              <span class="inline-flex items-center gap-1.5"><MessageSquare class="w-4 h-4" />{{ p.commentCount }}</span>
            </div>
          </RouterLink>
        </div>
      </div>
    </section>
  </main>
</template>

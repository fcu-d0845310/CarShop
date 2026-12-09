<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import axios from 'axios'
import { Maximize2, ChevronLeft, ChevronRight, Clock, Calendar, Gauge, Zap, MapPin, CalendarCheck, CalendarClock, CreditCard, HandCoins, Heart, Info, Building2, Phone, PhoneCall, Navigation, PenSquare, MessageSquare, ArrowRight } from 'lucide-vue-next'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import CategoryPill from '@/components/forum/CategoryPill.vue'
import { getCar } from '@/api/cars'
import { getPosts } from '@/api/posts'
import { getMyOffers, getMyReservations } from '@/api/member'
import { getErrorMessage } from '@/api/errors'
import { CAR_STATUS, DEPOSIT_RATE, FUEL_LABEL, TRANSMISSION_LABEL } from '@/constants'
import { carNo, formatDate, formatDateTime, formatDisplacement, formatPhone, formatPrice, formatPriceWan } from '@/utils/format'
import { briefOfDetail, carName, imageOrDefault } from '@/utils/car'
import { useAuthStore } from '@/stores/auth'
import { useFavoriteStore } from '@/stores/favorites'
import { useModalStore } from '@/stores/modal'
import { useToastStore } from '@/stores/toast'
import { useRequireLogin } from '@/composables/useRequireLogin'
import type { CarDetail, OfferItem, PostListItem, ReservationItem } from '@/types'

const props = defineProps<{ id: string }>()
const auth = useAuthStore()
const favorites = useFavoriteStore()
const modal = useModalStore()
const toast = useToastStore()
const requireLogin = useRequireLogin()

const car = ref<CarDetail | null>(null)
const notFound = ref(false)
const imageIndex = ref(0)   // 目前顯示第幾張照片

async function loadCar() {
  notFound.value = false
  imageIndex.value = 0
  try {
    car.value = await getCar(Number(props.id))
  } catch (e) {
    car.value = null
    // 已售出的車後端也回 404
    if (axios.isAxiosError(e) && e.response?.status === 404) notFound.value = true
  }
}
watch(() => props.id, loadCar, { immediate: true })

// 這台車的論壇討論（最多 5 篇）
const related = ref<PostListItem[]>([])
const relatedCount = ref(0)
watch(() => props.id, async () => {
  try {
    const result = await getPosts({ carId: Number(props.id), pageSize: 5 })
    related.value = result.items
    relatedCount.value = result.totalCount
  } catch {
    related.value = []
    relatedCount.value = 0
  }
}, { immediate: true })

// 我對這台車審核中的預約、議價；登入狀態改變或彈窗關閉（可能剛送出）時重新查詢
const myReservation = ref<ReservationItem>()
const myOffer = ref<OfferItem>()
async function loadMine() {
  if (!auth.isLoggedIn) {
    myReservation.value = undefined
    myOffer.value = undefined
    return
  }
  try {
    const [reservations, offers] = await Promise.all([getMyReservations(), getMyOffers()])
    const id = Number(props.id)
    myReservation.value = reservations.find((r) => r.carId === id && r.status === 'Pending')
    myOffer.value = offers.find((o) => o.carId === id && o.status === 'Pending')
  } catch {
    // 查不到時當作沒有紀錄，按鈕照常顯示
  }
}
watch([() => props.id, () => auth.isLoggedIn], loadMine, { immediate: true })
watch(() => modal.current, (name) => { if (name === null) loadMine() })

const sellable = computed(() => car.value?.status === 'Available')
const favorited = computed(() => !!car.value && favorites.has(car.value.id))
const images = computed(() => car.value?.images ?? [])
const currentImage = computed(() => imageOrDefault(images.value[imageIndex.value]?.url))

// 上一張、下一張：到底時繞回另一端
function moveImage(step: number) {
  const n = images.value.length
  if (n) imageIndex.value = (imageIndex.value + step + n) % n
}

// 預約、議價、付訂都要先登入；彈窗需要的車輛摘要放進 modal store
function openModal(name: 'booking' | 'offer' | 'deposit') {
  requireLogin(() => {
    if (car.value) modal.open(name, briefOfDetail(car.value))
  })
}
function toggleFavorite() {
  requireLogin(async () => {
    if (!car.value) return
    try {
      await favorites.toggle(car.value.id)
    } catch (e) {
      toast.show(getErrorMessage(e))
    }
  })
}

const quick = computed(() => car.value ? [
  { icon: Calendar, label: '出廠年份', value: `${car.value.productionYear} 年式` },
  { icon: Gauge, label: '行駛里程', value: `${car.value.mileage.toLocaleString('zh-TW')} km` },
  { icon: Zap, label: '排氣量', value: formatDisplacement(car.value.displacement) },
  { icon: MapPin, label: '所在分店', value: car.value.branchName },
] : [])
const specs = computed(() => car.value ? [
  ['車輛編號', carNo(car.value.id)], ['銷售狀態', CAR_STATUS[car.value.status].label],
  ['品牌', car.value.brand], ['型號', car.value.model],
  ['出廠年份', `${car.value.productionYear} 年式`], ['行駛里程', `${car.value.mileage.toLocaleString('zh-TW')} 公里`],
  ['排氣量', formatDisplacement(car.value.displacement)], ['燃料', FUEL_LABEL[car.value.fuelType]],
  ['變速箱', TRANSMISSION_LABEL[car.value.transmission]], ['座位數', `${car.value.seats} 人座`],
  ['車色', car.value.color], ['所在分店', car.value.branchName],
] : [])
</script>

<template>
  <main class="pt-20 min-h-screen">
    <template v-if="notFound">
      <PageBreadcrumb :items="[{ label: '首頁', to: '/' }, { label: '車輛列表', to: '/cars' }, { label: '找不到車輛' }]" :back="{ label: '返回車輛列表', to: '/cars' }" />
      <div class="max-w-xl mx-auto px-4 py-24 text-center">
        <p class="text-7xl font-bold text-gray-200 tracking-tight">404</p>
        <h1 class="text-2xl font-bold mt-4">找不到這台車</h1>
        <p class="text-gray-500 mt-2">車輛可能已經售出或下架，看看其他上架中的車吧。</p>
        <RouterLink to="/cars" class="inline-block mt-8 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold">回到車輛列表</RouterLink>
      </div>
    </template>
    <template v-else-if="car">
    <PageBreadcrumb :items="[{ label: '首頁', to: '/' }, { label: '車輛列表', to: '/cars' }, { label: carName(car) }]" :back="{ label: '返回車輛列表', to: '/cars' }" />

    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10 space-y-8">
      <section class="bg-white rounded-2xl p-5 sm:p-8 shadow-sm border border-gray-100 grid grid-cols-1 lg:grid-cols-12 gap-8 lg:gap-10">
        <!-- 照片：CarImages，主圖優先 -->
        <div class="lg:col-span-7 space-y-4">
          <div class="relative aspect-[16/10] rounded-2xl overflow-hidden bg-gray-100 border border-gray-200">
            <img :src="currentImage" :alt="carName(car)" class="w-full h-full object-cover" />
            <StatusBadge :status="car.status" class="absolute top-4 left-4 shadow-md" />
            <a :href="currentImage" target="_blank" rel="noopener" aria-label="放大檢視" class="absolute top-4 right-4 w-9 h-9 rounded-full bg-black/60 hover:bg-black text-white flex items-center justify-center"><Maximize2 class="w-4 h-4" /></a>
            <template v-if="car.images.length > 1">
              <button type="button" @click="moveImage(-1)" aria-label="上一張" class="absolute left-3 top-1/2 -translate-y-1/2 w-10 h-10 rounded-full bg-black/55 hover:bg-black text-white flex items-center justify-center"><ChevronLeft class="w-5 h-5" /></button>
              <button type="button" @click="moveImage(1)" aria-label="下一張" class="absolute right-3 top-1/2 -translate-y-1/2 w-10 h-10 rounded-full bg-black/55 hover:bg-black text-white flex items-center justify-center"><ChevronRight class="w-5 h-5" /></button>
            </template>
            <span class="absolute bottom-3 right-4 text-xs font-mono font-semibold text-white bg-black/60 px-3 py-1.5 rounded-lg">{{ images.length ? imageIndex + 1 : 0 }} / {{ images.length }}</span>
          </div>
          <div class="grid grid-cols-5 gap-2.5 sm:gap-3">
            <button v-for="(img, i) in images" :key="img.url" type="button" @click="imageIndex = i" :class="i === imageIndex ? 'border-brand-accent ring-2 ring-brand-accent/25' : 'border-transparent opacity-65 hover:opacity-100'" class="relative aspect-[16/10] rounded-xl overflow-hidden border-2 transition-all">
              <img :src="img.url" alt="" class="w-full h-full object-cover" />
              <span v-if="img.isPrimary" class="absolute bottom-1 left-1 bg-black/75 text-white text-[9px] px-1.5 py-0.5 rounded">主圖</span>
            </button>
          </div>
        </div>

        <div class="lg:col-span-5 flex flex-col justify-between">
          <div>
            <div class="flex items-center justify-between gap-2 text-xs text-gray-500 pb-3 mb-4 border-b border-gray-100">
              <span class="font-mono font-semibold bg-brand-gray text-brand-black px-2.5 py-1 rounded-md">車輛編號 {{ carNo(car.id) }}</span>
              <span class="flex items-center gap-1"><Clock class="w-3.5 h-3.5 text-gray-400" />{{ car.branchName }}</span>
            </div>
            <div class="flex items-center gap-2 mb-1.5">
              <span class="text-xs font-bold tracking-[0.2em] text-brand-accent uppercase">{{ car.brand }}</span>
              <span class="text-xs text-gray-300">|</span>
              <span class="text-xs font-medium text-gray-500">{{ FUEL_LABEL[car.fuelType] }} · {{ TRANSMISSION_LABEL[car.transmission] }}</span>
            </div>
            <h1 class="text-2xl sm:text-3xl font-bold leading-snug mb-5">{{ car.model }}</h1>
            <div class="bg-brand-gray/80 rounded-2xl p-5 border border-gray-200/70 mb-6">
              <div class="flex items-center justify-between mb-1"><span class="text-xs font-semibold text-gray-500">售價</span><StatusBadge :status="car.status" /></div>
              <div class="flex items-baseline gap-3 mt-1">
                <span :class="sellable ? 'text-brand-accent' : 'text-gray-400'" class="text-3xl sm:text-4xl font-bold tracking-tight">{{ formatPrice(car.sellingPrice) }}</span>
                <span class="text-sm font-semibold text-gray-500">（約 {{ formatPriceWan(car.sellingPrice) }}）</span>
              </div>
              <p class="text-xs text-gray-500 mt-2">線上付訂訂金 {{ DEPOSIT_RATE * 100 }}%：<b class="text-brand-black">{{ formatPrice(Math.round(car.sellingPrice * DEPOSIT_RATE)) }}</b></p>
            </div>
            <div class="grid grid-cols-2 gap-3 mb-6">
              <div v-for="q in quick" :key="q.label" class="p-3.5 rounded-xl bg-white border border-gray-200/80">
                <div class="flex items-center gap-1.5 text-xs text-gray-400 mb-1"><component :is="q.icon" class="w-3.5 h-3.5 text-brand-accent" />{{ q.label }}</div>
                <p class="text-base font-bold truncate">{{ q.value }}</p>
              </div>
            </div>
          </div>

          <div class="space-y-3 pt-2">
            <template v-if="sellable">
              <div v-if="myReservation" class="flex items-center justify-between gap-3 p-3.5 rounded-xl bg-amber-50 border border-amber-100 text-sm">
                <span class="flex items-center gap-2 text-amber-800"><CalendarClock class="w-4 h-4" />已預約 {{ formatDateTime(myReservation.reservationDate) }}（審核中）</span>
                <RouterLink to="/member/reservations" class="text-xs font-semibold text-amber-900 underline underline-offset-2 shrink-0">查看</RouterLink>
              </div>
              <button v-else type="button" @click="openModal('booking')" class="w-full py-4 px-6 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-base shadow-lg flex items-center justify-center gap-2.5 transition-all"><CalendarCheck class="w-5 h-5" />預約賞車</button>
              <div class="grid grid-cols-2 gap-3">
                <button type="button" @click="openModal('deposit')" class="py-3 px-4 rounded-xl bg-brand-black hover:bg-gray-800 text-white font-semibold text-sm flex items-center justify-center gap-2"><CreditCard class="w-4 h-4" />線上付訂</button>
                <RouterLink v-if="myOffer" to="/member/offers" class="py-3 px-4 rounded-xl bg-amber-50 text-amber-800 border border-amber-200 font-semibold text-sm flex items-center justify-center gap-2"><HandCoins class="w-4 h-4" />議價審核中</RouterLink>
                <button v-else type="button" @click="openModal('offer')" class="py-3 px-4 rounded-xl bg-white hover:bg-brand-gray border border-gray-300 font-semibold text-sm flex items-center justify-center gap-2"><HandCoins class="w-4 h-4 text-brand-accent" />我要議價</button>
              </div>
            </template>
            <div v-else class="p-4 rounded-xl bg-brand-gray border border-gray-200 text-sm text-gray-600 flex items-start gap-2.5">
              <Info class="w-4 h-4 text-gray-400 shrink-0 mt-0.5" />
              <span>這台車目前{{ CAR_STATUS[car.status].label }}，暫時無法預約、議價或付訂。可以先收藏，在會員中心查看最新狀態。</span>
            </div>
            <button type="button" @click="toggleFavorite" :class="favorited ? 'bg-red-50 border-red-200 text-brand-accent' : 'bg-white hover:bg-brand-gray border-gray-300'" class="w-full py-3 px-4 rounded-xl border font-semibold text-sm flex items-center justify-center gap-2 transition-colors">
              <Heart :class="favorited ? 'fill-current' : 'text-brand-accent'" class="w-4 h-4" />{{ favorited ? '已收藏' : '收藏這台車' }}
            </button>
          </div>
        </div>
      </section>

      <SectionCard title="車輛規格">
        <div class="grid grid-cols-1 md:grid-cols-2 border border-gray-200 rounded-xl overflow-hidden text-sm">
          <div v-for="([label, value], i) in specs" :key="label" :class="[i % 2 ? 'md:border-l' : '', i < specs.length - 2 ? 'border-b' : i < specs.length - 1 ? 'border-b md:border-b-0' : '']" class="grid grid-cols-3 border-gray-200">
            <div class="bg-brand-gray px-4 py-3.5 font-semibold text-gray-600">{{ label }}</div>
            <div class="col-span-2 px-4 py-3.5 font-medium">{{ value }}</div>
          </div>
        </div>
      </SectionCard>

      <SectionCard title="車況說明">
        <p class="text-gray-700 text-sm sm:text-base leading-relaxed whitespace-pre-wrap">{{ car.description }}</p>
      </SectionCard>

      <section class="bg-brand-black text-white rounded-2xl p-6 sm:p-8 shadow-lg border border-white/10 flex flex-col lg:flex-row lg:items-center justify-between gap-6">
        <div class="space-y-3">
          <div class="inline-flex items-center gap-2 px-3 py-1 rounded-full bg-white/10 text-xs font-semibold text-brand-gold"><Building2 class="w-3.5 h-3.5" />這台車所在的分店</div>
          <h2 class="text-2xl font-bold">{{ car.branchName }}</h2>
          <div class="space-y-2 text-sm text-gray-300">
            <p class="flex items-center gap-2.5"><MapPin class="w-4 h-4 text-brand-accent shrink-0" />{{ car.branchAddress }}</p>
            <p class="flex items-center gap-2.5"><Phone class="w-4 h-4 text-brand-accent shrink-0" /><a :href="`tel:${car.branchPhone}`" class="text-white font-semibold hover:underline">{{ formatPhone(car.branchPhone) }}</a></p>
          </div>
        </div>
        <div class="grid grid-cols-2 lg:grid-cols-1 gap-3 shrink-0 lg:w-56">
          <a :href="`https://www.google.com/maps/dir/?api=1&destination=${encodeURIComponent(car.branchAddress)}`" target="_blank" rel="noopener" class="px-6 py-3.5 rounded-xl bg-white text-brand-black hover:bg-gray-200 font-semibold text-sm flex items-center justify-center gap-2"><Navigation class="w-4 h-4" />導航</a>
          <a :href="`tel:${car.branchPhone}`" class="px-6 py-3.5 rounded-xl bg-white/10 hover:bg-white/20 font-semibold text-sm flex items-center justify-center gap-2"><PhoneCall class="w-4 h-4" />撥打電話</a>
        </div>
      </section>

      <SectionCard title="車主論壇討論">
        <template #badge><span class="px-2.5 py-0.5 rounded-full bg-brand-gray text-xs font-bold">{{ relatedCount }}</span></template>
        <template #action>
          <RouterLink :to="`/forum/new?carId=${car.id}`" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold self-start sm:self-auto"><PenSquare class="w-4 h-4" />發表這台車的討論</RouterLink>
        </template>
        <div v-if="related.length" class="divide-y divide-gray-100 -my-2">
          <RouterLink v-for="p in related" :key="p.id" :to="`/forum/${p.id}`" class="py-4 flex items-center gap-4 group">
            <div class="flex-1 min-w-0">
              <div class="flex items-center gap-2 mb-1"><CategoryPill :category="p.category" /><span class="text-[11px] text-gray-400">{{ p.authorName }} · {{ formatDate(p.createdAt) }}</span></div>
              <p class="text-sm sm:text-base font-bold group-hover:text-brand-accent truncate">{{ p.title }}</p>
            </div>
            <span class="text-xs text-gray-500 inline-flex items-center gap-1 shrink-0"><MessageSquare class="w-3.5 h-3.5" />{{ p.commentCount }}</span>
            <ChevronRight class="w-4 h-4 text-gray-300 group-hover:text-brand-black shrink-0" />
          </RouterLink>
        </div>
        <p v-else class="text-center py-8 text-gray-400 text-sm">目前還沒有這台車的討論，按右上角搶先分享！</p>
        <div v-if="related.length" class="pt-5 mt-4 border-t border-gray-100 text-center">
          <RouterLink to="/forum" class="text-sm font-semibold hover:text-brand-accent inline-flex items-center gap-1">前往車主論壇<ArrowRight class="w-4 h-4" /></RouterLink>
        </div>
      </SectionCard>
    </div>
    </template>
  </main>
</template>

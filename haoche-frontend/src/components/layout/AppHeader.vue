<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useRoute } from 'vue-router'
import { CalendarCheck, ChevronDown, Heart, HandCoins, Car, Receipt, NotebookPen, UserRound, LogIn, LogOut, Menu } from 'lucide-vue-next'
import BrandLogo from '@/components/common/BrandLogo.vue'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'
import { useRequireLogin } from '@/composables/useRequireLogin'
const route = useRoute()
const auth = useAuthStore()
const modal = useModalStore()
const requireLogin = useRequireLogin()
// 導覽列的預約賞車：在彈窗裡選車
const openBooking = () => {
  showMobileMenu.value = false
  requireLogin(() => modal.open('booking'))
}
const showUserMenu = ref(false)
const showMobileMenu = ref(false)

const isHome = computed(() => route.name === 'home')
const activeTab = computed(() => {
  const p = route.path
  if (p === '/') return 'home'
  if (p.startsWith('/cars')) return 'cars'
  if (p.startsWith('/forum')) return 'forum'
  return null
})

// 換頁或登入狀態改變（含 token 失效自動登出）時關閉選單
watch([() => route.fullPath, () => auth.isLoggedIn], () => {
  showUserMenu.value = false
  showMobileMenu.value = false
})
const tabs = [
  { key: 'home', label: '首頁', to: '/' },
  { key: 'cars', label: '車輛列表', to: '/cars' },
  { key: 'forum', label: '車主論壇', to: '/forum' },
]
// 只在首頁出現的錨點
const homeAnchors = [
  { label: '精選車庫', to: '/#featured' },
  { label: '關於好車行', to: '/#about' },
  { label: '社群動態', to: '/#social' },
]
const memberLinks = [
  { label: '個人資料', to: '/member/profile', icon: UserRound },
  { label: '我的收藏', to: '/member/favorites', icon: Heart },
  { label: '預約賞車', to: '/member/reservations', icon: CalendarCheck },
  { label: '議價紀錄', to: '/member/offers', icon: HandCoins },
  { label: '賣車申請', to: '/member/trade-ins', icon: Car },
  { label: '我的訂單', to: '/member/orders', icon: Receipt },
  { label: '我的文章', to: '/member/posts', icon: NotebookPen },
]
</script>

<template>
  <header class="fixed top-0 left-0 right-0 z-50 bg-brand-black/95 backdrop-blur-md border-b border-white/10">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
      <div class="flex items-center justify-between h-20">
        <RouterLink to="/" class="group" aria-label="好車行首頁">
          <BrandLogo dark subtitle />
        </RouterLink>

        <!-- 主選單：膠囊外框包住所有選項；首頁才多出錨點 -->
        <nav class="hidden lg:flex items-center" aria-label="主要選單">
          <div class="flex items-center bg-white/10 p-1 rounded-full border border-white/10">
            <RouterLink
              v-for="tab in tabs"
              :key="tab.key"
              :to="tab.to"
              :class="activeTab === tab.key ? 'bg-white text-brand-black shadow-sm' : 'text-gray-300 hover:text-white'"
              class="px-4 py-1.5 rounded-full text-sm font-medium transition-all duration-200"
            >
              {{ tab.label }}
            </RouterLink>
            <template v-if="isHome">
              <span class="w-px h-4 bg-white/20 mx-2" aria-hidden="true"></span>
              <RouterLink
                v-for="a in homeAnchors"
                :key="a.label"
                :to="a.to"
                class="px-3.5 py-1.5 rounded-full text-sm text-gray-400 hover:text-white hover:bg-white/10 transition-colors"
              >
                {{ a.label }}
              </RouterLink>
            </template>
          </div>
        </nav>

        <div class="flex items-center gap-2 sm:gap-3">
          <button type="button" @click="openBooking" class="hidden sm:inline-flex items-center gap-2 border border-white/30 hover:border-white hover:bg-white/10 text-white text-sm font-medium px-4 py-2 rounded-full transition-all">
            <CalendarCheck class="w-4 h-4" />
            <span>預約賞車</span>
          </button>

          <button v-if="!auth.isLoggedIn" @click="modal.open('login')" type="button" class="hidden sm:inline-flex items-center gap-2 bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold px-5 py-2 rounded-full transition-all shadow-sm">
            <LogIn class="w-4 h-4" />
            <span>立即登入</span>
          </button>

          <div v-else class="hidden sm:block relative">
            <button type="button" :aria-expanded="showUserMenu" @click="showUserMenu = !showUserMenu" class="flex items-center gap-2 pl-1 pr-3 py-1 rounded-full bg-white/10 hover:bg-white/15 border border-white/15 text-white text-sm font-medium transition-colors">
              <span class="w-7 h-7 rounded-full bg-brand-accent flex items-center justify-center text-xs font-bold">{{ auth.user?.name.slice(0, 1) }}</span>
              <span>{{ auth.user?.name }}</span>
              <ChevronDown class="w-4 h-4 text-gray-400" />
            </button>
            <div v-if="showUserMenu" class="absolute right-0 top-full mt-3 w-64 bg-white rounded-2xl shadow-2xl border border-gray-100 py-2 text-sm text-brand-black" role="menu">
              <div class="px-4 pt-2 pb-3 mb-1 border-b border-gray-100">
                <p class="font-bold">{{ auth.user?.name }}</p>
                <p class="text-xs text-gray-400">{{ auth.user?.email }}</p>
              </div>
              <RouterLink v-for="link in memberLinks" :key="link.to" :to="link.to" role="menuitem" class="flex items-center gap-3 px-4 py-2.5 hover:bg-brand-gray">
                <component :is="link.icon" class="w-4 h-4 text-gray-400" />{{ link.label }}
              </RouterLink>
              <div class="border-t border-gray-100 mt-1 pt-1">
                <button type="button" @click="auth.logout" role="menuitem" class="w-full flex items-center gap-3 px-4 py-2.5 hover:bg-brand-gray text-gray-600">
                  <LogOut class="w-4 h-4 text-gray-400" />登出
                </button>
              </div>
            </div>
          </div>

          <button type="button" aria-label="開啟選單" @click="showMobileMenu = !showMobileMenu" class="lg:hidden text-white p-2.5 rounded-lg hover:bg-white/10 transition-colors">
            <Menu class="w-6 h-6" />
          </button>
        </div>
      </div>
    </div>

    <!-- 手機選單 -->
    <div v-if="showMobileMenu" class="lg:hidden bg-brand-dark border-t border-white/10 px-4 pt-3 pb-6 space-y-3">
      <div class="grid grid-cols-3 gap-1 p-1 rounded-2xl bg-white/10 border border-white/10">
        <RouterLink
          v-for="tab in tabs"
          :key="tab.key"
          :to="tab.to"
          :class="activeTab === tab.key ? 'bg-white text-brand-black' : 'text-gray-300 bg-white/5'"
          class="px-2 py-2.5 rounded-xl text-sm font-semibold text-center"
        >
          {{ tab.label }}
        </RouterLink>
      </div>
      <div v-if="isHome" class="flex flex-col">
        <RouterLink v-for="a in homeAnchors" :key="a.label" :to="a.to" class="px-4 py-3 rounded-xl text-base font-medium text-gray-300 hover:bg-white/10 hover:text-white">
          {{ a.label }}
        </RouterLink>
      </div>
      <div v-if="!auth.isLoggedIn" class="grid grid-cols-2 gap-2 pt-1">
        <button type="button" @click="openBooking" class="flex items-center justify-center gap-2 border border-white/30 text-white font-semibold py-3.5 rounded-xl"><CalendarCheck class="w-4 h-4" />預約賞車</button>
        <button type="button" @click="modal.open('login')" class="flex items-center justify-center gap-2 bg-brand-accent text-white font-semibold py-3.5 rounded-xl"><LogIn class="w-4 h-4" />立即登入</button>
      </div>
      <div v-else class="pt-1">
        <p class="px-4 pb-2 text-xs tracking-widest text-gray-500">會員　{{ auth.user?.name }}</p>
        <div class="grid grid-cols-2 gap-2">
          <RouterLink v-for="link in memberLinks" :key="link.to" :to="link.to" class="px-4 py-3 rounded-xl bg-white/5 text-sm text-gray-200">{{ link.label }}</RouterLink>
        </div>
        <div class="grid grid-cols-2 gap-2 mt-2">
          <button type="button" @click="openBooking" class="flex items-center justify-center gap-2 bg-brand-accent text-white font-semibold py-3.5 rounded-xl"><CalendarCheck class="w-4 h-4" />預約賞車</button>
          <button type="button" @click="auth.logout" class="py-3.5 rounded-xl border border-white/20 text-gray-300 font-semibold">登出</button>
        </div>
      </div>
    </div>
  </header>
</template>

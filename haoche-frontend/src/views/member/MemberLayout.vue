<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { UserRound, Heart, CalendarCheck, HandCoins, Car, Receipt, NotebookPen, LogOut } from 'lucide-vue-next'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import { useAuthStore } from '@/stores/auth'
import { useFavoriteStore } from '@/stores/favorites'

const route = useRoute()
const auth = useAuthStore()
const favorites = useFavoriteStore()
const title = computed(() => (route.meta.title as string) ?? '會員中心')
const tabs = [
  { to: '/member/profile', label: '個人資料', icon: UserRound },
  { to: '/member/favorites', label: '我的收藏', icon: Heart },
  { to: '/member/reservations', label: '預約賞車', icon: CalendarCheck },
  { to: '/member/offers', label: '議價紀錄', icon: HandCoins },
  { to: '/member/trade-ins', label: '賣車申請', icon: Car },
  { to: '/member/orders', label: '我的訂單', icon: Receipt },
  { to: '/member/posts', label: '我的文章', icon: NotebookPen },
]
// 收藏數量已經在 store 裡，直接顯示；其他清單各頁自己載入，不在選單顯示數量
const countOf = (to: string) => (to === '/member/favorites' ? favorites.items.length : undefined)
const isActive = (to: string) => route.path.startsWith(to)
</script>

<template>
  <main class="pt-20 min-h-screen">
    <PageBreadcrumb :items="[{ label: '首頁', to: '/' }, { label: '會員中心', to: '/member/profile' }, { label: title }]" />
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10 grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
      <aside class="lg:col-span-3 lg:sticky lg:top-24 space-y-4">
        <div class="bg-brand-black text-white rounded-2xl p-6 shadow-lg">
          <div class="flex items-center gap-3">
            <span class="w-12 h-12 rounded-full bg-brand-accent flex items-center justify-center text-lg font-bold">{{ auth.user?.name.slice(0, 1) }}</span>
            <div class="min-w-0"><p class="font-bold text-lg truncate">{{ auth.user?.name }}</p><p class="text-xs text-gray-400 truncate">{{ auth.user?.email }}</p></div>
          </div>
        </div>
        <nav class="bg-white rounded-2xl p-2 shadow-sm border border-gray-100 flex lg:flex-col gap-1 overflow-x-auto no-scrollbar" aria-label="會員中心">
          <RouterLink v-for="t in tabs" :key="t.to" :to="t.to"
            :class="isActive(t.to) ? 'bg-brand-black text-white' : 'text-gray-600 hover:bg-brand-gray hover:text-brand-black'"
            class="flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold whitespace-nowrap transition-colors">
            <component :is="t.icon" class="w-4 h-4" /><span class="flex-1">{{ t.label }}</span>
            <span v-if="countOf(t.to) !== undefined" :class="isActive(t.to) ? 'text-gray-300' : 'text-gray-400'" class="text-xs">{{ countOf(t.to) }}</span>
          </RouterLink>
          <button type="button" @click="auth.logout()" class="hidden lg:flex items-center gap-3 px-4 py-3 rounded-xl text-sm font-semibold text-gray-400 hover:bg-brand-gray hover:text-brand-black border-t border-gray-100 mt-1"><LogOut class="w-4 h-4" />登出</button>
        </nav>
      </aside>
      <div class="lg:col-span-9 min-w-0"><RouterView /></div>
    </div>
  </main>
</template>

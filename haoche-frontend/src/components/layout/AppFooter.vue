<script setup lang="ts">
import { MapPin, Phone, PhoneCall, Navigation } from 'lucide-vue-next'
import BrandLogo from '@/components/common/BrandLogo.vue'
import MapPlaceholder from '@/components/common/MapPlaceholder.vue'
import { onMounted, ref } from 'vue'
import { getBranches } from '@/api/cars'
import { formatPhone } from '@/utils/format'
import { useModalStore } from '@/stores/modal'
import { useRequireLogin } from '@/composables/useRequireLogin'
import type { BranchItem } from '@/types'

const modal = useModalStore()
const requireLogin = useRequireLogin()
const branches = ref<BranchItem[]>([])

onMounted(async () => {
  try {
    branches.value = await getBranches()
  } catch {
    branches.value = []
  }
})
</script>

<template>
  <footer id="branches" class="bg-brand-dark text-gray-400 border-t border-white/10">
    <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16">
      <div class="grid grid-cols-1 lg:grid-cols-12 gap-10 lg:gap-12">
        <div class="lg:col-span-3">
          <BrandLogo dark small class="mb-4" />
          <p class="text-sm leading-relaxed mb-8">嚴選二手車買賣平台。線上看車、預約賞車、議價與付訂，還有車主論壇分享用車經驗。</p>
          <h3 class="text-white font-semibold text-sm tracking-wider mb-4">快速導覽</h3>
          <ul class="space-y-2.5 text-sm">
            <li><RouterLink to="/" class="hover:text-white transition-colors">首頁</RouterLink></li>
            <li><RouterLink to="/cars" class="hover:text-white transition-colors">車輛列表</RouterLink></li>
            <li><RouterLink to="/forum" class="hover:text-white transition-colors">車主論壇</RouterLink></li>
            <li><button type="button" @click="requireLogin(() => modal.open('booking'))" class="hover:text-white transition-colors">預約賞車</button></li>
          </ul>
        </div>
        <div class="lg:col-span-9">
          <h3 class="text-white font-semibold text-lg">分店據點</h3>
          <p class="text-sm text-gray-500 mt-1 mb-5">歡迎預約到店賞車，現場也能協助估價與試乘。</p>
          <div class="grid grid-cols-1 md:grid-cols-3 gap-5">
            <article v-for="(b, i) in branches" :key="b.id" class="rounded-2xl bg-white/[0.04] border border-white/10 overflow-hidden flex flex-col">
              <MapPlaceholder class="h-36" :seed="11 + i * 5" />
              <div class="p-5 flex-1 flex flex-col">
                <h4 class="text-white font-semibold">{{ b.name }}</h4>
                <p class="text-sm mt-2 flex items-start gap-2"><MapPin class="w-4 h-4 text-brand-accent shrink-0 mt-0.5" />{{ b.address }}</p>
                <p class="text-sm mt-1.5 flex items-center gap-2"><Phone class="w-4 h-4 text-brand-accent shrink-0" /><a :href="`tel:${b.phone}`" class="text-white hover:underline font-medium">{{ formatPhone(b.phone) }}</a></p>
                <div class="grid grid-cols-2 gap-2 mt-auto pt-5">
                  <a :href="`https://www.google.com/maps/dir/?api=1&destination=${encodeURIComponent(b.address)}`" target="_blank" rel="noopener" class="inline-flex items-center justify-center gap-1.5 py-2.5 rounded-xl bg-white text-brand-black hover:bg-gray-200 text-xs font-semibold transition-colors"><Navigation class="w-3.5 h-3.5" />導航</a>
                  <a :href="`tel:${b.phone}`" class="inline-flex items-center justify-center gap-1.5 py-2.5 rounded-xl bg-white/10 hover:bg-white/20 text-white text-xs font-semibold transition-colors"><PhoneCall class="w-3.5 h-3.5" />撥打電話</a>
                </div>
              </div>
            </article>
          </div>
        </div>
      </div>
      <div class="mt-12 pt-8 border-t border-white/10 flex flex-col sm:flex-row items-center justify-between gap-4 text-xs text-gray-500">
        <p>© 2026 好車行　僅為作品集展示用途</p>
        <div class="flex items-center gap-6">
          <a href="#" class="hover:text-gray-300 transition-colors">隱私權政策</a>
          <a href="#" class="hover:text-gray-300 transition-colors">服務條款</a>
        </div>
      </div>
    </div>
  </footer>
</template>

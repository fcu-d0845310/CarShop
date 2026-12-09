<script setup lang="ts">
import { onMounted } from 'vue'
import { Plus, Car } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { getMyTradeIns } from '@/api/member'
import { useLoader } from '@/composables/useLoader'
import { formatDateTime, formatMileageWan, formatPriceWan } from '@/utils/format'

const { data: list, loading, error, load } = useLoader(getMyTradeIns, [])
onMounted(load)
</script>

<template>
  <SectionCard title="賣車申請" description="填寫你的車輛資料並上傳照片，分店估價後會與你聯繫。">
    <template #action>
      <RouterLink to="/member/trade-ins/new" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold self-start"><Plus class="w-4 h-4" />新增賣車申請</RouterLink>
    </template>
    <AlertBox v-if="error">{{ error }}</AlertBox>
    <div v-else-if="list.length" class="divide-y divide-gray-100">
      <div v-for="t in list" :key="t.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div class="md:col-span-5 flex items-center gap-4">
          <div class="grid grid-cols-2 gap-1 w-28 shrink-0"><img v-for="u in t.images.slice(0, 4)" :key="u" :src="u" alt="" class="w-full h-9 object-cover rounded-md bg-gray-100" /></div>
          <div class="min-w-0">
            <p class="text-[11px] font-bold tracking-[0.16em] text-gray-400 uppercase">{{ t.brand }}</p>
            <p class="font-bold truncate">{{ t.model }}</p>
            <p class="text-xs text-gray-500 mt-0.5">{{ t.images.length }} 張照片</p>
          </div>
        </div>
        <div class="md:col-span-5 grid grid-cols-3 gap-3 text-sm">
          <div><p class="text-xs text-gray-400">年份</p><p class="font-semibold">{{ t.productionYear }}</p></div>
          <div><p class="text-xs text-gray-400">里程</p><p class="font-semibold">{{ formatMileageWan(t.mileage) }}</p></div>
          <div><p class="text-xs text-gray-400">期望價格</p><p class="font-bold">{{ formatPriceWan(t.expectedPrice) }}</p></div>
          <p class="col-span-3 text-xs text-gray-400">送出於 {{ formatDateTime(t.createdAt) }}</p>
        </div>
        <div class="md:col-span-2 md:text-right"><StatusBadge /></div>
      </div>
    </div>
    <p v-else-if="loading" class="text-center py-10 text-sm text-gray-400">載入中…</p>
    <EmptyState v-else :icon="Car" title="還沒有賣車申請" description="上傳車輛照片和資料，分店會幫你估價。" />
  </SectionCard>
</template>

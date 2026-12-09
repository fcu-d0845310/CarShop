<script setup lang="ts">
import { onMounted } from 'vue'
import { HandCoins } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import CarCell from '@/components/car/CarCell.vue'
import { getMyOffers } from '@/api/member'
import { useLoader } from '@/composables/useLoader'
import { formatDateTime, formatPriceWan } from '@/utils/format'
import { briefOf } from '@/utils/car'

const { data: list, loading, error, load } = useLoader(getMyOffers, [])
onMounted(load)
</script>

<template>
  <SectionCard title="議價紀錄" description="出價必須低於售價；每台車同時只能有一筆審核中的議價。">
    <AlertBox v-if="error">{{ error }}</AlertBox>
    <div v-else-if="list.length" class="divide-y divide-gray-100">
      <div v-for="o in list" :key="o.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div class="md:col-span-5"><CarCell :car="briefOf(o, o.carId)" /></div>
        <div class="md:col-span-5 grid grid-cols-3 gap-3 text-sm">
          <div><p class="text-xs text-gray-400">售價</p><p class="font-semibold text-gray-500 line-through decoration-gray-300">{{ formatPriceWan(o.sellingPrice) }}</p></div>
          <div><p class="text-xs text-gray-400">我的出價</p><p class="font-bold">{{ formatPriceWan(o.offerPrice) }}</p></div>
          <div><p class="text-xs text-gray-400">差額</p><p class="font-semibold text-brand-accent">-{{ formatPriceWan(o.sellingPrice - o.offerPrice) }}</p></div>
          <p class="col-span-3 text-xs text-gray-400">送出於 {{ formatDateTime(o.createdAt) }}</p>
        </div>
        <div class="md:col-span-2 md:text-right"><StatusBadge /></div>
      </div>
    </div>
    <p v-else-if="loading" class="text-center py-10 text-sm text-gray-400">載入中…</p>
    <EmptyState v-else :icon="HandCoins" title="還沒有議價紀錄" description="在車輛頁按「我要議價」，提出你的期望價格。" />
  </SectionCard>
</template>

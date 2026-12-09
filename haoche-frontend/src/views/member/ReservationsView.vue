<script setup lang="ts">
import { onMounted, watch } from 'vue'
import { Plus, CalendarCheck } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import CarCell from '@/components/car/CarCell.vue'
import { getMyReservations } from '@/api/member'
import { useLoader } from '@/composables/useLoader'
import { useModalStore } from '@/stores/modal'
import { formatDateTime } from '@/utils/format'
import { briefOf } from '@/utils/car'

const modal = useModalStore()
const { data: list, loading, error, load } = useLoader(getMyReservations, [])

onMounted(load)
// 預約彈窗關閉後（可能剛新增）重新載入
watch(() => modal.current, (name) => { if (name === null) load() })
</script>

<template>
  <SectionCard title="預約賞車" description="每台車同時只能有一筆審核中的預約；送出後會寄確認信到你的 Email。">
    <template #action>
      <button type="button" @click="modal.open('booking')" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold self-start"><Plus class="w-4 h-4" />新增預約</button>
    </template>
    <AlertBox v-if="error">{{ error }}</AlertBox>
    <div v-else-if="list.length" class="divide-y divide-gray-100">
      <div v-for="r in list" :key="r.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div class="md:col-span-6"><CarCell :car="briefOf(r, r.carId)" :sub="`${r.branchName} · ${r.branchAddress}`" /></div>
        <div class="md:col-span-4 text-sm">
          <p class="text-xs text-gray-400">預約時間</p>
          <p class="font-bold">{{ formatDateTime(r.reservationDate) }}</p>
          <p class="text-xs text-gray-400 mt-1">送出於 {{ formatDateTime(r.createdAt) }}</p>
        </div>
        <div class="md:col-span-2 md:text-right"><StatusBadge /></div>
      </div>
    </div>
    <p v-else-if="loading" class="text-center py-10 text-sm text-gray-400">載入中…</p>
    <EmptyState v-else :icon="CalendarCheck" title="還沒有預約紀錄" description="在車輛頁按「預約賞車」，選一個方便的時間到店看車。" />
  </SectionCard>
</template>

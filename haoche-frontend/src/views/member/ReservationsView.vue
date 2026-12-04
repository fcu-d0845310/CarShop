<script setup lang="ts">
import { Plus } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import CarCell from '@/components/car/CarCell.vue'
import { carById, reservations } from '@/mock'
import { formatDateTime } from '@/utils/format'
// 之後：GET /api/me/reservations
</script>

<template>
  <SectionCard title="預約賞車" description="每台車同時只能有一筆審核中的預約；送出後會寄確認信到你的 Email。">
    <template #action>
      <RouterLink to="/member/reservations?modal=booking-pick" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold self-start"><Plus class="w-4 h-4" />新增預約</RouterLink>
    </template>
    <div class="divide-y divide-gray-100">
      <div v-for="r in reservations" :key="r.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div class="md:col-span-6"><CarCell :car="carById(r.carId)" /></div>
        <div class="md:col-span-4 text-sm">
          <p class="text-xs text-gray-400">預約時間</p>
          <p class="font-bold">{{ formatDateTime(r.reservationDate) }}</p>
          <p class="text-xs text-gray-400 mt-1">送出於 {{ formatDateTime(r.createdAt) }}</p>
        </div>
        <div class="md:col-span-2 md:text-right"><StatusBadge /></div>
      </div>
    </div>
  </SectionCard>
</template>

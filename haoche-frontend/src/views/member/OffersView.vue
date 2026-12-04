<script setup lang="ts">
import SectionCard from '@/components/common/SectionCard.vue'
import StatusBadge from '@/components/common/StatusBadge.vue'
import CarCell from '@/components/car/CarCell.vue'
import { carById, offers } from '@/mock'
import { formatDateTime, formatPriceWan } from '@/utils/format'
// 之後：GET /api/me/offers
const list = offers.map((o) => ({ ...o, car: carById(o.carId) }))
</script>

<template>
  <SectionCard title="議價紀錄" description="出價必須低於售價；每台車同時只能有一筆審核中的議價。">
    <div class="divide-y divide-gray-100">
      <div v-for="o in list" :key="o.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
        <div class="md:col-span-5"><CarCell :car="o.car" /></div>
        <div class="md:col-span-5 grid grid-cols-3 gap-3 text-sm">
          <div><p class="text-xs text-gray-400">售價</p><p class="font-semibold text-gray-500 line-through decoration-gray-300">{{ formatPriceWan(o.car.sellingPrice) }}</p></div>
          <div><p class="text-xs text-gray-400">我的出價</p><p class="font-bold">{{ formatPriceWan(o.offerPrice) }}</p></div>
          <div><p class="text-xs text-gray-400">差額</p><p class="font-semibold text-brand-accent">-{{ formatPriceWan(o.car.sellingPrice - o.offerPrice) }}</p></div>
          <p class="col-span-3 text-xs text-gray-400">送出於 {{ formatDateTime(o.createdAt) }}</p>
        </div>
        <div class="md:col-span-2 md:text-right"><StatusBadge /></div>
      </div>
    </div>
  </SectionCard>
</template>

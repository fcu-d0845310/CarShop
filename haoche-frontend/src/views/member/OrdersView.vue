<script setup lang="ts">
import SectionCard from '@/components/common/SectionCard.vue'
import CarCell from '@/components/car/CarCell.vue'
import { briefById, orders } from '@/mock'
import { DEPOSIT_RATE, PAYMENT_STATUS } from '@/constants'
import { formatDateTime, formatPrice } from '@/utils/format'
// 後端（綠界）尚未完成，暫時使用假資料。之後：GET /api/me/orders。待付款的剩餘時間由 ExpiresAt 計算（之後用計時器更新）
</script>

<template>
  <SectionCard title="我的訂單" :description="`線上付訂的訂單與付款狀態。訂金為售價的 ${DEPOSIT_RATE * 100}%。`">
    <div class="space-y-4">
      <div v-for="o in orders" :key="o.orderNo" :class="o.paymentStatus === 'Pending' ? 'border-amber-200' : 'border-gray-200'" class="rounded-2xl border overflow-hidden">
        <div class="flex flex-wrap items-center justify-between gap-3 px-5 py-3 bg-brand-gray/70 border-b border-gray-100 text-xs">
          <span class="text-gray-500">訂單編號 <b class="font-mono text-brand-black">{{ o.orderNo }}</b></span>
          <span class="text-gray-400">建立於 {{ formatDateTime(o.createdAt) }}</span>
        </div>
        <div class="p-5 grid grid-cols-1 md:grid-cols-12 gap-4 items-center">
          <div class="md:col-span-5"><CarCell :car="briefById(o.carId)" /></div>
          <div class="md:col-span-4 grid grid-cols-2 gap-3 text-sm">
            <div><p class="text-xs text-gray-400">訂金</p><p class="font-bold">{{ formatPrice(o.depositAmount) }}</p></div>
            <div><p class="text-xs text-gray-400">{{ o.paymentStatus === 'Paid' ? '付款時間' : '付款方式' }}</p><p class="font-semibold">{{ o.paymentStatus === 'Paid' ? formatDateTime(o.paidAt) : (o.paymentMethod ?? '—') }}</p></div>
          </div>
          <div class="md:col-span-3 flex flex-wrap md:flex-col md:items-end items-center gap-2">
            <span :class="PAYMENT_STATUS[o.paymentStatus].cls" class="inline-flex items-center px-2.5 py-0.5 rounded-full border text-[11px] font-semibold whitespace-nowrap">{{ PAYMENT_STATUS[o.paymentStatus].label }}</span>
            <template v-if="o.paymentStatus === 'Pending'">
              <button type="button" class="px-4 py-2 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-xs font-semibold whitespace-nowrap">繼續付款</button>
              <span class="text-[11px] text-amber-700">剩 11 分鐘，逾時自動取消</span>
            </template>
            <RouterLink v-if="o.paymentStatus === 'Paid'" to="/payment/result" class="text-xs font-semibold text-gray-600 hover:text-brand-black underline underline-offset-2">付款明細</RouterLink>
          </div>
        </div>
      </div>
    </div>
  </SectionCard>
</template>

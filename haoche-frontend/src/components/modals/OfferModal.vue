<script setup lang="ts">
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
import CarSummary from '@/components/car/CarSummary.vue'
import type { Car } from '@/types'
import { formatPrice } from '@/utils/format'
// 線上議價：Offers（OfferPrice 必須大於 0 且低於售價；同一台車只能有一筆審核中）
defineProps<{ open: boolean; car: Car; showErrors?: boolean }>()
</script>

<template>
  <BaseModal :open="open">
    <ModalHeader kicker="線上議價" title="提出你的期望價格" description="送出後狀態為「審核中」，分店會在確認後與你聯繫。" />
    <form class="space-y-5" novalidate @submit.prevent>
      <CarSummary :car="car" />
      <div>
        <label for="of-price" class="form-label">我的出價（元） <span class="text-brand-accent">*</span></label>
        <div class="relative">
          <span class="absolute left-4 top-1/2 -translate-y-1/2 text-sm font-semibold text-gray-400">NT$</span>
          <input id="of-price" type="number" min="1" step="1000" :placeholder="String(car.sellingPrice - 30000)" :class="{ 'is-invalid': showErrors }" class="form-input pl-14 text-lg font-bold" />
        </div>
        <p v-if="showErrors" class="form-error">出價必須低於售價</p>
        <p v-else class="form-hint">必須低於售價 {{ formatPrice(car.sellingPrice) }}</p>
      </div>
      <button type="submit" class="w-full py-4 rounded-xl bg-brand-black hover:bg-gray-800 text-white font-bold text-sm transition-colors shadow-lg">送出議價</button>
    </form>
  </BaseModal>
</template>

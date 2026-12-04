<script setup lang="ts">
import { ChevronDown } from 'lucide-vue-next'
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
import CarSummary from '@/components/car/CarSummary.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import type { Car } from '@/types'
import { cars, branchById, me } from '@/mock'
import { carTitle, formatPhone } from '@/utils/format'

// 預約賞車：Reservations（CarId、ReservationDate）。從車輛頁開啟會帶入 car；從導覽列開啟則先選車
defineProps<{ open: boolean; car: Car | null; showErrors?: boolean }>()
const availableCars = cars.filter((c) => c.status === 'Available')
</script>

<template>
  <BaseModal :open="open">
    <ModalHeader kicker="預約賞車" title="選擇想看的時間" description="送出後會寄確認信到你的 Email，狀態為「審核中」。" />
    <form class="space-y-5" novalidate @submit.prevent>
      <CarSummary v-if="car" :car="car" />
      <div v-else>
        <label for="bk-car" class="form-label">想看的車 <span class="text-brand-accent">*</span></label>
        <div class="relative">
          <select id="bk-car" class="form-input appearance-none pr-10 cursor-pointer">
            <option value="">請選擇車輛</option>
            <option v-for="c in availableCars" :key="c.id" :value="c.id">{{ carTitle(c) }}（{{ branchById(c.branchId).name }}）</option>
          </select>
          <ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" />
        </div>
        <p class="form-hint">只會列出目前上架中的車輛</p>
      </div>
      <div>
        <label for="bk-date" class="form-label">希望的日期與時間 <span class="text-brand-accent">*</span></label>
        <input id="bk-date" type="datetime-local" :class="{ 'is-invalid': showErrors }" class="form-input" />
        <p v-if="showErrors" class="form-error">請選擇未來的時間</p>
        <p v-else class="form-hint">可選擇任何未來的時間</p>
      </div>
      <div class="p-4 rounded-xl bg-brand-gray/70 text-sm text-gray-600">
        <p class="font-semibold text-brand-black mb-1">聯絡資料</p>
        <p>{{ me.name }} · {{ formatPhone(me.phone) }} · {{ me.email }}</p>
        <p class="text-xs text-gray-400 mt-1">使用會員資料，要修改請到會員中心的「個人資料」。</p>
      </div>
      <AlertBox v-if="showErrors">你已經有這台車審核中的預約，請到會員中心查看。</AlertBox>
      <button type="submit" class="w-full py-4 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-lg">送出預約</button>
    </form>
  </BaseModal>
</template>

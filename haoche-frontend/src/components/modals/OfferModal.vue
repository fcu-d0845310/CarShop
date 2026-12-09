<script setup lang="ts">
import { ref, watch } from 'vue'
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
import CarSummary from '@/components/car/CarSummary.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { createOffer } from '@/api/member'
import { getErrorMessage } from '@/api/errors'
import { useModalStore } from '@/stores/modal'
import { useToastStore } from '@/stores/toast'
import { formatPrice } from '@/utils/format'
import type { CarBrief } from '@/types'

// 線上議價：出價必須大於 0 且低於售價；同一台車只能有一筆審核中
const props = defineProps<{ open: boolean; car: CarBrief }>()
const modal = useModalStore()
const toast = useToastStore()

const price = ref<number | ''>('')   // input type=number 清空時是空字串
const priceError = ref('')
const error = ref('')
const submitting = ref(false)

watch(() => props.open, (open) => {
  if (!open) return
  price.value = ''
  priceError.value = error.value = ''
})

async function submit() {
  priceError.value = error.value = ''
  const sellingPrice = props.car.sellingPrice ?? 0
  if (price.value === '' || price.value <= 0) priceError.value = '請輸入出價'
  else if (price.value >= sellingPrice) priceError.value = '出價必須低於售價'
  if (priceError.value) return

  submitting.value = true
  try {
    await createOffer(props.car.id, Number(price.value))
    toast.show('已送出議價，狀態為審核中')
    modal.close()
  } catch (e) {
    error.value = getErrorMessage(e)
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <BaseModal :open="open" @close="modal.close()">
    <ModalHeader kicker="線上議價" title="提出你的期望價格" description="送出後狀態為「審核中」，分店會在確認後與你聯繫。" />
    <form class="space-y-5" novalidate @submit.prevent="submit">
      <CarSummary :car="car" />
      <div>
        <label for="of-price" class="form-label">我的出價（元） <span class="text-brand-accent">*</span></label>
        <div class="relative">
          <span class="absolute left-4 top-1/2 -translate-y-1/2 text-sm font-semibold text-gray-400">NT$</span>
          <input id="of-price" v-model="price" type="number" min="1" step="1000" :placeholder="car.sellingPrice ? String(car.sellingPrice - 30000) : ''" :class="{ 'is-invalid': priceError }" class="form-input pl-14 text-lg font-bold" />
        </div>
        <p v-if="priceError" class="form-error">{{ priceError }}</p>
        <p v-else-if="car.sellingPrice" class="form-hint">必須低於售價 {{ formatPrice(car.sellingPrice) }}</p>
      </div>
      <AlertBox v-if="error">{{ error }}</AlertBox>
      <button type="submit" :disabled="submitting" class="w-full py-4 rounded-xl bg-brand-black hover:bg-gray-800 disabled:opacity-60 text-white font-bold text-sm transition-colors shadow-lg">{{ submitting ? '送出中…' : '送出議價' }}</button>
    </form>
  </BaseModal>
</template>

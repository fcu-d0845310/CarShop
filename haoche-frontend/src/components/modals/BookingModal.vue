<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { ChevronDown } from 'lucide-vue-next'
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
import CarSummary from '@/components/car/CarSummary.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { getCars } from '@/api/cars'
import { createReservation } from '@/api/member'
import { getErrorMessage } from '@/api/errors'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'
import { useToastStore } from '@/stores/toast'
import { carName } from '@/utils/car'
import { formatPhone } from '@/utils/format'
import type { CarListItem } from '@/types'

// 預約賞車：從車輛頁開啟會帶入車輛（modal.car）；從導覽列開啟則在這裡選車
defineProps<{ open: boolean }>()
const auth = useAuthStore()
const modal = useModalStore()
const toast = useToastStore()

const carOptions = ref<CarListItem[]>([])
const carId = ref('')
const date = ref('')        // datetime-local 的值，例如 2026-12-20T14:00（本地時間）
const dateError = ref('')
const carError = ref('')
const error = ref('')
const submitting = ref(false)

// 後端規定：1 小時後到 60 天內
const minDate = computed(() => toLocalInput(new Date(Date.now() + 60 * 60 * 1000)))
const maxDate = computed(() => toLocalInput(new Date(Date.now() + 60 * 24 * 60 * 60 * 1000)))

// Date 轉成 datetime-local 需要的格式（本地時間，到分鐘）
function toLocalInput(d: Date) {
  const pad = (n: number) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`
}

// 每次打開彈窗：清空表單；沒有帶車輛時載入可預約的車（上架中，最多 50 台）
watch(() => modal.current, async (name) => {
  if (name !== 'booking') return
  carId.value = ''
  date.value = ''
  dateError.value = carError.value = error.value = ''
  if (!modal.car) {
    try {
      carOptions.value = (await getCars({ pageSize: 50 })).items
    } catch (e) {
      error.value = getErrorMessage(e)
    }
  }
})

async function submit() {
  dateError.value = carError.value = error.value = ''
  const id = modal.car?.id ?? Number(carId.value)
  if (!id) carError.value = '請選擇車輛'
  if (!date.value) dateError.value = '請選擇日期與時間'
  else if (new Date(date.value).getTime() < Date.now() + 60 * 60 * 1000) dateError.value = '請選擇 1 小時後的時間'
  if (carError.value || dateError.value) return

  submitting.value = true
  try {
    // 本地時間轉成帶時區的 ISO 字串（UTC），後端以 DateTimeOffset 接收
    await createReservation(id, new Date(date.value).toISOString())
    toast.show('已送出預約，狀態為審核中')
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
    <ModalHeader kicker="預約賞車" title="選擇想看的時間" description="送出後會寄確認信到你的 Email，狀態為「審核中」。" />
    <form class="space-y-5" novalidate @submit.prevent="submit">
      <CarSummary v-if="modal.car" :car="modal.car" />
      <div v-else>
        <label for="bk-car" class="form-label">想看的車 <span class="text-brand-accent">*</span></label>
        <div class="relative">
          <select id="bk-car" v-model="carId" :class="{ 'is-invalid': carError }" class="form-input appearance-none pr-10 cursor-pointer">
            <option value="">請選擇車輛</option>
            <option v-for="c in carOptions" :key="c.id" :value="String(c.id)">{{ carName(c) }}（{{ c.branchName }}）</option>
          </select>
          <ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" />
        </div>
        <p v-if="carError" class="form-error">{{ carError }}</p>
        <p v-else class="form-hint">只會列出目前上架中的車輛</p>
      </div>
      <div>
        <label for="bk-date" class="form-label">希望的日期與時間 <span class="text-brand-accent">*</span></label>
        <input id="bk-date" v-model="date" type="datetime-local" :min="minDate" :max="maxDate" :class="{ 'is-invalid': dateError }" class="form-input" />
        <p v-if="dateError" class="form-error">{{ dateError }}</p>
        <p v-else class="form-hint">可選擇 1 小時後到 60 天內的時間</p>
      </div>
      <div v-if="auth.user" class="p-4 rounded-xl bg-brand-gray/70 text-sm text-gray-600">
        <p class="font-semibold text-brand-black mb-1">聯絡資料</p>
        <p>{{ auth.user.name }} · {{ auth.user.phone ? formatPhone(auth.user.phone) : '未填手機' }} · {{ auth.user.email }}</p>
        <p class="text-xs text-gray-400 mt-1">使用會員資料，要修改請到會員中心的「個人資料」。</p>
      </div>
      <AlertBox v-if="error">{{ error }}</AlertBox>
      <button type="submit" :disabled="submitting" class="w-full py-4 rounded-xl bg-brand-accent hover:bg-red-700 disabled:opacity-60 text-white font-bold text-sm transition-colors shadow-lg">{{ submitting ? '送出中…' : '送出預約' }}</button>
    </form>
  </BaseModal>
</template>

<script setup lang="ts">
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { reactive, ref, watch } from 'vue'
import { getErrorMessage, getFieldErrors } from '@/api/errors'
import type { CompleteProfileRequest } from '@/types'
// Google 第一次登入：IsProfileCompleted = false，補填後才能使用會員功能
const props = defineProps<{ open: boolean }>()
const auth = useAuthStore()
const toast = useToastStore()

function emptyForm(): CompleteProfileRequest {
  return { name: "", phone: "", identityNumber: "", address: "", agreePrivacy: false }
}
const form = reactive(emptyForm())
const fieldErrors = ref<Record<string, string>>({})
const errorMessage = ref("")
const submitting = ref(false)

// 規則與後端 CompleteProfileRequest 一致
function validate(): Record<string, string> {
  const errors: Record<string, string> = {}
  if (!form.name.trim()) errors.name = "請輸入姓名"
  if (!/^09\d{8}$/.test(form.phone.trim())) errors.phone = "手機需為 09 開頭的 10 碼數字"
  if (!/^[A-Z][12]\d{8}$/.test(form.identityNumber.trim().toUpperCase())) errors.identityNumber = "身分證格式錯誤"
  if (!form.address.trim()) errors.address = "請輸入地址"
  if (!form.agreePrivacy) errors.agreePrivacy = "您必須同意服務條款才能繼續"
  return errors
}

async function submit() {
  errorMessage.value = ""
  fieldErrors.value = validate()
  if (Object.keys(fieldErrors.value).length) return
  submitting.value = true
  try {
    await auth.completeProfile({
      name: form.name.trim(),
      phone: form.phone.trim(),
      identityNumber: form.identityNumber.trim().toUpperCase(),
      address: form.address.trim(),
      agreePrivacy: form.agreePrivacy,
    })
    toast.show("資料補填完成，歡迎使用好車")
  } catch (e) {
    // 400 的欄位錯誤顯示在欄位下方；其他錯誤（409 身分證重複等）顯示在表單上方
    fieldErrors.value = getFieldErrors(e)
    if (!Object.keys(fieldErrors.value).some((key) => key in form)) {
      errorMessage.value = getErrorMessage(e)
    }
  } finally {
    submitting.value = false
  }
}

// 未補填不能使用會員功能，關閉視窗等同登出
function close() {
  auth.logout()
}

// 打開時帶入 Google 的名字
watch(() => props.open, (open) => {
  if (!open) return
  Object.assign(form, emptyForm(), { name: auth.user?.name ?? "" })
  fieldErrors.value = {}
  errorMessage.value = ""
}, { immediate: true })
</script>

<template>
  <BaseModal :open="open" @close="close" width="max-w-lg">
    <ModalHeader kicker="GOOGLE 會員" title="補填會員資料" description="第一次使用 Google 登入，請補上以下資料才能使用會員功能。" />
    <div class="flex items-center gap-3 p-3 rounded-xl bg-brand-gray/80 border border-gray-200/70 mb-6">
      <span class="w-10 h-10 rounded-full bg-sky-700 text-white flex items-center justify-center font-bold">{{ auth.user?.name.slice(0, 1) }}</span>
      <div class="min-w-0">
        <p class="text-sm font-bold">{{ auth.user?.name }}</p>
        <p class="text-xs text-gray-500 truncate">{{ auth.user?.email }} · 已透過 Google 驗證</p>
      </div>
    </div>
    <form class="space-y-4" novalidate @submit.prevent="submit">
      <AlertBox v-if="errorMessage">{{ errorMessage }}</AlertBox>
      <div>
        <label for="cp-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label>
        <input id="cp-name" v-model="form.name" type="text" maxlength="50" :class="{ 'is-invalid': fieldErrors.name }" class="form-input" />
        <p v-if="fieldErrors.name" class="form-error">{{ fieldErrors.name }}</p>
      </div>
      <div>
        <label for="cp-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label>
        <input id="cp-phone" v-model="form.phone" type="tel" inputmode="numeric" maxlength="10" placeholder="0912345678" :class="{ 'is-invalid': fieldErrors.phone }" class="form-input" />
        <p v-if="fieldErrors.phone" class="form-error">{{ fieldErrors.phone }}</p>
        <p v-else class="form-hint">09 開頭的 10 碼數字</p>
      </div>
      <div>
        <label for="cp-id" class="form-label">身分證字號 <span class="text-brand-accent">*</span></label>
        <input id="cp-id" v-model="form.identityNumber" type="text" maxlength="10" placeholder="A123456789" :class="{ 'is-invalid': fieldErrors.identityNumber }" class="form-input uppercase" />
        <p v-if="fieldErrors.identityNumber" class="form-error">{{ fieldErrors.identityNumber }}</p>
        <p v-else class="form-hint">加密儲存，會員資料只會顯示部分號碼</p>
      </div>
      <div>
        <label for="cp-address" class="form-label">地址 <span class="text-brand-accent">*</span></label>
        <input id="cp-address" v-model="form.address" type="text" maxlength="100" placeholder="台北市內湖區瑞光路 100 號" :class="{ 'is-invalid': fieldErrors.address }" class="form-input" />
        <p v-if="fieldErrors.address" class="form-error">{{ fieldErrors.address }}</p>
      </div>
      <div>
        <label class="flex items-start gap-3 text-sm text-gray-600">
          <input v-model="form.agreePrivacy" type="checkbox" class="brand-checkbox w-5 h-5 rounded mt-0.5" />
          <span>我已閱讀並同意 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">服務條款</a> 與 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">個人資料蒐集聲明</a></span>
        </label>
        <p v-if="fieldErrors.agreePrivacy" class="form-error">{{ fieldErrors.agreePrivacy }}</p>
      </div>
      <button type="submit" :disabled="submitting" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 disabled:opacity-60 text-white font-bold text-sm transition-colors shadow-sm">{{ submitting ? '送出中…' : '完成，開始使用' }}</button>
      <p class="text-[11px] text-gray-400 text-center">關閉視窗會登出，下次用 Google 登入時再補填。</p>
    </form>
  </BaseModal>
</template>

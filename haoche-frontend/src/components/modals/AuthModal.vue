<script setup lang="ts">
import BaseModal from '@/components/common/BaseModal.vue'
import BrandLogo from '@/components/common/BrandLogo.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import GoogleIcon from './GoogleIcon.vue'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'
import { reactive, ref, watch } from 'vue'
import { getErrorMessage, getFieldErrors } from '@/api/errors'
import { getGoogleAuthorizeUrl } from '@/api/auth'
import { useRoute } from 'vue-router'
import type { RegisterRequest } from '@/types'
// 登入與註冊共用一個彈窗，用上方的分頁切換
const props = defineProps<{ open: boolean; tab: 'login' | 'register'; reason?: string }>()
const auth = useAuthStore()
const modal = useModalStore()

// 登入
const email = ref("");
const password = ref("");
const errorMessage = ref("");

async function submit(){
  errorMessage.value = "";
  // 欄位空白時不送出請求
  if (!email.value.trim() || !password.value) {
    errorMessage.value = "請輸入 Email 和密碼"
    return
  }
  try {
    await auth.login(email.value, password.value)
    modal.close()
  } catch (e) {
    errorMessage.value = getErrorMessage(e)
  }
}

// 註冊
function emptyForm(): RegisterRequest {
  return { email: "", password: "", name: "", phone: "", identityNumber: "", address: "", agreePrivacy: false }
}
const form = reactive(emptyForm())
const fieldErrors = ref<Record<string, string>>({})
const registerError = ref("")

// 規則與後端 RegisterRequest 一致
function validateRegister(): Record<string, string> {
  const errors: Record<string, string> = {}
  const mail = form.email.trim()
  if (!mail) errors.email = "請輸入 Email"
  else if (mail.length > 255 || !/^[^\s@]+@[^\s@]+$/.test(mail)) errors.email = "Email 格式不正確"
  if (form.password.length < 8 || form.password.length > 64) errors.password = "密碼需為 8–64 個字"
  else if (!/[A-Za-z]/.test(form.password) || !/\d/.test(form.password)) errors.password = "密碼需包含英文字母與數字"
  if (!form.name.trim()) errors.name = "請輸入姓名"
  if (!/^09\d{8}$/.test(form.phone.trim())) errors.phone = "手機需為 09 開頭的 10 碼數字"
  if (!/^[A-Z][12]\d{8}$/.test(form.identityNumber.trim().toUpperCase())) errors.identityNumber = "身分證格式錯誤"
  if (!form.address.trim()) errors.address = "請輸入地址"
  if (!form.agreePrivacy) errors.agreePrivacy = "您必須同意服務條款才能註冊"
  return errors
}

async function submitRegister(){
  registerError.value = ""
  fieldErrors.value = validateRegister()
  if (Object.keys(fieldErrors.value).length) return
  try {
    await auth.register({
      email: form.email.trim(),
      password: form.password,
      name: form.name.trim(),
      phone: form.phone.trim(),
      identityNumber: form.identityNumber.trim().toUpperCase(),
      address: form.address.trim(),
      agreePrivacy: form.agreePrivacy,
    })
    modal.close()
  } catch (e) {
    // 400 的欄位錯誤顯示在欄位下方；其他錯誤（409 重複註冊、429 等）顯示在表單上方
    fieldErrors.value = getFieldErrors(e)
    if (!Object.keys(fieldErrors.value).some((key) => key in form)) {
      registerError.value = getErrorMessage(e)
    }
  }
}

// Google 登入：記下目前頁面，導向 Google，登入完由 /auth/google/callback 接手
const route = useRoute()
const googleLoading = ref(false)

async function loginWithGoogle(){
  errorMessage.value = ""
  registerError.value = ""
  googleLoading.value = true
  try {
    const url = await getGoogleAuthorizeUrl()
    sessionStorage.setItem("googleReturnTo", route.fullPath)
    window.location.href = url
  } catch (e) {
    const message = getErrorMessage(e)
    if (props.tab === 'login') errorMessage.value = message
    else registerError.value = message
    googleLoading.value = false
  }
}

// 打開彈窗時清空表單；切換分頁時清掉錯誤訊息
watch(() => props.open, (open) => {
  if (!open) return
  googleLoading.value = false
  email.value = ""
  password.value = ""
  Object.assign(form, emptyForm())
})
watch(() => [props.open, props.tab], () => {
  errorMessage.value = ""
  registerError.value = ""
  fieldErrors.value = {}
})
</script>

<template>
  <BaseModal :open="open" @close="modal.close()" :width="tab === 'login' ? 'max-w-md' : 'max-w-lg'">
    <BrandLogo small class="mb-6" />
    <h3 class="text-2xl font-bold text-brand-black">{{ tab === 'login' ? '歡迎回來' : '建立會員帳號' }}</h3>
    <p class="text-sm text-gray-500 mt-1.5 mb-6">
      {{ reason ?? (tab === 'login' ? '登入後可以收藏車輛、預約賞車、議價與付訂。' : '註冊後即可使用預約、議價、付訂與車主論壇。') }}
    </p>

    <div class="grid grid-cols-2 p-1 rounded-full bg-brand-gray border border-gray-200 mb-7">
      <button type="button" @click="modal.open('login')" :class="tab === 'login' ? 'bg-brand-black text-white shadow-sm' : 'text-gray-500'" class="py-2.5 rounded-full text-sm font-semibold">登入</button>
      <button type="button" @click="modal.open('register')" :class="tab === 'register' ? 'bg-brand-black text-white shadow-sm' : 'text-gray-500'" class="py-2.5 rounded-full text-sm font-semibold">註冊會員</button>
    </div>

    <!-- 登入 -->
    <form v-if="tab === 'login'" class="space-y-4" novalidate @submit.prevent = "submit">
      <!-- 登入失敗不透露帳號是否存在 -->
      <AlertBox v-if="errorMessage">{{ errorMessage }}</AlertBox>
      <div>
        <label for="login-email" class="form-label">Email</label>
        <input id="login-email" v-model="email" type="email" autocomplete="email" placeholder="you@example.com" class="form-input" />
      </div>
      <div>
        <label for="login-password" class="form-label">密碼</label>
        <input id="login-password" v-model="password" type="password" autocomplete="current-password" placeholder="請輸入密碼" class="form-input" />
      </div>
      <button type="submit" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-sm">登入</button>
      <p class="text-[11px] text-gray-400 text-center">嘗試次數過多時，請稍候一分鐘再試。</p>
    </form>

    <!-- 註冊：欄位與規則對應後端 RegisterRequest -->
    <form v-else class="space-y-4" novalidate @submit.prevent="submitRegister">
      <AlertBox v-if="registerError">{{ registerError }}</AlertBox>
      <div>
        <label for="reg-email" class="form-label">Email <span class="text-brand-accent">*</span></label>
        <input id="reg-email" v-model="form.email" type="email" autocomplete="email" maxlength="255" placeholder="you@example.com" :class="{ 'is-invalid': fieldErrors.email }" class="form-input" />
        <p v-if="fieldErrors.email" class="form-error">{{ fieldErrors.email }}</p>
      </div>
      <div>
        <label for="reg-password" class="form-label">密碼 <span class="text-brand-accent">*</span></label>
        <input id="reg-password" v-model="form.password" type="password" autocomplete="new-password" maxlength="64" placeholder="8–64 個字，包含英文字母與數字" :class="{ 'is-invalid': fieldErrors.password }" class="form-input" />
        <p v-if="fieldErrors.password" class="form-error">{{ fieldErrors.password }}</p>
      </div>
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
        <div>
          <label for="reg-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label>
          <input id="reg-name" v-model="form.name" type="text" maxlength="50" placeholder="王小明" :class="{ 'is-invalid': fieldErrors.name }" class="form-input" />
          <p v-if="fieldErrors.name" class="form-error">{{ fieldErrors.name }}</p>
        </div>
        <div>
          <label for="reg-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label>
          <input id="reg-phone" v-model="form.phone" type="tel" inputmode="numeric" maxlength="10" placeholder="0912345678" :class="{ 'is-invalid': fieldErrors.phone }" class="form-input" />
          <p v-if="fieldErrors.phone" class="form-error">{{ fieldErrors.phone }}</p>
          <p v-else class="form-hint">09 開頭的 10 碼數字</p>
        </div>
      </div>
      <div>
        <label for="reg-id" class="form-label">身分證字號 <span class="text-brand-accent">*</span></label>
        <input id="reg-id" v-model="form.identityNumber" type="text" maxlength="10" placeholder="A123456789" :class="{ 'is-invalid': fieldErrors.identityNumber }" class="form-input uppercase" />
        <p v-if="fieldErrors.identityNumber" class="form-error">{{ fieldErrors.identityNumber }}</p>
        <p v-else class="form-hint">加密儲存，會員資料只會顯示部分號碼</p>
      </div>
      <div>
        <label for="reg-address" class="form-label">地址 <span class="text-brand-accent">*</span></label>
        <input id="reg-address" v-model="form.address" type="text" maxlength="100" placeholder="台北市內湖區瑞光路 100 號" :class="{ 'is-invalid': fieldErrors.address }" class="form-input" />
        <p v-if="fieldErrors.address" class="form-error">{{ fieldErrors.address }}</p>
      </div>
      <div>
        <label class="flex items-start gap-3 text-sm text-gray-600">
          <input v-model="form.agreePrivacy" type="checkbox" class="brand-checkbox w-5 h-5 rounded mt-0.5" />
          <span>我已閱讀並同意 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">服務條款</a> 與 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">個人資料蒐集聲明</a></span>
        </label>
        <p v-if="fieldErrors.agreePrivacy" class="form-error">{{ fieldErrors.agreePrivacy }}</p>
      </div>
      <button type="submit" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-sm">建立帳號</button>
    </form>

    <div class="flex items-center gap-3 my-5 text-xs text-gray-400"><span class="flex-1 h-px bg-gray-200"></span>或<span class="flex-1 h-px bg-gray-200"></span></div>
    <button type="button" @click="loginWithGoogle" :disabled="googleLoading" class="w-full flex items-center justify-center gap-3 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray disabled:opacity-60 text-sm font-semibold transition-colors">
      <GoogleIcon />{{ googleLoading ? '前往 Google…' : `使用 Google 帳號${tab === 'login' ? '登入' : '註冊'}` }}
    </button>
    <p class="text-sm text-gray-500 text-center mt-6">
      {{ tab === 'login' ? '還沒有帳號？' : '已經有帳號了？' }}
      <button type="button" @click="modal.open(tab === 'login' ? 'register' : 'login')" class="font-semibold text-brand-black hover:text-brand-accent underline underline-offset-2">{{ tab === 'login' ? '註冊會員' : '登入' }}</button>
    </p>
  </BaseModal>
</template>

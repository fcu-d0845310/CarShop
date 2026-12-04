<script setup lang="ts">
import BaseModal from '@/components/common/BaseModal.vue'
import BrandLogo from '@/components/common/BrandLogo.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import GoogleIcon from './GoogleIcon.vue'
import RecaptchaMock from './RecaptchaMock.vue'

// 登入與註冊共用一個彈窗，用上方的分頁切換
defineProps<{ open: boolean; tab: 'login' | 'register'; showErrors?: boolean; reason?: string }>()
</script>

<template>
  <BaseModal :open="open" :width="tab === 'login' ? 'max-w-md' : 'max-w-lg'">
    <BrandLogo small class="mb-6" />
    <h3 class="text-2xl font-bold text-brand-black">{{ tab === 'login' ? '歡迎回來' : '建立會員帳號' }}</h3>
    <p class="text-sm text-gray-500 mt-1.5 mb-6">
      {{ reason ?? (tab === 'login' ? '登入後可以收藏車輛、預約賞車、議價與付訂。' : '註冊後即可使用預約、議價、付訂與車主論壇。') }}
    </p>

    <div class="grid grid-cols-2 p-1 rounded-full bg-brand-gray border border-gray-200 mb-7">
      <button type="button" :class="tab === 'login' ? 'bg-brand-black text-white shadow-sm' : 'text-gray-500'" class="py-2.5 rounded-full text-sm font-semibold">登入</button>
      <button type="button" :class="tab === 'register' ? 'bg-brand-black text-white shadow-sm' : 'text-gray-500'" class="py-2.5 rounded-full text-sm font-semibold">註冊會員</button>
    </div>

    <!-- 登入 -->
    <form v-if="tab === 'login'" class="space-y-4" novalidate @submit.prevent>
      <!-- 登入失敗不透露帳號是否存在 -->
      <AlertBox v-if="showErrors">Email 或密碼錯誤</AlertBox>
      <div>
        <label for="login-email" class="form-label">Email</label>
        <input id="login-email" type="email" autocomplete="email" placeholder="you@example.com" class="form-input" />
      </div>
      <div>
        <label for="login-password" class="form-label">密碼</label>
        <input id="login-password" type="password" autocomplete="current-password" placeholder="請輸入密碼" class="form-input" />
      </div>
      <RecaptchaMock />
      <button type="submit" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-sm">登入</button>
      <p class="text-[11px] text-gray-400 text-center">嘗試次數過多時，請稍候一分鐘再試。</p>
    </form>

    <!-- 註冊：欄位與規則對應後端 RegisterRequest -->
    <form v-else class="space-y-4" novalidate @submit.prevent>
      <div>
        <label for="reg-email" class="form-label">Email <span class="text-brand-accent">*</span></label>
        <input id="reg-email" type="email" autocomplete="email" placeholder="you@example.com" :class="{ 'is-invalid': showErrors }" class="form-input" />
        <p v-if="showErrors" class="form-error">Email 格式不正確</p>
      </div>
      <div>
        <label for="reg-password" class="form-label">密碼 <span class="text-brand-accent">*</span></label>
        <input id="reg-password" type="password" autocomplete="new-password" placeholder="8–64 個字，包含英文字母與數字" :class="{ 'is-invalid': showErrors }" class="form-input" />
        <p v-if="showErrors" class="form-error">密碼需包含英文字母與數字</p>
      </div>
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-4">
        <div>
          <label for="reg-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label>
          <input id="reg-name" type="text" maxlength="50" placeholder="王小明" class="form-input" />
        </div>
        <div>
          <label for="reg-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label>
          <input id="reg-phone" type="tel" inputmode="numeric" placeholder="0912345678" :class="{ 'is-invalid': showErrors }" class="form-input" />
          <p v-if="showErrors" class="form-error">手機需為 09 開頭的 10 碼數字</p>
          <p v-else class="form-hint">09 開頭的 10 碼數字</p>
        </div>
      </div>
      <div>
        <label for="reg-id" class="form-label">身分證字號 <span class="text-brand-accent">*</span></label>
        <input id="reg-id" type="text" maxlength="10" placeholder="A123456789" :class="{ 'is-invalid': showErrors }" class="form-input uppercase" />
        <p v-if="showErrors" class="form-error">身分證格式錯誤</p>
        <p v-else class="form-hint">加密儲存，會員資料只會顯示部分號碼</p>
      </div>
      <div>
        <label for="reg-address" class="form-label">地址 <span class="text-brand-accent">*</span></label>
        <input id="reg-address" type="text" maxlength="100" placeholder="台北市內湖區瑞光路 100 號" class="form-input" />
      </div>
      <div>
        <label class="flex items-start gap-3 text-sm text-gray-600">
          <input type="checkbox" class="brand-checkbox w-5 h-5 rounded mt-0.5" />
          <span>我已閱讀並同意 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">服務條款</a> 與 <a href="#" class="font-semibold text-brand-black underline underline-offset-2">個人資料蒐集聲明</a></span>
        </label>
        <p v-if="showErrors" class="form-error">您必須同意服務條款才能註冊</p>
      </div>
      <RecaptchaMock :error="showErrors ? '請勾選「我不是機器人」' : undefined" />
      <button type="submit" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-sm">建立帳號</button>
    </form>

    <div class="flex items-center gap-3 my-5 text-xs text-gray-400"><span class="flex-1 h-px bg-gray-200"></span>或<span class="flex-1 h-px bg-gray-200"></span></div>
    <button type="button" class="w-full flex items-center justify-center gap-3 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold transition-colors">
      <GoogleIcon />使用 Google 帳號{{ tab === 'login' ? '登入' : '註冊' }}
    </button>
    <p class="text-sm text-gray-500 text-center mt-6">
      {{ tab === 'login' ? '還沒有帳號？' : '已經有帳號了？' }}
      <button type="button" class="font-semibold text-brand-black hover:text-brand-accent underline underline-offset-2">{{ tab === 'login' ? '註冊會員' : '登入' }}</button>
    </p>
  </BaseModal>
</template>

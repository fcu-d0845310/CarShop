<script setup lang="ts">
import BaseModal from '@/components/common/BaseModal.vue'
import ModalHeader from '@/components/common/ModalHeader.vue'
// Google 第一次登入：IsProfileCompleted = false，補填後才能使用會員功能
defineProps<{ open: boolean }>()
</script>

<template>
  <BaseModal :open="open" width="max-w-lg">
    <ModalHeader kicker="GOOGLE 會員" title="補填會員資料" description="第一次使用 Google 登入，請補上以下資料才能使用會員功能。" />
    <div class="flex items-center gap-3 p-3 rounded-xl bg-brand-gray/80 border border-gray-200/70 mb-6">
      <span class="w-10 h-10 rounded-full bg-sky-700 text-white flex items-center justify-center font-bold">建</span>
      <div class="min-w-0">
        <p class="text-sm font-bold">王建民</p>
        <p class="text-xs text-gray-500 truncate">jianmin.wang@gmail.com · 已透過 Google 驗證</p>
      </div>
    </div>
    <form class="space-y-4" novalidate @submit.prevent>
      <div><label for="cp-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label><input id="cp-name" type="text" maxlength="50" value="王建民" class="form-input" /></div>
      <div><label for="cp-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label><input id="cp-phone" type="tel" placeholder="0912345678" class="form-input" /><p class="form-hint">09 開頭的 10 碼數字</p></div>
      <div><label for="cp-id" class="form-label">身分證字號 <span class="text-brand-accent">*</span></label><input id="cp-id" type="text" maxlength="10" placeholder="A123456789" class="form-input uppercase" /></div>
      <div><label for="cp-address" class="form-label">地址 <span class="text-brand-accent">*</span></label><input id="cp-address" type="text" maxlength="100" placeholder="台北市內湖區瑞光路 100 號" class="form-input" /></div>
      <label class="flex items-start gap-3 text-sm text-gray-600"><input type="checkbox" class="brand-checkbox w-5 h-5 rounded mt-0.5" /><span>我已閱讀並同意服務條款與個人資料蒐集聲明</span></label>
      <button type="submit" class="w-full py-3.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white font-bold text-sm transition-colors shadow-sm">完成，開始使用</button>
    </form>
  </BaseModal>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { Pencil } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import { me } from '@/mock'
import { formatDate, formatPhone } from '@/utils/format'
import { usePreview } from '@/composables/usePreview'

// 之後：GET /api/me、PUT /api/me（只能改姓名、手機、地址）。版面預覽：?state=edit 編輯中
const { state } = usePreview()
const editing = computed(() => state.value === 'edit')
const rows = [
  ['Email', me.email, ''],
  ['登入方式', me.authProvider === 'Google' ? 'Google 帳號' : 'Email 與密碼', ''],
  ['姓名', me.name, ''],
  ['手機', formatPhone(me.phone), ''],
  ['身分證字號', me.identityNumberMasked, '為了保護個資，只顯示部分號碼'],
  ['地址', me.address, ''],
  ['加入日期', formatDate(me.createdAt), ''],
]
</script>

<template>
  <SectionCard title="個人資料" description="姓名、手機與地址可以修改；Email 與身分證字號無法修改。">
    <template #action>
      <RouterLink v-if="!editing" to="/member/profile?state=edit" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl border border-gray-300 hover:border-brand-black text-sm font-semibold self-start"><Pencil class="w-4 h-4" />編輯資料</RouterLink>
    </template>
    <form v-if="editing" class="space-y-5 max-w-xl" novalidate @submit.prevent>
      <div><label for="pf-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label><input id="pf-name" type="text" maxlength="50" :value="me.name" class="form-input" /></div>
      <div><label for="pf-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label><input id="pf-phone" type="tel" :value="me.phone" class="form-input" /><p class="form-hint">09 開頭的 10 碼數字</p></div>
      <div><label for="pf-address" class="form-label">地址 <span class="text-brand-accent">*</span></label><input id="pf-address" type="text" maxlength="100" :value="me.address" class="form-input" /></div>
      <div class="grid grid-cols-2 sm:flex gap-3 pt-2">
        <RouterLink to="/member/profile" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold text-center">取消</RouterLink>
        <button type="submit" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-bold shadow-sm">儲存變更</button>
      </div>
    </form>
    <dl v-else>
      <div v-for="[label, value, note] in rows" :key="label" class="grid grid-cols-1 sm:grid-cols-4 gap-1 sm:gap-4 py-4 border-b border-gray-100 last:border-0">
        <dt class="text-sm text-gray-500">{{ label }}</dt>
        <dd class="sm:col-span-3 text-sm font-semibold" :class="{ 'font-mono': label === '身分證字號' }">{{ value }}<span v-if="note" class="block text-xs font-normal font-sans text-gray-400 mt-1">{{ note }}</span></dd>
      </div>
    </dl>
  </SectionCard>
</template>

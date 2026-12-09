<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { Pencil } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { updateMe } from '@/api/me'
import { getErrorMessage, getFieldErrors } from '@/api/errors'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { formatPhone } from '@/utils/format'

// GET /api/me 的資料已經在 auth store（auth.user）；PUT /api/me 只能改姓名、手機、地址
const auth = useAuthStore()
const toast = useToastStore()

onMounted(() => {
  auth.loadMe().catch(() => {})
})

const rows = computed(() => {
  const u = auth.user
  if (!u) return []
  return [
    ['Email', u.email, ''],
    ['登入方式', u.authProvider === 'Google' ? 'Google 帳號' : 'Email 與密碼', ''],
    ['姓名', u.name, ''],
    ['手機', u.phone ? formatPhone(u.phone) : '未填寫', ''],
    ['身分證字號', u.identityNumber ?? '未填寫', '為了保護個資，只顯示部分號碼'],
    ['地址', u.address ?? '未填寫', ''],
  ]
})

// 編輯：按「編輯資料」時把目前的值複製到表單
const editing = ref(false)
const form = reactive({ name: '', phone: '', address: '' })
const fieldErrors = ref<Record<string, string>>({})
const error = ref('')
const saving = ref(false)

function startEdit() {
  form.name = auth.user?.name ?? ''
  form.phone = auth.user?.phone ?? ''
  form.address = auth.user?.address ?? ''
  fieldErrors.value = {}
  error.value = ''
  editing.value = true
}

function validate() {
  const errors: Record<string, string> = {}
  if (!form.name.trim()) errors.name = '請輸入姓名'
  if (!/^09\d{8}$/.test(form.phone.trim())) errors.phone = '手機需為 09 開頭的 10 碼數字'
  if (!form.address.trim()) errors.address = '請輸入地址'
  return errors
}

async function save() {
  error.value = ''
  fieldErrors.value = validate()
  if (Object.keys(fieldErrors.value).length) return
  saving.value = true
  try {
    await updateMe({ name: form.name.trim(), phone: form.phone.trim(), address: form.address.trim() })
    await auth.loadMe()   // 標頭的名字也會跟著更新
    editing.value = false
    toast.show('已更新個人資料')
  } catch (e) {
    fieldErrors.value = getFieldErrors(e)
    if (!Object.keys(fieldErrors.value).length) error.value = getErrorMessage(e)
  } finally {
    saving.value = false
  }
}
</script>

<template>
  <SectionCard title="個人資料" description="姓名、手機與地址可以修改；Email 與身分證字號無法修改。">
    <template #action>
      <button v-if="!editing" type="button" @click="startEdit" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl border border-gray-300 hover:border-brand-black text-sm font-semibold self-start"><Pencil class="w-4 h-4" />編輯資料</button>
    </template>
    <form v-if="editing" class="space-y-5 max-w-xl" novalidate @submit.prevent="save">
      <AlertBox v-if="error">{{ error }}</AlertBox>
      <div>
        <label for="pf-name" class="form-label">姓名 <span class="text-brand-accent">*</span></label>
        <input id="pf-name" v-model="form.name" type="text" maxlength="50" :class="{ 'is-invalid': fieldErrors.name }" class="form-input" />
        <p v-if="fieldErrors.name" class="form-error">{{ fieldErrors.name }}</p>
      </div>
      <div>
        <label for="pf-phone" class="form-label">手機 <span class="text-brand-accent">*</span></label>
        <input id="pf-phone" v-model="form.phone" type="tel" maxlength="10" :class="{ 'is-invalid': fieldErrors.phone }" class="form-input" />
        <p v-if="fieldErrors.phone" class="form-error">{{ fieldErrors.phone }}</p>
        <p v-else class="form-hint">09 開頭的 10 碼數字</p>
      </div>
      <div>
        <label for="pf-address" class="form-label">地址 <span class="text-brand-accent">*</span></label>
        <input id="pf-address" v-model="form.address" type="text" maxlength="100" :class="{ 'is-invalid': fieldErrors.address }" class="form-input" />
        <p v-if="fieldErrors.address" class="form-error">{{ fieldErrors.address }}</p>
      </div>
      <div class="grid grid-cols-2 sm:flex gap-3 pt-2">
        <button type="button" @click="editing = false" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold text-center">取消</button>
        <button type="submit" :disabled="saving" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 disabled:opacity-60 text-white text-sm font-bold shadow-sm">{{ saving ? '儲存中…' : '儲存變更' }}</button>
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

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { onBeforeRouteLeave, useRoute, useRouter, type RouteLocationNormalized } from 'vue-router'
import { ChevronDown, CircleHelp, NotebookPen, MessagesSquare, Wrench, AlertCircle } from 'lucide-vue-next'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ConfirmDialog from '@/components/common/ConfirmDialog.vue'
import RichEditor from '@/components/forum/RichEditor.vue'
import { createPost, getPost, updatePost } from '@/api/posts'
import { getCars } from '@/api/cars'
import { getErrorMessage, getFieldErrors } from '@/api/errors'
import { CATEGORY_LABEL, CONTENT_MAX_LENGTH, TITLE_MAX_LENGTH } from '@/constants'
import { formatDateTime } from '@/utils/format'
import { carName } from '@/utils/car'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import type { PostCategory, PostDetail } from '@/types'

// 發文 /forum/new（從車輛頁進來會帶 ?carId=）、編輯 /forum/:id/edit 共用這一頁；路由守衛已確保登入
const props = defineProps<{ id?: string }>()
const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const toast = useToastStore()
const isEdit = computed(() => !!props.id)

const form = reactive({ category: '' as PostCategory | '', title: '', carId: '', content: '' })
const post = ref<PostDetail | null>(null)        // 編輯時的原文章
const carOptions = ref<{ id: number; name: string }[]>([])
const fieldErrors = ref<Record<string, string>>({})
const error = ref('')
const submitting = ref(false)

// 離開確認：載入完成時記下表單內容，之後有改動才詢問
let snapshot = ''
const snapshotOf = () => JSON.stringify(form)
const isDirty = () => snapshot !== '' && snapshotOf() !== snapshot
let saved = false

onMounted(async () => {
  try {
    // 可關聯的車輛：上架中的車（最多 50 台）
    const cars = await getCars({ pageSize: 50 })
    carOptions.value = cars.items.map((c) => ({ id: c.id, name: carName(c) }))
  } catch {
    // 車輛清單載入失敗時只能選「不關聯車輛」
  }

  if (props.id) {
    try {
      post.value = await getPost(Number(props.id))
    } catch (e) {
      error.value = getErrorMessage(e)
      return
    }
    // 只有作者能編輯（後端也會擋）；重新整理時 auth.user 可能還沒載入
    if (!auth.user) await auth.loadMe().catch(() => {})
    if (post.value.authorId !== auth.user?.id) {
      toast.show('只能編輯自己的文章')
      router.replace(`/forum/${props.id}`)
      return
    }
    form.category = post.value.category
    form.title = post.value.title
    form.content = post.value.content
    form.carId = post.value.carId ? String(post.value.carId) : ''
    // 已下架的車不在清單裡，補一個選項才顯示得出原本的關聯
    if (post.value.carId && !carOptions.value.some((c) => c.id === post.value!.carId)) {
      carOptions.value.unshift({ id: post.value.carId, name: post.value.carName ?? `車輛 #${post.value.carId}` })
    }
  } else if (typeof route.query.carId === 'string') {
    form.carId = route.query.carId
  }
  snapshot = snapshotOf()
})

// 內文只有空白段落時視為空的；有圖片也算有內容
const contentIsEmpty = (html: string) => !/<img/i.test(html) && !html.replace(/<[^>]*>|&nbsp;/g, '').trim()

function validate() {
  const errors: Record<string, string> = {}
  if (!form.category) errors.category = '請選擇分類'
  if (!form.title.trim()) errors.title = '請輸入標題'
  if (contentIsEmpty(form.content)) errors.content = '請輸入內文或插入照片'
  else if (form.content.length > CONTENT_MAX_LENGTH) errors.content = `內文超過 ${CONTENT_MAX_LENGTH.toLocaleString()} 字`
  return errors
}

async function submit() {
  error.value = ''
  fieldErrors.value = validate()
  if (Object.keys(fieldErrors.value).length) return

  const req = {
    category: form.category as PostCategory,
    title: form.title.trim(),
    content: form.content,
    carId: form.carId ? Number(form.carId) : null,
  }
  submitting.value = true
  try {
    const id = props.id ? Number(props.id) : await createPost(req)
    if (props.id) await updatePost(id, req)
    saved = true
    toast.show(props.id ? '已儲存變更' : '已發表文章')
    router.push(`/forum/${id}`)
  } catch (e) {
    fieldErrors.value = getFieldErrors(e)
    if (!Object.keys(fieldErrors.value).length) error.value = getErrorMessage(e)
  } finally {
    submitting.value = false
  }
}

// 有未儲存的內容時，換頁前先詢問；確認後放行原本要去的頁面
const leaveTarget = ref<RouteLocationNormalized | null>(null)
onBeforeRouteLeave((to) => {
  if (saved || !isDirty()) return true
  leaveTarget.value = to
  return false
})
function confirmLeave() {
  const target = leaveTarget.value
  leaveTarget.value = null
  saved = true
  if (target) router.push(target.fullPath)
}
function cancel() {
  router.push(props.id ? `/forum/${props.id}` : '/forum')
}

const errorCount = computed(() => Object.keys(fieldErrors.value).length)
const icons: Record<PostCategory, unknown> = { Question: CircleHelp, Review: NotebookPen, Discussion: MessagesSquare, Maintenance: Wrench }
const crumbs = computed(() => [
  { label: '首頁', to: '/' }, { label: '車主論壇', to: '/forum' },
  ...(post.value ? [{ label: post.value.title.length > 18 ? post.value.title.slice(0, 18) + '…' : post.value.title, to: `/forum/${post.value.id}` }] : []),
  { label: isEdit.value ? '編輯文章' : '發表文章' },
])
</script>

<template>
  <main class="pt-20 min-h-screen">
    <PageBreadcrumb :items="crumbs" />
    <div class="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10">
      <form class="bg-white rounded-2xl p-6 sm:p-10 shadow-sm border border-gray-100" novalidate @submit.prevent="submit">
        <div class="flex items-center gap-2.5 mb-2">
          <span class="w-1.5 h-7 rounded-full bg-brand-accent"></span>
          <h1 class="text-2xl sm:text-3xl font-bold">{{ isEdit ? '編輯文章' : '發表文章' }}</h1>
        </div>
        <p class="text-sm text-gray-500 mb-8">{{ isEdit ? '修改後按「儲存變更」，文章會立即更新。' : '分享你的用車經驗或提出問題，車主們會一起幫你解答。' }}</p>

        <div v-if="error || errorCount" class="flex items-start gap-3 p-4 rounded-xl bg-red-50 border border-red-100 text-sm text-red-800 mb-8" role="alert">
          <AlertCircle class="w-5 h-5 shrink-0 text-brand-accent" />{{ error || `還有 ${errorCount} 個欄位需要修正，請檢查下方標示紅色的地方。` }}
        </div>

        <fieldset class="mb-7">
          <legend class="text-sm font-bold mb-2.5">分類 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></legend>
          <div class="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
            <button v-for="(label, key) in CATEGORY_LABEL" :key="key" type="button" @click="form.category = key" :aria-pressed="form.category === key"
              :class="form.category === key ? 'bg-brand-black border-brand-black text-white shadow-sm' : fieldErrors.category ? 'border-brand-accent text-gray-700 bg-white' : 'border-gray-200 text-gray-700 bg-brand-gray/60 hover:border-brand-black'"
              class="flex items-center justify-center gap-2 py-3 rounded-xl border text-sm font-semibold transition-all">
              <component :is="icons[key]" class="w-4 h-4" />{{ label }}
            </button>
          </div>
          <p v-if="fieldErrors.category" class="form-error">{{ fieldErrors.category }}</p>
        </fieldset>

        <div class="mb-7">
          <label for="pf-title" class="block text-sm font-bold mb-2.5">標題 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></label>
          <input id="pf-title" v-model="form.title" type="text" :maxlength="TITLE_MAX_LENGTH" placeholder="例如：Altis 開了一年的真實油耗與保養花費"
            :class="fieldErrors.title ? 'border-brand-accent bg-white' : 'border-gray-200 bg-brand-gray/60'" class="w-full px-4 py-3.5 rounded-xl border text-sm focus:bg-white focus:outline-none focus:border-brand-black" />
          <div class="flex justify-between mt-1.5 text-xs">
            <span class="text-brand-accent">{{ fieldErrors.title ?? '' }}</span>
            <span class="text-gray-400">{{ form.title.length }} / {{ TITLE_MAX_LENGTH }}</span>
          </div>
        </div>

        <div class="mb-7">
          <label for="pf-car" class="block text-sm font-bold mb-2.5">關聯車輛 <span class="text-xs font-normal text-gray-400 ml-1">選填</span></label>
          <div class="relative">
            <select id="pf-car" v-model="form.carId" class="w-full appearance-none px-4 py-3.5 pr-10 rounded-xl border border-gray-200 bg-brand-gray/60 text-sm focus:bg-white focus:outline-none focus:border-brand-black cursor-pointer">
              <option value="">不關聯車輛</option>
              <option v-for="c in carOptions" :key="c.id" :value="String(c.id)">{{ c.name }}</option>
            </select>
            <ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" />
          </div>
          <p class="form-hint">選了車輛後，文章會出現在那台車頁面的「車主論壇討論」中。</p>
        </div>

        <div class="mb-8">
          <p class="text-sm font-bold mb-2.5">內文 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></p>
          <RichEditor v-model="form.content" :invalid="!!fieldErrors.content" />
          <p v-if="fieldErrors.content" class="form-error">{{ fieldErrors.content }}</p>
        </div>

        <div class="flex flex-col-reverse sm:flex-row sm:items-center justify-between gap-3 pt-6 border-t border-gray-100">
          <span class="text-xs text-gray-400">{{ post ? '發表於 ' + formatDateTime(post.createdAt) : '發表後可以隨時編輯或刪除' }}</span>
          <div class="grid grid-cols-2 sm:flex gap-3">
            <button type="button" @click="cancel" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold">取消</button>
            <button type="submit" :disabled="submitting" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 disabled:opacity-60 text-white text-sm font-bold shadow-sm">{{ submitting ? '送出中…' : isEdit ? '儲存變更' : '發表文章' }}</button>
          </div>
        </div>
      </form>
    </div>
    <ConfirmDialog :open="leaveTarget !== null" title="離開這個頁面？" confirm-text="離開" @cancel="leaveTarget = null" @confirm="confirmLeave">
      你輸入的內容還沒有{{ isEdit ? '儲存' : '發表' }}，離開後會遺失。
    </ConfirmDialog>
  </main>
</template>

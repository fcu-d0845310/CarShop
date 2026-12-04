<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { ChevronDown, CircleHelp, NotebookPen, MessagesSquare, Wrench, AlertCircle } from 'lucide-vue-next'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ConfirmDialog from '@/components/common/ConfirmDialog.vue'
import RichEditorMock from '@/components/forum/RichEditorMock.vue'
import { cars, getPostDetail } from '@/mock'
import { CATEGORY_LABEL, TITLE_MAX_LENGTH } from '@/constants'
import { carTitle, formatDateTime } from '@/utils/format'
import { usePreview } from '@/composables/usePreview'
import type { PostCategory } from '@/types'

// 發文 /forum/new（從車輛頁進來會帶 ?carId=）、編輯 /forum/:id/edit 共用這一頁
const props = defineProps<{ id?: string }>()
const route = useRoute()
const { state } = usePreview()
const isEdit = computed(() => !!props.id)
const post = computed(() => (props.id ? getPostDetail(Number(props.id)) : null))

// 之後：編輯時呼叫 GET /api/posts/{id} 帶入；送出呼叫 POST /api/posts 或 PUT /api/posts/{id}
const form = computed(() => ({
  category: post.value?.category ?? null,
  title: post.value?.title ?? '',
  carId: post.value?.carId ?? (route.query.carId ? Number(route.query.carId) : null),
  content: post.value?.content ?? '',
}))
const showErrors = computed(() => state.value === 'error') // 版面預覽：?state=error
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
      <form class="bg-white rounded-2xl p-6 sm:p-10 shadow-sm border border-gray-100" novalidate @submit.prevent>
        <div class="flex items-center gap-2.5 mb-2">
          <span class="w-1.5 h-7 rounded-full bg-brand-accent"></span>
          <h1 class="text-2xl sm:text-3xl font-bold">{{ isEdit ? '編輯文章' : '發表文章' }}</h1>
        </div>
        <p class="text-sm text-gray-500 mb-8">{{ isEdit ? '修改後按「儲存變更」，文章會立即更新。' : '分享你的用車經驗或提出問題，車主們會一起幫你解答。' }}</p>

        <div v-if="showErrors" class="flex items-start gap-3 p-4 rounded-xl bg-red-50 border border-red-100 text-sm text-red-800 mb-8" role="alert">
          <AlertCircle class="w-5 h-5 shrink-0 text-brand-accent" />還有 3 個欄位需要修正，請檢查下方標示紅色的地方。
        </div>

        <fieldset class="mb-7">
          <legend class="text-sm font-bold mb-2.5">分類 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></legend>
          <div class="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
            <button v-for="(label, key) in CATEGORY_LABEL" :key="key" type="button"
              :class="form.category === key ? 'bg-brand-black border-brand-black text-white shadow-sm' : showErrors ? 'border-brand-accent text-gray-700 bg-white' : 'border-gray-200 text-gray-700 bg-brand-gray/60 hover:border-brand-black'"
              class="flex items-center justify-center gap-2 py-3 rounded-xl border text-sm font-semibold transition-all">
              <component :is="icons[key]" class="w-4 h-4" />{{ label }}
            </button>
          </div>
          <p v-if="showErrors" class="form-error">請選擇分類</p>
        </fieldset>

        <div class="mb-7">
          <label for="pf-title" class="block text-sm font-bold mb-2.5">標題 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></label>
          <input id="pf-title" type="text" :maxlength="TITLE_MAX_LENGTH" :value="form.title" placeholder="例如：Altis 開了一年的真實油耗與保養花費"
            :class="showErrors ? 'border-brand-accent bg-white' : 'border-gray-200 bg-brand-gray/60'" class="w-full px-4 py-3.5 rounded-xl border text-sm focus:bg-white focus:outline-none focus:border-brand-black" />
          <div class="flex justify-between mt-1.5 text-xs">
            <span class="text-brand-accent">{{ showErrors ? '請輸入標題' : '' }}</span>
            <span class="text-gray-400">{{ form.title.length }} / {{ TITLE_MAX_LENGTH }}</span>
          </div>
        </div>

        <div class="mb-7">
          <label for="pf-car" class="block text-sm font-bold mb-2.5">關聯車輛 <span class="text-xs font-normal text-gray-400 ml-1">選填</span></label>
          <div class="relative">
            <select id="pf-car" class="w-full appearance-none px-4 py-3.5 pr-10 rounded-xl border border-gray-200 bg-brand-gray/60 text-sm focus:bg-white focus:outline-none focus:border-brand-black cursor-pointer">
              <option value="">不關聯車輛</option>
              <option v-for="c in cars" :key="c.id" :value="c.id" :selected="form.carId === c.id">{{ carTitle(c) }}</option>
            </select>
            <ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" />
          </div>
          <p class="form-hint">選了車輛後，文章會出現在那台車頁面的「車主論壇討論」中。</p>
        </div>

        <div class="mb-8">
          <p class="text-sm font-bold mb-2.5">內文 <span class="text-xs font-normal text-gray-400 ml-1">必填</span></p>
          <RichEditorMock :content="form.content" :invalid="showErrors" />
          <p v-if="showErrors" class="form-error">請輸入內文或插入照片</p>
        </div>

        <div class="flex flex-col-reverse sm:flex-row sm:items-center justify-between gap-3 pt-6 border-t border-gray-100">
          <span class="text-xs text-gray-400">{{ post ? '發表於 ' + formatDateTime(post.createdAt) : '發表後可以隨時編輯或刪除' }}</span>
          <div class="grid grid-cols-2 sm:flex gap-3">
            <button type="button" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold">取消</button>
            <button type="submit" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-bold shadow-sm">{{ isEdit ? '儲存變更' : '發表文章' }}</button>
          </div>
        </div>
      </form>
    </div>
    <ConfirmDialog :open="state === 'leave'" title="離開這個頁面？" confirm-text="離開">
      你輸入的內容還沒有{{ isEdit ? '儲存' : '發表' }}，離開後會遺失。
    </ConfirmDialog>
  </main>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { PenSquare, Pencil, Trash2, CarFront, NotebookPen } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import AppPagination from '@/components/common/AppPagination.vue'
import ConfirmDialog from '@/components/common/ConfirmDialog.vue'
import CategoryPill from '@/components/forum/CategoryPill.vue'
import { deletePost, getMyPosts } from '@/api/posts'
import { getErrorMessage } from '@/api/errors'
import { useLoader } from '@/composables/useLoader'
import { useToastStore } from '@/stores/toast'
import { formatDateTime } from '@/utils/format'
import type { PostListItem } from '@/types'

const PAGE_SIZE = 10
const toast = useToastStore()
const page = ref(1)
const { data, loading, error, load } = useLoader(() => getMyPosts(page.value, PAGE_SIZE), { items: [], page: 1, pageSize: PAGE_SIZE, totalCount: 0 })
const totalPages = computed(() => Math.ceil(data.value.totalCount / PAGE_SIZE))
watch(page, load, { immediate: true })

// 刪除：先開確認對話框，確認後才呼叫 API
const deleting = ref<PostListItem | null>(null)
async function confirmDelete() {
  const post = deleting.value
  if (!post) return
  deleting.value = null
  try {
    await deletePost(post.id)
    toast.show('已刪除文章')
    // 刪掉這頁最後一篇時回到上一頁
    if (data.value.items.length === 1 && page.value > 1) page.value--
    else await load()
  } catch (e) {
    toast.show(getErrorMessage(e))
  }
}
</script>

<template>
  <SectionCard title="我的文章" description="你在車主論壇發表的文章，可以在這裡查看、編輯或刪除。">
    <template #action>
      <RouterLink to="/forum/new" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold self-start"><PenSquare class="w-4 h-4" />發表文章</RouterLink>
    </template>
    <AlertBox v-if="error">{{ error }}</AlertBox>
    <div v-else-if="data.items.length" class="divide-y divide-gray-100">
      <div v-for="p in data.items" :key="p.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-3 md:gap-4 items-center">
        <RouterLink :to="`/forum/${p.id}`" class="md:col-span-7 group min-w-0">
          <span class="flex flex-wrap items-center gap-2 mb-1.5"><CategoryPill :category="p.category" /><span v-if="p.carName" class="text-xs text-gray-500 inline-flex items-center gap-1"><CarFront class="w-3.5 h-3.5" />{{ p.carName }}</span></span>
          <span class="block font-bold group-hover:text-brand-accent transition-colors leading-snug">{{ p.title }}</span>
          <span class="block text-xs text-gray-400 mt-1">發表於 {{ formatDateTime(p.createdAt) }}</span>
        </RouterLink>
        <div class="md:col-span-2 flex md:flex-col md:items-center items-baseline gap-1.5">
          <span :class="p.commentCount ? 'text-brand-black' : 'text-gray-300'" class="text-xl font-light">{{ p.commentCount }}</span><span class="text-xs text-gray-400">則留言</span>
        </div>
        <div class="md:col-span-3 flex md:justify-end gap-2">
          <RouterLink :to="`/forum/${p.id}/edit`" class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border border-gray-200 hover:border-brand-black text-xs font-semibold"><Pencil class="w-3.5 h-3.5" />編輯</RouterLink>
          <button type="button" @click="deleting = p" class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border border-gray-200 hover:border-brand-accent hover:text-brand-accent text-xs font-semibold text-gray-600"><Trash2 class="w-3.5 h-3.5" />刪除</button>
        </div>
      </div>
      <AppPagination v-if="totalPages > 1" :page="page" :total-pages="totalPages" @change="(n) => (page = n)" />
    </div>
    <p v-else-if="loading" class="text-center py-10 text-sm text-gray-400">載入中…</p>
    <EmptyState v-else :icon="NotebookPen" title="還沒有發表過文章" description="分享你的用車心得或提出問題，車主們會一起幫你解答。">
      <RouterLink to="/forum/new" class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold"><PenSquare class="w-4 h-4" />發表文章</RouterLink>
    </EmptyState>
    <ConfirmDialog :open="deleting !== null" title="刪除這篇文章？" confirm-text="刪除文章" @cancel="deleting = null" @confirm="confirmDelete">
      「{{ deleting?.title }}」和底下的 <b class="text-brand-black">{{ deleting?.commentCount }}</b> 則留言會一起刪除，刪除後無法復原。
    </ConfirmDialog>
  </SectionCard>
</template>

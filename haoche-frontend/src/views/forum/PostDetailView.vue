<script setup lang="ts">
import { computed, provide, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { Pencil, Trash2, Lock, ChevronRight } from 'lucide-vue-next'
import PageBreadcrumb from '@/components/common/PageBreadcrumb.vue'
import ConfirmDialog from '@/components/common/ConfirmDialog.vue'
import CategoryPill from '@/components/forum/CategoryPill.vue'
import CommentItem from '@/components/forum/CommentItem.vue'
import CommentForm from '@/components/forum/CommentForm.vue'
import { commentActionsKey } from '@/components/forum/commentActions'
import AlertBox from '@/components/common/AlertBox.vue'
import { CATEGORY_LABEL } from '@/constants'
import { formatDateTime, formatPrice } from '@/utils/format'
import { imageOrDefault } from '@/utils/car'
import type { CarDetail, PostDetail, PostListItem } from '@/types'
import { createComment, deleteComment, deletePost, getPost, getPosts, updateComment } from '@/api/posts'
import { getCar } from '@/api/cars'
import { useToastStore } from '@/stores/toast'
import { getErrorMessage } from '@/api/errors'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'
import axios from 'axios'
const props = defineProps<{ id: string }>()
const router = useRouter()
const auth = useAuthStore()
const modal = useModalStore()
const toast = useToastStore()

const post = ref<PostDetail | null>(null)
const notFound = ref(false)
async function loadPost(){
  notFound.value = false;
  try{
    post.value = await getPost(Number(props.id))
  }
  catch(e){
    if(axios.isAxiosError(e) && e.response?.status === 404){
      notFound.value = true
    }
  }
}
watch(() =>props.id , loadPost,{immediate: true})
// 未登入為 null
const currentUserId = computed(() => auth.user?.id ?? null)
const isAuthor = computed(() => post.value?.authorId === currentUserId.value)
const commentCount = computed(() => post.value?.comments.reduce((n, c) => n + 1 + c.replies.length, 0) ?? 0)

// 側欄：關聯車輛（已售出的車查不到，就不顯示卡片）與同一台車的其他討論
const car = ref<CarDetail | null>(null)
const sameCar = ref<PostListItem[]>([])
watch(() => post.value?.carId, async (carId) => {
  car.value = null
  sameCar.value = []
  if (!carId) return
  const [carResult, postsResult] = await Promise.allSettled([getCar(carId), getPosts({ carId, pageSize: 4 })])
  if (carResult.status === 'fulfilled') car.value = carResult.value
  if (postsResult.status === 'fulfilled') sameCar.value = postsResult.value.items.filter((p) => p.id !== post.value?.id).slice(0, 3)
})
const hasSidebar = computed(() => !!car.value || sameCar.value.length > 0)

// 只看發文者：其他人的留言變淡
const opOnly = ref(false)

// 刪除文章（只有作者看得到按鈕；後端也會檢查）
const deletingPost = ref(false)
async function confirmDeletePost() {
  deletingPost.value = false
  try {
    await deletePost(Number(props.id))
    toast.show('已刪除文章')
    router.push('/forum')
  } catch (e) {
    toast.show(getErrorMessage(e))
  }
}
// 發表留言
const commentError = ref("")
// 改變 key 會重建 CommentForm，用來清空留言框
const commentFormKey = ref(0)

async function addComment(content: string) {
  commentError.value = ""
  try {
    await createComment(Number(props.id), content)
    await loadPost()
    // 成功才清空；失敗時保留內容讓使用者重送
    commentFormKey.value++
  } catch (e) {
    commentError.value = getErrorMessage(e)
  }
}

// 回覆、編輯、刪除留言：同一時間只有一則留言在編輯或回覆
const editingId = ref<number | null>(null)
const replyingId = ref<number | null>(null)
const deletingId = ref<number | null>(null)

function cancel() {
  editingId.value = null
  replyingId.value = null
}

// 呼叫 API，成功後關閉表單並重新載入；失敗時保留表單並顯示錯誤
async function runCommentAction(action: () => Promise<unknown>) {
  commentError.value = ""
  try {
    await action()
    cancel()
    await loadPost()
  } catch (e) {
    commentError.value = getErrorMessage(e)
  }
}

provide(commentActionsKey, {
  editingId,
  replyingId,
  startReply: (commentId) => { cancel(); replyingId.value = commentId },
  startEdit: (commentId) => { cancel(); editingId.value = commentId },
  cancel,
  reply: (parentId, content) => runCommentAction(() => createComment(Number(props.id), content, parentId)),
  save: (commentId, content) => runCommentAction(() => updateComment(Number(props.id), commentId, content)),
  remove: (commentId) => { deletingId.value = commentId },
})

// 刪除第一層留言時，底下的回覆會一起刪除
const deletingReplyCount = computed(() => post.value?.comments.find((c) => c.id === deletingId.value)?.replies.length ?? 0)

async function confirmDelete() {
  const commentId = deletingId.value
  if (commentId === null) return
  deletingId.value = null
  await runCommentAction(() => deleteComment(Number(props.id), commentId))
}

const avatarBg = (id: number) => ['bg-slate-700', 'bg-rose-800', 'bg-emerald-800', 'bg-indigo-800', 'bg-amber-800'][id % 5]
</script>

<template>
  <main class="pt-20 min-h-screen">
    <template v-if="notFound">
      <PageBreadcrumb :items="[{ label: '首頁', to: '/' }, { label: '車主論壇', to: '/forum' }, { label: '找不到文章' }]" :back="{ label: '返回車主論壇', to: '/forum' }" />
      <div class="max-w-xl mx-auto px-4 py-24 text-center">
        <p class="text-7xl font-bold text-gray-200 tracking-tight">404</p>
        <h1 class="text-2xl font-bold mt-4">找不到這篇文章</h1>
        <p class="text-gray-500 mt-2">文章可能已經被作者刪除，或網址有誤。</p>
        <div class="flex justify-center gap-3 mt-8">
          <RouterLink to="/forum" class="px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold">回到車主論壇</RouterLink>
          <RouterLink to="/forum/new" class="px-6 py-3 rounded-full bg-white border border-gray-300 hover:bg-brand-gray text-sm font-semibold">發表文章</RouterLink>
        </div>
      </div>
    </template>

    <template v-else-if="post">
      <PageBreadcrumb :items="[{ label: '首頁', to: '/' }, { label: '車主論壇', to: '/forum' }, { label: post.title }]" :back="{ label: '返回車主論壇', to: '/forum' }" />
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10 grid grid-cols-1 lg:grid-cols-12 gap-8 items-start">
        <div :class="hasSidebar ? 'lg:col-span-8' : 'lg:col-span-12 w-full max-w-4xl mx-auto'" class="space-y-8 min-w-0">
          <article class="bg-white rounded-2xl p-6 sm:p-10 shadow-sm border border-gray-100">
            <CategoryPill :category="post.category" class="mb-4" />
            <h1 class="text-2xl sm:text-3xl font-bold leading-snug">{{ post.title }}</h1>
            <div class="flex flex-wrap items-center gap-3 mt-5 pb-6 border-b border-gray-100">
              <span :class="avatarBg(post.authorId)" class="w-10 h-10 rounded-full text-white flex items-center justify-center text-sm font-bold">{{ post.authorName.slice(0, 1) }}</span>
              <div>
                <p class="text-sm font-bold">{{ post.authorName }}</p>
                <p class="text-xs text-gray-400">發表於 {{ formatDateTime(post.createdAt) }}</p>
              </div>
              <div v-if="isAuthor" class="ml-auto flex items-center gap-2">
                <RouterLink :to="`/forum/${post.id}/edit`" class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border border-gray-200 hover:border-brand-black text-xs font-semibold"><Pencil class="w-3.5 h-3.5" />編輯文章</RouterLink>
                <button type="button" @click="deletingPost = true" class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border border-gray-200 hover:border-brand-accent hover:text-brand-accent text-xs font-semibold text-gray-600"><Trash2 class="w-3.5 h-3.5" />刪除文章</button>
              </div>
            </div>
            <!-- 內文是後端 HtmlSanitizer 過濾過的 HTML，才可以用 v-html -->
            <div class="post-body mt-6" v-html="post.content"></div>
          </article>

          <section class="bg-white rounded-2xl p-6 sm:p-8 shadow-sm border border-gray-100">
            <div class="flex flex-wrap items-center justify-between gap-3 pb-5 mb-5 border-b border-gray-100">
              <div class="flex items-center gap-2.5">
                <span class="w-1.5 h-6 rounded-full bg-brand-accent"></span>
                <h2 class="text-xl font-bold">留言</h2>
                <span class="px-2.5 py-0.5 rounded-full bg-brand-gray text-xs font-bold">{{ commentCount }}</span>
              </div>
              <div class="flex items-center bg-brand-gray p-1 rounded-full text-xs font-semibold">
                <button type="button" @click="opOnly = false" :class="!opOnly ? 'bg-white shadow-sm' : 'text-gray-500'" class="px-3.5 py-1.5 rounded-full">全部</button>
                <button type="button" @click="opOnly = true" :class="opOnly ? 'bg-white shadow-sm' : 'text-gray-500'" class="px-3.5 py-1.5 rounded-full">只看發文者</button>
              </div>
            </div>
            <AlertBox v-if="commentError" class="mb-3">{{ commentError }}</AlertBox>
            <CommentForm v-if="auth.isLoggedIn" :key="commentFormKey" @submit="addComment" />
            <div v-else class="flex flex-wrap items-center justify-between gap-3 p-4 rounded-xl bg-brand-gray border border-dashed border-gray-300 text-sm text-gray-600">
              <span class="flex items-center gap-2"><Lock class="w-4 h-4 text-gray-400" />登入後就能留言和回覆。</span>
              <button type="button" @click="modal.open('login')" class="px-5 py-2 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-xs font-semibold">立即登入</button>
            </div>
            <div v-if="post.comments.length" class="mt-4 divide-y divide-gray-100">
              <CommentItem v-for="cm in post.comments" :key="cm.id" :comment="cm" :post-author-id="post.authorId" :current-user-id="currentUserId"
                :dim-non-author="opOnly" />
            </div>
            <p v-else class="text-center py-10 text-sm text-gray-400">還沒有人留言，搶先分享你的看法。</p>
          </section>
        </div>

        <aside v-if="hasSidebar" class="lg:col-span-4 space-y-6 lg:sticky lg:top-24">
          <div v-if="car" class="bg-white rounded-2xl overflow-hidden shadow-sm border border-gray-100">
            <div class="relative aspect-[16/10] bg-gray-100">
              <img :src="imageOrDefault(car.images[0]?.url)" alt="" class="w-full h-full object-cover" />
              <span class="absolute top-3 left-3 bg-black/80 text-white text-[11px] font-semibold px-3 py-1 rounded-full">這篇文章關聯的車輛</span>
            </div>
            <div class="p-5">
              <p class="text-xs font-bold tracking-[0.16em] text-gray-400 uppercase">{{ car.brand }}</p>
              <p class="text-base font-bold mt-1 leading-snug">{{ car.model }}</p>
              <div class="flex items-end justify-between gap-2 mt-4">
                <div><p class="text-[11px] text-gray-400">售價</p><p class="text-xl font-bold">{{ formatPrice(car.sellingPrice) }}</p></div>
                <RouterLink :to="`/cars/${car.id}`" class="bg-brand-black hover:bg-brand-accent text-white text-xs font-semibold px-4 py-2.5 rounded-full inline-flex items-center gap-1.5">查看車輛<ChevronRight class="w-4 h-4" /></RouterLink>
              </div>
            </div>
          </div>
          <div v-if="sameCar.length" class="bg-white rounded-2xl p-5 shadow-sm border border-gray-100">
            <p class="text-xs font-bold tracking-wider text-gray-500 mb-2">同一台車的其他討論</p>
            <div class="divide-y divide-gray-100">
              <RouterLink v-for="x in sameCar" :key="x.id" :to="`/forum/${x.id}`" class="block py-3 group">
                <p class="text-sm font-semibold group-hover:text-brand-accent leading-snug line-clamp-2">{{ x.title }}</p>
                <p class="text-[11px] text-gray-400 mt-1">{{ CATEGORY_LABEL[x.category] }} · {{ x.commentCount }} 則留言</p>
              </RouterLink>
            </div>
          </div>
        </aside>
      </div>

      <ConfirmDialog :open="deletingId !== null" title="刪除這則留言？" confirm-text="刪除留言" @cancel="deletingId = null" @confirm="confirmDelete">
        <template v-if="deletingReplyCount">這則留言的 <b class="text-brand-black">{{ deletingReplyCount }}</b> 則回覆也會一起刪除，</template>刪除後無法復原。
      </ConfirmDialog>
      <ConfirmDialog :open="deletingPost" title="刪除這篇文章？" confirm-text="刪除文章" @cancel="deletingPost = false" @confirm="confirmDeletePost">
        文章和底下的 <b class="text-brand-black">{{ commentCount }}</b> 則留言會一起刪除，刪除後無法復原。
      </ConfirmDialog>
    </template>
  </main>
</template>

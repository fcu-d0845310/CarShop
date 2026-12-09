<script setup lang="ts">
import { computed, inject } from 'vue'
import { Reply } from 'lucide-vue-next'
import type { CommentItem } from '@/types'
import CommentForm from './CommentForm.vue'
import { formatRelative } from '@/utils/format'
import { commentActionsKey } from './commentActions'

const props = withDefaults(defineProps<{
  comment: CommentItem
  postAuthorId: number
  currentUserId: number | null // 未登入為 null
  isReply?: boolean
  dimNonAuthor?: boolean // 只看發文者
}>(), { isReply: false, dimNonAuthor: false })

// 留言操作由上層 PostDetailView provide，不論第幾層都直接取用
const injected = inject(commentActionsKey)
if (!injected) throw new Error('CommentItem 必須放在有 provide commentActionsKey 的元件底下')
const actions = injected
// 解構出來的 ref 在 template 會自動取 .value
const { editingId, replyingId } = actions

// 回覆第二層的回覆時，在內容前面加上 @名字
function submitReply(content: string) {
  const text = props.isReply ? `@${props.comment.authorName} ${content}` : content
  return actions.reply(props.comment.id, text)
}
const isMine = computed(() => props.currentUserId === props.comment.authorId)
const isOp = computed(() => props.comment.authorId === props.postAuthorId)
// 回覆「回覆」時內容開頭的 @名字 用強調色
const mention = computed(() => props.comment.content.match(/^@(\S+)\s/))
const body = computed(() => (mention.value ? props.comment.content.slice(mention.value[0].length) : props.comment.content))
const avatarBg = ['bg-slate-700', 'bg-rose-800', 'bg-emerald-800', 'bg-indigo-800', 'bg-amber-800', 'bg-cyan-800', 'bg-teal-800']
</script>

<template>
  <div :class="[isReply ? 'py-3' : 'py-5', dimNonAuthor && !isOp ? 'opacity-40' : '']">
    <div class="flex gap-3">
      <span :class="[isReply ? 'w-8 h-8' : 'w-9 h-9', avatarBg[comment.authorId % avatarBg.length]]" class="shrink-0 rounded-full text-white flex items-center justify-center text-xs font-bold">{{ comment.authorName.slice(0, 1) }}</span>
      <div class="flex-1 min-w-0">
        <div class="flex flex-wrap items-center gap-2">
          <span class="text-sm font-bold">{{ comment.authorName }}</span>
          <span v-if="isOp" class="px-2 py-0.5 rounded-full bg-brand-black text-white text-[10px] font-semibold">發文者</span>
          <span v-if="isMine" class="px-2 py-0.5 rounded-full bg-brand-gray text-gray-600 text-[10px] font-semibold border border-gray-200">你</span>
          <time :datetime="comment.createdAt" class="text-xs text-gray-400">{{ formatRelative(comment.createdAt) }}</time>
        </div>

        <CommentForm v-if="editingId === comment.id" @submit="(content) => actions.save(comment.id, content)" @cancel="actions.cancel()" mode="edit" :initial-content="comment.content" class="mt-2" />
        <template v-else>
          <p class="mt-1.5 text-sm text-gray-700 leading-relaxed whitespace-pre-wrap break-words"><span v-if="mention" class="text-brand-accent font-medium">@{{ mention[1] }} </span>{{ body }}</p>
          <div class="flex items-center gap-4 mt-2 text-xs">
            <button v-if="currentUserId" type="button" @click="actions.startReply(comment.id)" class="inline-flex items-center gap-1 text-gray-500 hover:text-brand-black font-medium"><Reply class="w-3.5 h-3.5" />回覆</button>
            <template v-if="isMine">
              <button type="button" @click="actions.startEdit(comment.id)" class="text-gray-500 hover:text-brand-black font-medium">編輯</button>
              <button type="button" @click="actions.remove(comment.id)" class="text-gray-500 hover:text-brand-accent font-medium">刪除</button>
            </template>
          </div>
        </template>

        <CommentForm v-if="replyingId === comment.id" mode="reply" @submit="submitReply" @cancel="actions.cancel()" :reply-to="comment.authorName" class="mt-3" />

        <!-- 第二層：只有第一層留言會有 replies -->
        <div v-if="!isReply && comment.replies.length" class="mt-3 pl-4 border-l-2 border-gray-100 divide-y divide-gray-50">
          <CommentItem
            v-for="r in comment.replies" :key="r.id" :comment="r" :post-author-id="postAuthorId" :current-user-id="currentUserId"
            :dim-non-author="dimNonAuthor" is-reply
          />
        </div>
      </div>
    </div>
  </div>
</template>

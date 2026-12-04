<script setup lang="ts">
import { COMMENT_MAX_LENGTH } from '@/constants'
withDefaults(defineProps<{ mode?: 'new' | 'reply' | 'edit'; replyTo?: string; initialContent?: string }>(), { mode: 'new', replyTo: undefined, initialContent: '' })
</script>

<template>
  <form class="space-y-2" @submit.prevent>
    <p v-if="replyTo" class="text-xs text-gray-500">回覆 <span class="font-semibold text-brand-accent">@{{ replyTo }}</span></p>
    <!-- 留言是純文字：顯示時一律用 {{ }}，不可以用 v-html -->
    <textarea :rows="mode === 'new' ? 3 : 2" :maxlength="COMMENT_MAX_LENGTH" :value="initialContent"
      :placeholder="mode === 'reply' ? '寫下你的回覆…' : '分享你的看法…'"
      class="w-full px-4 py-3 rounded-xl bg-brand-gray/60 border border-gray-200 text-sm leading-relaxed focus:bg-white focus:outline-none focus:border-brand-black resize-y"></textarea>
    <div class="flex items-center justify-between gap-2">
      <span class="text-xs text-gray-400">{{ initialContent.length }} / {{ COMMENT_MAX_LENGTH }}</span>
      <div class="flex items-center gap-2">
        <button v-if="mode !== 'new'" type="button" class="px-4 py-2 rounded-xl text-xs font-semibold text-gray-600 hover:bg-gray-100">取消</button>
        <button type="submit" :disabled="!initialContent" class="px-5 py-2 rounded-xl bg-brand-black hover:bg-brand-accent disabled:bg-gray-300 disabled:cursor-not-allowed text-white text-xs font-semibold transition-colors">
          {{ mode === 'edit' ? '儲存' : mode === 'reply' ? '送出回覆' : '送出留言' }}
        </button>
      </div>
    </div>
  </form>
</template>

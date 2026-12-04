<script setup lang="ts">
// 設計稿用：外觀模擬 CKEditor 5，之後換成 @ckeditor/ckeditor5-vue（圖片上傳接 /api/posts/images）
import { Heading, Bold, Italic, Link, List, ListOrdered, Quote, Table, Image, Undo2, Redo2 } from 'lucide-vue-next'
import { CONTENT_MAX_LENGTH } from '@/constants'
withDefaults(defineProps<{ content?: string; invalid?: boolean }>(), { content: '', invalid: false })
const groups = [
  [[Heading, '標題'], [Bold, '粗體'], [Italic, '斜體'], [Link, '連結']],
  [[List, '項目清單'], [ListOrdered, '編號清單'], [Quote, '引用']],
  [[Table, '表格'], [Image, '插入照片']],
  [[Undo2, '復原'], [Redo2, '重做']],
] as const
</script>

<template>
  <div :class="invalid ? 'border-brand-accent' : 'border-gray-200'" class="rounded-xl border overflow-hidden focus-within:border-brand-black">
    <div class="flex flex-wrap items-center gap-0.5 px-2 py-1.5 bg-brand-gray/70 border-b border-gray-200 text-gray-700" role="toolbar" aria-label="編輯工具">
      <template v-for="(group, gi) in groups" :key="gi">
        <span v-if="gi" class="w-px h-5 bg-gray-300 mx-1.5"></span>
        <button v-for="[icon, label] in group" :key="label" type="button" :title="label" :aria-label="label" class="w-9 h-9 rounded-lg hover:bg-white hover:shadow-sm flex items-center justify-center">
          <component :is="icon" class="w-4 h-4" />
        </button>
      </template>
    </div>
    <div contenteditable="true" data-placeholder="分享你的經驗：車況、保養紀錄、開車心得……可以插入照片。" class="post-body editor-area min-h-[320px] px-5 py-4 bg-white focus:outline-none" v-html="content"></div>
    <div class="flex justify-between gap-3 px-4 py-2.5 bg-white border-t border-gray-100 text-xs text-gray-400">
      <span class="hidden sm:inline">可插入 jpg、png、webp 照片，每張最大 5 MB</span>
      <span>{{ content.length.toLocaleString() }} / {{ CONTENT_MAX_LENGTH.toLocaleString() }}</span>
    </div>
  </div>
</template>

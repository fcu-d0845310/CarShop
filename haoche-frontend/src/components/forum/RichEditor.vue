<script setup lang="ts">
// 文章內文編輯器：CKEditor 5（GPL 授權），圖片上傳到 POST /api/posts/images
import { Ckeditor } from '@ckeditor/ckeditor5-vue'
import {
  ClassicEditor, Essentials, Paragraph, Heading, Bold, Italic, Link, List, BlockQuote,
  Table, TableToolbar, Image, ImageUpload, ImageToolbar, ImageStyle, ImageResize, SimpleUploadAdapter, Autoformat,
  type EditorConfig,
} from 'ckeditor5'
import 'ckeditor5/ckeditor5.css'
import { CONTENT_MAX_LENGTH } from '@/constants'
import { useAuthStore } from '@/stores/auth'

withDefaults(defineProps<{ invalid?: boolean }>(), { invalid: false })
// 內文 HTML，父元件用 v-model 綁定
const content = defineModel<string>({ default: '' })
const auth = useAuthStore()

const config: EditorConfig = {
  licenseKey: 'GPL',
  plugins: [Essentials, Paragraph, Heading, Bold, Italic, Link, List, BlockQuote, Table, TableToolbar, Image, ImageUpload, ImageToolbar, ImageStyle, ImageResize, SimpleUploadAdapter, Autoformat],
  toolbar: ['heading', '|', 'bold', 'italic', 'link', '|', 'bulletedList', 'numberedList', 'blockQuote', '|', 'insertTable', 'uploadImage', '|', 'undo', 'redo'],
  image: { toolbar: ['imageStyle:inline', 'imageStyle:block', 'imageStyle:side'] },
  table: { contentToolbar: ['tableColumn', 'tableRow', 'mergeTableCells'] },
  placeholder: '分享你的經驗：車況、保養紀錄、開車心得……可以插入照片。',
  // 上傳欄位名稱固定是 upload，後端回傳 { url }；上傳需要登入，帶上 token
  simpleUpload: {
    uploadUrl: '/api/posts/images',
    headers: { Authorization: `Bearer ${auth.token ?? ''}` },
  },
}
</script>

<template>
  <div :class="invalid ? 'border-brand-accent' : 'border-gray-200'" class="rich-editor rounded-xl border overflow-hidden focus-within:border-brand-black">
    <Ckeditor v-model="content" :editor="ClassicEditor" :config="config" />
    <div class="flex justify-between gap-3 px-4 py-2.5 bg-white border-t border-gray-100 text-xs text-gray-400">
      <span class="hidden sm:inline">可插入 jpg、png、webp 照片，每張最大 5 MB</span>
      <span :class="{ 'text-brand-accent': content.length > CONTENT_MAX_LENGTH }">{{ content.length.toLocaleString() }} / {{ CONTENT_MAX_LENGTH.toLocaleString() }}</span>
    </div>
  </div>
</template>

<style>
/* 與外框融合：拿掉 CKEditor 自己的邊框，設定最小高度 */
.rich-editor .ck.ck-editor__main > .ck-editor__editable { min-height: 320px; border: none; }
.rich-editor .ck.ck-toolbar { border: none; border-bottom: 1px solid #e5e7eb; background: #f7f7f8; }
.rich-editor .ck.ck-editor__editable.ck-focused { box-shadow: none; }
</style>

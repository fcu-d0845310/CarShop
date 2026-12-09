<script setup lang="ts">
import { onMounted, ref, useTemplateRef } from 'vue';
import { COMMENT_MAX_LENGTH } from '@/constants'
const props = withDefaults(defineProps<{ mode?: 'new' | 'reply' | 'edit'; replyTo?: string; initialContent?: string }>(), { mode: 'new', replyTo: undefined, initialContent: '' })
const emit = defineEmits<{ submit: [content: string]; cancel: [] }>()
const content = ref(props.initialContent);

// 回覆、編輯的輸入框展開時自動把游標放進去
const textarea = useTemplateRef<HTMLTextAreaElement>('textarea');
onMounted(() => {
  if (props.mode !== 'new') textarea.value?.focus();
});

function onSubmit(){
  const text = content.value.trim();
  if(!text) return;
  emit('submit',text);
}
</script>

<template>
  <form class="space-y-2" @submit.prevent = "onSubmit">
    <p v-if="replyTo" class="text-xs text-gray-500">回覆 <span class="font-semibold text-brand-accent">@{{ replyTo }}</span></p>
    <!-- 留言是純文字：顯示時一律用 {{ }}，不可以用 v-html -->
    <textarea ref="textarea" :rows="mode === 'new' ? 3 : 2" :maxlength="COMMENT_MAX_LENGTH" v-model="content"
      :placeholder="mode === 'reply' ? '寫下你的回覆…' : '分享你的看法…'"
      class="w-full px-4 py-3 rounded-xl bg-brand-gray/60 border border-gray-200 text-sm leading-relaxed focus:bg-white focus:outline-none focus:border-brand-black resize-y"></textarea>
    <div class="flex items-center justify-between gap-2">
      <span class="text-xs text-gray-400">{{ content.length }} / {{ COMMENT_MAX_LENGTH }}</span>
      <div class="flex items-center gap-2">
        <button v-if="mode !== 'new'" type="button" @click="emit('cancel')" class="px-4 py-2 rounded-xl text-xs font-semibold text-gray-600 hover:bg-gray-100">取消</button>
        <button type="submit"  :disabled="!content.trim()" class="px-5 py-2 rounded-xl bg-brand-black hover:bg-brand-accent disabled:bg-gray-300 disabled:cursor-not-allowed text-white text-xs font-semibold transition-colors">
          {{ mode === 'edit' ? '儲存' : mode === 'reply' ? '送出回覆' : '送出留言' }}
        </button>
      </div>
    </div>
  </form>
</template>

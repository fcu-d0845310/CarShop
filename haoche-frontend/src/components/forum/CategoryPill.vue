<script setup lang="ts">
import { CircleHelp, NotebookPen, MessagesSquare, Wrench } from 'lucide-vue-next'
import type { PostCategory } from '@/types'
import { CATEGORY_LABEL } from '@/constants'
defineProps<{ category: PostCategory }>()
const icons = { Question: CircleHelp, Review: NotebookPen, Discussion: MessagesSquare, Maintenance: Wrench }
</script>

<template>
  <span class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full bg-brand-gray text-brand-accent text-xs font-semibold whitespace-nowrap">
    <component :is="icons[category]" class="w-3 h-3" />{{ CATEGORY_LABEL[category] }}
  </span>
</template>

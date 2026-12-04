<script setup lang="ts">
import type { PostListItem } from '@/types'
import CategoryPill from './CategoryPill.vue'
import { formatDate } from '@/utils/format'
defineProps<{ post: PostListItem }>()
</script>

<template>
  <RouterLink :to="`/forum/${post.id}`" class="group grid grid-cols-[1fr_auto] sm:grid-cols-[88px_1frok_72px] gap-x-4 gap-y-2 items-center px-5 sm:px-6 py-5 hover:bg-brand-gray/60 transition-colors">
    <div class="col-span-2 sm:col-span-1"><CategoryPill :category="post.category" /></div>
    <div class="min-w-0">
      <h3 class="text-base sm:text-[17px] font-semibold group-hover:text-brand-accent transition-colors leading-snug">{{ post.title }}</h3>
      <p class="flex flex-wrap items-center gap-x-2 gap-y-1 mt-1.5 text-xs text-gray-500">
        <template v-if="post.carName"><span class="text-gray-700 font-medium">{{ post.carName }}</span><span>·</span></template>
        <span>{{ post.authorName }}</span><span>·</span><span>{{ formatDate(post.createdAt) }}</span>
      </p>
    </div>
    <div class="text-right">
      <p :class="post.commentCount ? 'text-brand-black' : 'text-gray-300'" class="text-2xl font-light">{{ post.commentCount }}</p>
      <p class="text-[11px] text-gray-400">留言</p>
    </div>
  </RouterLink>
</template>

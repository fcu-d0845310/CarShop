<script setup lang="ts">
import { PenSquare, Pencil, Trash2, CarFront, NotebookPen } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import EmptyState from '@/components/common/EmptyState.vue'
import CategoryPill from '@/components/forum/CategoryPill.vue'
import { myPosts } from '@/mock'
import { formatDateTime } from '@/utils/format'
// 之後：GET /api/me/posts（後端需新增，依 JWT 的 sub 查自己的文章）
</script>

<template>
  <SectionCard title="我的文章" description="你在車主論壇發表的文章，可以在這裡查看、編輯或刪除。">
    <template #action>
      <RouterLink to="/forum/new" class="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold self-start"><PenSquare class="w-4 h-4" />發表文章</RouterLink>
    </template>
    <div v-if="myPosts.length" class="divide-y divide-gray-100">
      <div v-for="p in myPosts" :key="p.id" class="py-5 first:pt-0 last:pb-0 grid grid-cols-1 md:grid-cols-12 gap-3 md:gap-4 items-center">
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
          <button type="button" class="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-xl border border-gray-200 hover:border-brand-accent hover:text-brand-accent text-xs font-semibold text-gray-600"><Trash2 class="w-3.5 h-3.5" />刪除</button>
        </div>
      </div>
    </div>
    <EmptyState v-else :icon="NotebookPen" title="還沒有發表過文章" description="分享你的用車心得或提出問題，車主們會一起幫你解答。">
      <RouterLink to="/forum/new" class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold"><PenSquare class="w-4 h-4" />發表文章</RouterLink>
    </EmptyState>
  </SectionCard>
</template>

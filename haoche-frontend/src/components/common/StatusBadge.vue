<script setup lang="ts">
import type { CarStatus } from '@/types'
import { CAR_STATUS } from '@/constants'
// 車輛狀態；status 不給時顯示「審核中」（預約、議價、賣車申請第一版都停在 Pending）
defineProps<{ status?: CarStatus }>()
</script>

<template>
  <span v-if="status" :class="CAR_STATUS[status].cls" class="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full border text-[11px] font-semibold whitespace-nowrap">
    <span :class="CAR_STATUS[status].dot" class="w-1.5 h-1.5 rounded-full"></span>{{ CAR_STATUS[status].label }}
  </span>
  <span v-else class="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full border text-[11px] font-semibold whitespace-nowrap bg-amber-50 text-amber-700 border-amber-100">
    <span class="w-1.5 h-1.5 rounded-full bg-amber-400"></span>審核中
  </span>
</template>

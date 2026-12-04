<script setup lang="ts">
withDefaults(defineProps<{ dark?: boolean; small?: boolean; subtitle?: boolean }>(), { dark: false, small: false, subtitle: false })
</script>

<template>
  <span class="flex items-center gap-3">
    <span class="flex items-center -space-x-1.5">
      <span :class="[small ? 'w-4 h-4' : 'w-5 h-5', dark ? 'border-white' : 'border-brand-black']" class="rounded-full border-2"></span>
      <span :class="[small ? 'w-4 h-4' : 'w-5 h-5', dark ? 'border-white' : 'border-brand-black']" class="rounded-full border-2"></span>
      <span :class="small ? 'w-4 h-4' : 'w-5 h-5'" class="rounded-full border-2 border-brand-accent"></span>
    </span>
    <span class="flex flex-col">
      <span :class="[dark ? 'text-white' : 'text-brand-black', small ? 'text-base' : 'text-lg']" class="font-bold tracking-[0.3em] leading-none">好車行</span>
      <span v-if="subtitle" class="text-gray-400 text-[10px] tracking-[0.25em] mt-1">嚴選二手車平台</span>
    </span>
  </span>
</template>

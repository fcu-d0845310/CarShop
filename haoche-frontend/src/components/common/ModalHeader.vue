<script setup lang="ts">
defineProps<{ kicker: string; title: string; description?: string }>()
</script>

<template>
  <div class="mb-7 pr-10">
    <span class="inline-block px-3 py-1 rounded-full bg-brand-gray text-brand-accent text-[11px] font-bold tracking-widest uppercase mb-2">{{ kicker }}</span>
    <h3 class="text-2xl font-bold text-brand-black">{{ title }}</h3>
    <p v-if="description" class="text-sm text-gray-500 mt-1.5">{{ description }}</p>
  </div>
</template>

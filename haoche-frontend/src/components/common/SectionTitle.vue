<script setup lang="ts">
defineProps<{ title: string; description?: string }>()
</script>

<template>
  <div>
    <div class="flex items-center gap-2.5">
      <span class="w-1.5 h-6 rounded-full bg-brand-accent"></span>
      <h2 class="text-xl font-bold text-brand-black">{{ title }}</h2>
      <slot name="badge" />
    </div>
    <p v-if="description" class="text-sm text-gray-500 mt-2">{{ description }}</p>
  </div>
</template>

<script setup lang="ts">
import type { Component } from 'vue'
defineProps<{ icon: Component; title: string; description: string }>()
</script>

<template>
  <div class="text-center py-14">
    <div class="w-16 h-16 rounded-full bg-brand-gray text-gray-400 flex items-center justify-center mx-auto mb-4">
      <component :is="icon" class="w-8 h-8" />
    </div>
    <h3 class="text-lg font-bold text-brand-black">{{ title }}</h3>
    <p class="text-sm text-gray-500 mt-1.5 mb-6 max-w-md mx-auto">{{ description }}</p>
    <div class="flex flex-wrap justify-center gap-3"><slot /></div>
  </div>
</template>

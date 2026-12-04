<script setup lang="ts">
import SectionTitle from './SectionTitle.vue'
defineProps<{ title: string; description?: string }>()
</script>

<template>
  <section class="bg-white rounded-2xl p-6 sm:p-8 shadow-sm border border-gray-100">
    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-3 pb-5 mb-6 border-b border-gray-100">
      <SectionTitle :title="title" :description="description"><template #badge><slot name="badge" /></template></SectionTitle>
      <slot name="action" />
    </div>
    <slot />
  </section>
</template>

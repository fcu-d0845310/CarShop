<script setup lang="ts">
import { AlertCircle } from 'lucide-vue-next'
</script>

<template>
  <div class="flex items-start gap-2 p-3 rounded-xl bg-red-50 border border-red-100 text-sm text-red-800" role="alert">
    <AlertCircle class="w-4 h-4 text-brand-accent shrink-0 mt-0.5" /><span><slot /></span>
  </div>
</template>

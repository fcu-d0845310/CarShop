<script setup lang="ts">
import { AlertTriangle } from 'lucide-vue-next'
defineProps<{ open: boolean; title: string; confirmText: string }>()
const emit = defineEmits<{ cancel: []; confirm: [] }>()
</script>

<template>
  <Teleport to="body">
    <div v-if="open" class="fixed inset-0 z-[110] flex items-center justify-center p-4 bg-black/60 backdrop-blur-sm">
      <div class="bg-white rounded-2xl max-w-md w-full p-7 shadow-2xl" role="alertdialog" aria-modal="true">
        <div class="w-12 h-12 rounded-full bg-red-50 text-brand-accent flex items-center justify-center mb-4"><AlertTriangle class="w-6 h-6" /></div>
        <h3 class="text-xl font-bold text-brand-black">{{ title }}</h3>
        <p class="text-sm text-gray-500 mt-2 leading-relaxed"><slot /></p>
        <div class="grid grid-cols-2 gap-3 mt-7">
          <button type="button" @click="emit('cancel')" class="py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold">取消</button>
          <button type="button" @click="emit('confirm')" class="py-3 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-bold">{{ confirmText }}</button>
        </div>
      </div>
    </div>
  </Teleport>
</template>

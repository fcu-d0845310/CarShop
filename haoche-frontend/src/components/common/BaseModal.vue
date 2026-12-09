<script setup lang="ts">
import { X } from 'lucide-vue-next'
withDefaults(defineProps<{ open: boolean; width?: string }>(), { width: 'max-w-xl' })
const emit = defineEmits<{close: []}>()
</script>

<template>
  <Teleport to="body">
    <div v-if="open" class="fixed inset-0 z-[100] flex items-center justify-center p-4 bg-black/75 backdrop-blur-sm">
      <div :class="width" class="bg-white rounded-2xl w-full max-h-[92vh] overflow-y-auto shadow-2xl relative" role="dialog" aria-modal="true">
        <button  @click="emit('close')" type="button" aria-label="關閉視窗" class="sticky top-4 float-right mr-4 mt-4 z-10 w-10 h-10 rounded-full bg-black/75 text-white hover:bg-black flex items-center justify-center">
          <X class="w-5 h-5" />
        </button>
        <div class="clear-both p-6 sm:p-10 -mt-14"><slot /></div>
      </div>
    </div>
  </Teleport>
</template>

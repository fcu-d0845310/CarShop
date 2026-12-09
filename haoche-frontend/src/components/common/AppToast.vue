<script setup lang="ts">
import { useToastStore } from '@/stores/toast'
const toast = useToastStore()
</script>

<template>
  <Teleport to="body">
    <Transition enter-from-class="opacity-0 translate-y-2" leave-to-class="opacity-0 translate-y-2" enter-active-class="transition duration-200" leave-active-class="transition duration-200">
      <div v-if="toast.message" role="status" class="fixed bottom-6 left-1/2 -translate-x-1/2 z-[120] px-5 py-3 rounded-xl bg-brand-black text-white text-sm font-semibold shadow-2xl">
        {{ toast.message }}
      </div>
    </Transition>
  </Teleport>
</template>

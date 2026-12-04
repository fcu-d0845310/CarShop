<script setup lang="ts">
// reCAPTCHA v2 的位置示意；之後換成真正的 reCAPTCHA 元件
defineProps<{ error?: string }>()
</script>

<template>
  <div>
    <label :class="error ? 'border-brand-accent' : 'border-gray-200'" class="flex items-center justify-between gap-3 px-4 py-3 rounded-xl border bg-brand-gray/60 cursor-pointer">
      <span class="flex items-center gap-3 text-sm text-gray-700"><input type="checkbox" class="brand-checkbox w-5 h-5 rounded" />我不是機器人</span>
      <span class="text-[10px] text-gray-400 leading-tight text-right">reCAPTCHA<br />隱私權 · 條款</span>
    </label>
    <p v-if="error" class="form-error">{{ error }}</p>
  </div>
</template>

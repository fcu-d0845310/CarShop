<script setup lang="ts">
// 一組可切換的按鈕（單選），再按一次已選的按鈕就取消；用 v-model 綁定選中的值
defineProps<{ options: { value: string; label: string }[]; cols?: string }>()
const model = defineModel<string>({ default: '' })

function pick(value: string) {
  model.value = model.value === value ? '' : value
}
</script>

<template>
  <div :class="cols ?? 'grid-cols-2'" class="grid gap-2">
    <button v-for="o in options" :key="o.value" type="button" @click="pick(o.value)" :aria-pressed="model === o.value"
      :class="model === o.value ? 'bg-brand-black text-white' : 'bg-brand-gray text-gray-700 hover:bg-gray-200'"
      class="px-3 py-2 rounded-xl text-xs font-medium">{{ o.label }}</button>
  </div>
</template>

<script setup lang="ts">
// 設計稿用的深色地圖示意圖；之後換成 Google 地圖嵌入（iframe）
const props = withDefaults(defineProps<{ seed?: number }>(), { seed: 7 })
let r = props.seed
const rnd = () => (r = (r * 9301 + 49297) % 233280) / 233280
const lines = Array.from({ length: 14 }, (_, i) => {
  if (i < 7) { const y = rnd() * 240; return `M-10 ${y} L410 ${y + (rnd() - 0.5) * 70}` }
  const x = rnd() * 400
  return `M${x} -10 L${x + (rnd() - 0.5) * 70} 250`
})
const park = { x: 40 + rnd() * 220, y: 30 + rnd() * 90 }
const roadA = `M-10 ${70 + rnd() * 50} C 120 90, 260 50, 410 ${100 + rnd() * 40}`
const roadB = `M${120 + rnd() * 160} -10 C 200 100, 160 170, ${150 + rnd() * 120} 250`
</script>

<template>
  <div class="relative overflow-hidden">
    <svg viewBox="0 0 400 240" preserveAspectRatio="xMidYMid slice" class="absolute inset-0 w-full h-full" aria-hidden="true">
      <rect width="400" height="240" fill="#232428" />
      <rect :x="park.x" :y="park.y" width="70" height="46" rx="6" fill="#26302a" />
      <path v-for="(d, i) in lines" :key="i" :d="d" stroke="#2d2e33" stroke-width="4" />
      <path :d="roadA" stroke="#3a3b41" stroke-width="9" fill="none" />
      <path :d="roadB" stroke="#3a3b41" stroke-width="7" fill="none" />
    </svg>
    <span class="absolute left-1/2 top-1/2 w-6 h-6 -translate-x-1/2 -translate-y-full -rotate-45 rounded-[50%_50%_50%_0] bg-white shadow-lg">
      <span class="absolute inset-[7px] rounded-full bg-brand-black"></span>
    </span>
    <span class="absolute left-3 bottom-3 text-[10px] px-2 py-0.5 rounded bg-black/60 text-gray-400">Google 地圖</span>
  </div>
</template>

<script setup lang="ts">
import { ChevronDown, ImagePlus, X } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import { photo } from '@/mock'
// 之後：POST /api/trade-ins（multipart/form-data，含照片）。照片 jpg／png／webp、每張 5 MB
const years = Array.from({ length: 22 }, (_, i) => 2026 - i)
const previews = [photo(5, 300), photo(6, 300), photo(7, 300)]
</script>

<template>
  <SectionCard title="新增賣車申請" description="照片可上傳 jpg、png、webp，每張最大 5 MB。">
    <form class="space-y-5" novalidate @submit.prevent>
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-5">
        <div><label for="ti-brand" class="form-label">品牌 <span class="text-brand-accent">*</span></label><input id="ti-brand" type="text" maxlength="50" placeholder="例如：Toyota" class="form-input" /></div>
        <div><label for="ti-model" class="form-label">型號 <span class="text-brand-accent">*</span></label><input id="ti-model" type="text" maxlength="50" placeholder="例如：Yaris 1.5" class="form-input" /></div>
        <div>
          <label for="ti-year" class="form-label">出廠年份 <span class="text-brand-accent">*</span></label>
          <div class="relative"><select id="ti-year" class="form-input appearance-none pr-10 cursor-pointer"><option value="">請選擇</option><option v-for="y in years" :key="y">{{ y }}</option></select><ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" /></div>
        </div>
        <div><label for="ti-mileage" class="form-label">行駛里程（公里） <span class="text-brand-accent">*</span></label><input id="ti-mileage" type="number" min="0" placeholder="例如：88000" class="form-input" /></div>
      </div>
      <div><label for="ti-price" class="form-label">期望價格（元） <span class="text-brand-accent">*</span></label><input id="ti-price" type="number" min="1" step="1000" placeholder="例如：280000" class="form-input" /></div>
      <div>
        <p class="form-label">車輛照片 <span class="text-brand-accent">*</span></p>
        <div class="grid grid-cols-3 sm:grid-cols-5 gap-3">
          <div v-for="u in previews" :key="u" class="relative aspect-square rounded-xl overflow-hidden bg-gray-100 border border-gray-200">
            <img :src="u" alt="" class="w-full h-full object-cover" />
            <button type="button" aria-label="移除照片" class="absolute top-1.5 right-1.5 w-6 h-6 rounded-full bg-black/70 text-white flex items-center justify-center"><X class="w-3.5 h-3.5" /></button>
          </div>
          <label class="aspect-square rounded-xl border-2 border-dashed border-gray-300 hover:border-brand-black flex flex-col items-center justify-center gap-1.5 text-gray-500 hover:text-brand-black cursor-pointer transition-colors">
            <ImagePlus class="w-6 h-6" /><span class="text-xs font-semibold">加入照片</span>
            <input type="file" accept=".jpg,.jpeg,.png,.webp" multiple class="sr-only" />
          </label>
        </div>
        <p class="form-hint">建議拍外觀四個角度、內裝與儀表板（里程）。</p>
      </div>
      <div class="grid grid-cols-2 sm:flex sm:justify-end gap-3 pt-5 border-t border-gray-100">
        <RouterLink to="/member/trade-ins" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold text-center">取消</RouterLink>
        <button type="submit" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-bold shadow-sm">送出申請</button>
      </div>
    </form>
  </SectionCard>
</template>

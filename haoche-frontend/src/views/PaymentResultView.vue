<script setup lang="ts">
import { computed } from 'vue'
import { CircleCheck, CircleX, Loader } from 'lucide-vue-next'
import { carById, me, orders } from '@/mock'
import { carTitle, formatDateTime, formatPrice } from '@/utils/format'
import { usePreview } from '@/composables/usePreview'

// 綠界付款後導回的頁面。之後改成用網址上的訂單編號呼叫 GET /api/orders/{orderNo}
// 版面預覽：?state=pending 付款確認中、?state=failed 付款失敗
const { state } = usePreview()
const order = orders[1]
const car = carById(order.carId)
const result = computed(() => (state.value === 'pending' ? 'pending' : state.value === 'failed' ? 'failed' : 'paid'))
const view = computed(() => ({
  paid: { icon: CircleCheck, cls: 'bg-emerald-50 text-emerald-600', title: '付款成功', desc: `車輛已為你保留，付款確認信已寄到 ${me.email}。` },
  pending: { icon: Loader, cls: 'bg-amber-50 text-amber-600', title: '付款確認中', desc: '我們正在等待綠界的付款結果，請稍候重新整理。' },
  failed: { icon: CircleX, cls: 'bg-red-50 text-brand-accent', title: '付款沒有完成', desc: '這筆訂單已取消，車輛已重新上架。' },
}[result.value]))
</script>

<template>
  <main class="pt-20 min-h-screen">
    <div class="max-w-xl mx-auto px-4 py-12 sm:py-20">
      <div class="bg-white rounded-2xl p-8 sm:p-10 shadow-sm border border-gray-100 text-center">
        <div :class="view.cls" class="w-16 h-16 rounded-full flex items-center justify-center mx-auto mb-5"><component :is="view.icon" class="w-9 h-9" /></div>
        <h1 class="text-2xl sm:text-3xl font-bold">{{ view.title }}</h1>
        <p class="text-sm text-gray-500 mt-2">{{ view.desc }}</p>
        <dl class="mt-8 rounded-2xl border border-gray-200 divide-y divide-gray-100 text-sm text-left">
          <div class="flex justify-between gap-4 px-5 py-3.5"><dt class="text-gray-500">訂單編號</dt><dd class="font-mono font-semibold">{{ order.orderNo }}</dd></div>
          <div class="flex justify-between gap-4 px-5 py-3.5"><dt class="text-gray-500">車輛</dt><dd class="font-semibold text-right">{{ carTitle(car) }}</dd></div>
          <div class="flex justify-between gap-4 px-5 py-3.5"><dt class="text-gray-500">訂金</dt><dd class="font-semibold">{{ formatPrice(order.depositAmount) }}</dd></div>
          <template v-if="result === 'paid'">
            <div class="flex justify-between gap-4 px-5 py-3.5"><dt class="text-gray-500">付款方式</dt><dd class="font-semibold">{{ order.paymentMethod }}</dd></div>
            <div class="flex justify-between gap-4 px-5 py-3.5"><dt class="text-gray-500">付款時間</dt><dd class="font-semibold">{{ formatDateTime(order.paidAt) }}</dd></div>
          </template>
        </dl>
        <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 mt-8">
          <RouterLink to="/member/orders" class="py-3.5 rounded-xl bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold transition-colors">查看我的訂單</RouterLink>
          <RouterLink to="/cars" class="py-3.5 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold">繼續逛車</RouterLink>
        </div>
      </div>
    </div>
  </main>
</template>

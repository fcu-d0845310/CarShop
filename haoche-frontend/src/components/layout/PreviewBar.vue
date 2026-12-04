<script setup lang="ts">
// 只在單一 HTML 預覽檔出現：切換頁面與狀態。正式專案不會顯示。
import { useRoute } from 'vue-router'

const route = useRoute()
const groups: [string, [string, string][]][] = [
  ['頁面', [['首頁', '/'], ['車輛列表', '/cars'], ['車輛詳情', '/cars/2'], ['已保留的車', '/cars/8'], ['論壇', '/forum'], ['文章', '/forum/128'], ['發文', '/forum/new'], ['編輯文章', '/forum/126/edit'], ['付款結果', '/payment/result'], ['404', '/abc']]],
  ['會員', [['個人資料', '/member/profile'], ['編輯資料', '/member/profile?state=edit'], ['收藏', '/member/favorites'], ['預約', '/member/reservations'], ['議價', '/member/offers'], ['賣車申請', '/member/trade-ins'], ['新增賣車', '/member/trade-ins/new'], ['訂單', '/member/orders'], ['我的文章', '/member/posts']]],
  ['彈窗', [['登入', '/?guest=1&modal=login'], ['登入錯誤', '/?guest=1&modal=login&state=error'], ['註冊', '/?guest=1&modal=register'], ['註冊錯誤', '/?guest=1&modal=register&state=error'], ['Google 補填', '/?guest=1&modal=complete'], ['預約', '/cars/2?modal=booking'], ['預約選車', '/?modal=booking-pick'], ['議價', '/cars/1?modal=offer'], ['付訂', '/cars/1?modal=deposit']]],
  ['狀態', [['未登入', '/?guest=1'], ['會員選單', '/?state=menu'], ['手機選單', '/?state=mobilemenu'], ['列表篩選', '/cars?state=filter'], ['沒有車', '/cars?state=empty'], ['論壇篩選', '/forum?state=filter'], ['沒有文章', '/forum?state=empty'], ['回覆留言', '/forum/128?state=reply'], ['編輯留言', '/forum/128?state=edit'], ['刪除留言', '/forum/128?state=delete'], ['自己的文章', '/forum/126'], ['刪除文章', '/forum/126?state=deletepost'], ['訪客看文章', '/forum/128?guest=1'], ['發文錯誤', '/forum/new?state=error'], ['離開確認', '/forum/new?state=leave']]],
]
</script>

<template>
  <div class="fixed bottom-0 left-0 right-0 z-[200] max-h-[40vh] overflow-y-auto bg-[#222]/95 backdrop-blur text-xs px-4 py-2 space-y-1.5 shadow-2xl">
    <div v-for="[title, links] in groups" :key="title" class="flex flex-wrap items-center gap-1.5">
      <span class="w-10 text-gray-400">{{ title }}</span>
      <RouterLink
        v-for="[label, to] in links"
        :key="to"
        :to="to"
        :class="route.fullPath === to ? 'bg-white text-[#222] border-white' : 'text-gray-300 border-gray-600 hover:border-gray-300'"
        class="px-2.5 py-1 rounded border"
      >
        {{ label }}
      </RouterLink>
    </div>
  </div>
</template>

import { createRouter, createWebHashHistory, createWebHistory, type RouteRecordRaw } from 'vue-router'
import HomeView from '@/views/HomeView.vue'

const routes: RouteRecordRaw[] = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/cars', name: 'cars', component: () => import('@/views/CarListView.vue') },
  { path: '/cars/:id', name: 'car-detail', component: () => import('@/views/CarDetailView.vue'), props: true },
  { path: '/forum', name: 'forum', component: () => import('@/views/forum/ForumListView.vue') },
  { path: '/forum/new', name: 'post-new', component: () => import('@/views/forum/PostFormView.vue') },
  { path: '/forum/:id/edit', name: 'post-edit', component: () => import('@/views/forum/PostFormView.vue'), props: true },
  { path: '/forum/:id', name: 'post-detail', component: () => import('@/views/forum/PostDetailView.vue'), props: true },
  {
    path: '/member',
    component: () => import('@/views/member/MemberLayout.vue'),
    meta: { requiresAuth: true }, // 之後：未登入時開啟登入彈窗
    children: [
      { path: '', redirect: { name: 'member-profile' } },
      { path: 'profile', name: 'member-profile', component: () => import('@/views/member/ProfileView.vue'), meta: { title: '個人資料' } },
      { path: 'favorites', name: 'member-favorites', component: () => import('@/views/member/FavoritesView.vue'), meta: { title: '我的收藏' } },
      { path: 'reservations', name: 'member-reservations', component: () => import('@/views/member/ReservationsView.vue'), meta: { title: '預約賞車' } },
      { path: 'offers', name: 'member-offers', component: () => import('@/views/member/OffersView.vue'), meta: { title: '議價紀錄' } },
      { path: 'trade-ins', name: 'member-tradeins', component: () => import('@/views/member/TradeInsView.vue'), meta: { title: '賣車申請' } },
      { path: 'trade-ins/new', name: 'member-tradein-new', component: () => import('@/views/member/TradeInFormView.vue'), meta: { title: '賣車申請' } },
      { path: 'orders', name: 'member-orders', component: () => import('@/views/member/OrdersView.vue'), meta: { title: '我的訂單' } },
      { path: 'posts', name: 'member-posts', component: () => import('@/views/member/MyPostsView.vue'), meta: { title: '我的文章' } },
    ],
  },
  { path: '/payment/result', name: 'payment-result', component: () => import('@/views/PaymentResultView.vue') },
  { path: '/:pathMatch(.*)*', name: 'not-found', component: () => import('@/views/NotFoundView.vue') },
]

export default createRouter({
  // standalone（單一 HTML 預覽檔）用 hash 模式，直接開檔案也能切換頁面
  history: import.meta.env.MODE === 'standalone' ? createWebHashHistory() : createWebHistory(),
  routes,
  scrollBehavior: (to) => (to.hash ? { el: to.hash, behavior: 'smooth' } : { top: 0 }),
})

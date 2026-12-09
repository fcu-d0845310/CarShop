import { createRouter, createWebHashHistory, createWebHistory, type RouteRecordRaw } from 'vue-router'
import HomeView from '@/views/HomeView.vue'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'

const routes: RouteRecordRaw[] = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/cars', name: 'cars', component: () => import('@/views/CarListView.vue') },
  { path: '/cars/:id', name: 'car-detail', component: () => import('@/views/CarDetailView.vue'), props: true },
  { path: '/forum', name: 'forum', component: () => import('@/views/forum/ForumListView.vue') },
  { path: '/forum/new', name: 'post-new', component: () => import('@/views/forum/PostFormView.vue'), meta: { requiresAuth: true } },
  { path: '/forum/:id/edit', name: 'post-edit', component: () => import('@/views/forum/PostFormView.vue'), props: true, meta: { requiresAuth: true } },
  { path: '/forum/:id', name: 'post-detail', component: () => import('@/views/forum/PostDetailView.vue'), props: true },
  {
    path: '/member',
    component: () => import('@/views/member/MemberLayout.vue'),
    meta: { requiresAuth: true },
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

const router = createRouter({
  // standalone（單一 HTML 預覽檔）用 hash 模式，直接開檔案也能切換頁面
  history: import.meta.env.MODE === 'standalone' ? createWebHashHistory() : createWebHistory(),
  routes,
  scrollBehavior: (to) => (to.hash ? { el: to.hash, behavior: 'smooth' } : { top: 0 }),
})

// 路由守衛：需要登入的頁面（meta.requiresAuth，子路由會繼承父路由）未登入時導回首頁並開啟登入彈窗
router.beforeEach((to) => {
  const needLogin = to.matched.some((r) => r.meta.requiresAuth)
  if (needLogin && !useAuthStore().isLoggedIn) {
    useModalStore().open('login')
    return { name: 'home' }
  }
})

export default router

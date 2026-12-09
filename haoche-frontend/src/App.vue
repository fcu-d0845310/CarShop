<script setup lang="ts">
import AppHeader from '@/components/layout/AppHeader.vue'
import AppFooter from '@/components/layout/AppFooter.vue'
import PreviewBar from '@/components/layout/PreviewBar.vue'
import ModalHost from '@/components/modals/ModalHost.vue'
import AppToast from '@/components/common/AppToast.vue'
import { onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from './stores/auth'
const isStandalone = import.meta.env.MODE === 'standalone'

const auth = useAuthStore()

const route = useRoute()
const router = useRouter()

onMounted(() => {
  if(auth.token){
    auth.loadMe()
  }
})

// 在需要登入的頁面登出（或 token 失效）時回到首頁
watch(() => auth.isLoggedIn, (loggedIn) => {
  if (!loggedIn && route.matched.some((r) => r.meta.requiresAuth)) {
    router.push({ name: 'home' })
  }
})
</script>

<template>
  <PreviewBar v-if="isStandalone" />
  <AppHeader />
  <RouterView />
  <AppFooter />
  <ModalHost />
  <AppToast />
</template>

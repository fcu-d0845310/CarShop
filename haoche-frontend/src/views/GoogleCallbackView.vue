<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { CircleX, Loader } from 'lucide-vue-next'
import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'
import { getErrorMessage } from '@/api/errors'

// Google 登入後導回的頁面：把網址上的 code、state 交給後端換 token
const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const modal = useModalStore()

const errorMessage = ref("")

// 只接受站內路徑，避免被導向其他網站
function takeReturnPath(): string {
  const path = sessionStorage.getItem("googleReturnTo")
  sessionStorage.removeItem("googleReturnTo")
  return path && path.startsWith("/") && !path.startsWith("//") ? path : "/"
}

onMounted(async () => {
  const code = route.query.code
  const state = route.query.state

  // 使用者在 Google 按取消時會帶 error
  if (route.query.error) {
    errorMessage.value = "已取消 Google 登入"
    return
  }
  if (typeof code !== "string" || typeof state !== "string") {
    errorMessage.value = "登入資訊不完整，請重新登入"
    return
  }

  try {
    await auth.googleLogin(code, state)
    // 未補填資料時，補填彈窗會自動開啟
    router.replace(takeReturnPath())
  } catch (e) {
    errorMessage.value = getErrorMessage(e)
  }
})

function retry() {
  router.replace({ name: 'home' })
  modal.open('login')
}
</script>

<template>
  <main class="pt-20 min-h-screen">
    <div class="max-w-xl mx-auto px-4 py-12 sm:py-20">
      <div class="bg-white rounded-2xl p-8 sm:p-10 shadow-sm border border-gray-100 text-center">
        <template v-if="!errorMessage">
          <div class="w-16 h-16 rounded-full bg-brand-gray text-gray-500 flex items-center justify-center mx-auto mb-5"><Loader class="w-9 h-9 animate-spin" /></div>
          <h1 class="text-2xl sm:text-3xl font-bold">Google 登入中</h1>
          <p class="text-sm text-gray-500 mt-2">正在確認你的 Google 帳號，請稍候。</p>
        </template>
        <template v-else>
          <div class="w-16 h-16 rounded-full bg-red-50 text-brand-accent flex items-center justify-center mx-auto mb-5"><CircleX class="w-9 h-9" /></div>
          <h1 class="text-2xl sm:text-3xl font-bold">登入沒有完成</h1>
          <p class="text-sm text-gray-500 mt-2">{{ errorMessage }}</p>
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3 mt-8">
            <button type="button" @click="retry" class="py-3.5 rounded-xl bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold transition-colors">重新登入</button>
            <RouterLink to="/" class="py-3.5 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold">回到首頁</RouterLink>
          </div>
        </template>
      </div>
    </div>
  </main>
</template>

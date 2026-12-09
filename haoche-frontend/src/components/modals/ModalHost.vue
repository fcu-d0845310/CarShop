<script setup lang="ts">
// 所有彈窗集中在這裡，開關由 modal store 控制；Google 補填資料（後端未完成）仍用版面預覽 ?modal=complete
import AuthModal from './AuthModal.vue'
import CompleteProfileModal from './CompleteProfileModal.vue'
import BookingModal from './BookingModal.vue'
import OfferModal from './OfferModal.vue'
import DepositModal from './DepositModal.vue'
import { usePreview } from '@/composables/usePreview'
import { useModalStore } from '@/stores/modal'

const modalStore = useModalStore()
const { modal } = usePreview()
</script>

<template>
  <AuthModal
    :open="modalStore.current === 'login' || modalStore.current === 'register'"
    :tab="modalStore.current === 'register' ? 'register' : 'login'"
  />
  <CompleteProfileModal :open="modal === 'complete'" />
  <BookingModal :open="modalStore.current === 'booking'" />
  <!-- 議價、付訂一定要有車輛；v-if 讓 car 不是 null 時才建立元件 -->
  <OfferModal v-if="modalStore.car" :open="modalStore.current === 'offer'" :car="modalStore.car" />
  <DepositModal v-if="modalStore.car" :open="modalStore.current === 'deposit'" :car="modalStore.car" />
</template>

<script setup lang="ts">
// 版面預覽：依網址 ?modal= 顯示對應的彈窗。接上互動後改成由 store 控制開關
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AuthModal from './AuthModal.vue'
import CompleteProfileModal from './CompleteProfileModal.vue'
import BookingModal from './BookingModal.vue'
import OfferModal from './OfferModal.vue'
import DepositModal from './DepositModal.vue'
import { usePreview } from '@/composables/usePreview'
import { carById } from '@/mock'

const route = useRoute()
const { modal, state } = usePreview()
const car = computed(() => carById(Number(route.params.id) || 1))
const showErrors = computed(() => state.value === 'error')
</script>

<template>
  <AuthModal :open="modal === 'login' || modal === 'register'" :tab="modal === 'register' ? 'register' : 'login'" :show-errors="showErrors" />
  <CompleteProfileModal :open="modal === 'complete'" />
  <BookingModal :open="modal === 'booking' || modal === 'booking-pick'" :car="modal === 'booking' ? car : null" :show-errors="showErrors" />
  <OfferModal :open="modal === 'offer'" :car="car" :show-errors="showErrors" />
  <DepositModal :open="modal === 'deposit'" :car="car" />
</template>

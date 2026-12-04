<script setup lang="ts">
import AppHeader from '@/components/layout/AppHeader.vue'
import AppFooter from '@/components/layout/AppFooter.vue'
import PreviewBar from '@/components/layout/PreviewBar.vue'
import ModalHost from '@/components/modals/ModalHost.vue'

const isStandalone = import.meta.env.MODE === 'standalone'
</script>

<template>
  <PreviewBar v-if="isStandalone" />
  <AppHeader />
  <RouterView />
  <AppFooter />
  <ModalHost />
</template>

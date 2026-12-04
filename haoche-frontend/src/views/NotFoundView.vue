<template>
  <main class="pt-20 min-h-screen">
    <div class="max-w-xl mx-auto px-4 py-24 text-center">
      <p class="text-7xl font-bold text-gray-200 tracking-tight">404</p>
      <h1 class="text-2xl font-bold mt-4">找不到這個頁面</h1>
      <p class="text-gray-500 mt-2">網址可能有誤，或頁面已經移除。</p>
      <div class="flex justify-center gap-3 mt-8">
        <RouterLink to="/" class="px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold transition-colors">回到首頁</RouterLink>
        <RouterLink to="/cars" class="px-6 py-3 rounded-full bg-white border border-gray-300 hover:bg-brand-gray text-sm font-semibold">看車輛</RouterLink>
      </div>
    </div>
  </main>
</template>

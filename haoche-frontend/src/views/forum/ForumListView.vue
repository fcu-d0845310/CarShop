<script setup lang="ts">
import { computed, ref, onMounted, watch } from "vue";
import { useRoute, useRouter } from "vue-router";
import {
  Search,
  ChevronDown,
  X,
  PenSquare,
  MessageSquareDashed,
  RotateCcw,
} from "lucide-vue-next"; //圖示
import PostRow from "@/components/forum/PostRow.vue";
import AppPagination from "@/components/common/AppPagination.vue";
import EmptyState from "@/components/common/EmptyState.vue";
import { CATEGORY_LABEL } from "@/constants";
import { getPosts,getBrands } from "@/api/posts";
import type { PostCategory, PostListItem } from "@/types";
const route = useRoute();
const router = useRouter();
const keyword = computed({
  get: () => queryString("keyword"),
  set: (v) => updateQuery({keyword: v, page: undefined}),
});
const category = computed({
  get: () => queryString("category"),
  set: (v) => updateQuery({ category: v, page: undefined }),
});
const brand = computed({
  get: () => queryString("brand"),
  set: (v) => updateQuery({brand: v, page: undefined}),
});
const sort = computed({
  get: () => queryString("sort") || "newest",
  set: (v) => updateQuery({sort: v, page: undefined}),
});
const posts = ref<PostListItem[]>([]);
const brands = ref<string[]>([]);
const totalCount = ref(0);
const loading = ref(false);
const page = computed(() => {return Number(queryString("page")) || 1});
const pageSize = 20;//常數
const totalPages = computed(() => {return Math.ceil(totalCount.value / pageSize)})
function changePage(n: number){
  updateQuery({page: n})
}
async function loadPosts() {//抽成function有變動就呼叫
loading.value = true
  try {
    const result = await getPosts({
      keyword: keyword.value,
      category: category.value,
      brand: brand.value,
      sort: sort.value,
      page:page.value,
      pageSize
    })
    posts.value = result.items
    totalCount.value = result.totalCount
  } finally {
    loading.value = false
  }
}
// 從網址讀參數，沒有就回傳空字串
function queryString(key: string): string {
  const v = route.query[key];
  return typeof v === "string" ? v : "";
}
// 更新網址的部分參數；空字串會從網址拿掉，篩選一變就回到第 1 頁
function updateQuery(changes: Record<string, string | number | undefined>) {
  const query: Record<string, string | number | undefined> = { ...route.query as Record<string, string>, ...changes };
  for (const key in query) {
    if (query[key] === "" || query[key] === undefined) delete query[key];
  }
  router.push({ query });
}
async function loadBrands(){
  brands.value = await getBrands();
}
onMounted(() => {
  loadBrands()
})
watch(() => route.query,loadPosts,{immediate: true});
// 已套用篩選標籤：只列出有值的條件（排序不算篩選）
const chips = computed(() => {
  const list: { key: string; label: string }[] = [];
  if (keyword.value) list.push({ key: "keyword", label: `關鍵字：${keyword.value}` });
  if (category.value) {
    // 網址存英文（Review），顯示中文（心得）；網址被亂改成不認得的值時直接顯示原字
    const name = CATEGORY_LABEL[category.value as PostCategory] ?? category.value;
    list.push({ key: "category", label: `分類：${name}` });
  }
  if (brand.value) list.push({ key: "brand", label: `品牌：${brand.value}` });
  return list;
});
// 移除單一篩選：把這個參數從網址拿掉，回到第 1 頁
function removeFilter(key: string) {
  updateQuery({ [key]: undefined, page: undefined });
}
// 重設全部／清除篩選：網址的查詢參數全部清空（排序也回到預設）
function clearFilters() {
  router.push({ query: {} });
}
const selectCls =
  "w-full appearance-none bg-brand-gray border border-gray-200 text-sm font-medium rounded-xl px-3.5 py-2.5 pr-9 focus:outline-none focus:border-brand-black cursor-pointer";
</script>

<template>
  <main class="pt-20 min-h-screen">
    <div class="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8 py-8 lg:py-10">
      <h1 class="sr-only">車主論壇</h1>
      <!-- 搜尋與篩選 -->
      <div
        class="bg-white rounded-2xl p-5 sm:p-6 shadow-sm border border-gray-100"
      >
        <div class="grid grid-cols-2 lg:grid-cols-12 gap-3">
          <label class="relative flex items-center col-span-2 lg:col-span-6">
            <Search
              class="w-4 h-4 text-gray-400 absolute left-3.5 pointer-events-none"
            />
            <!-- v-mdoel.lazy讓keyword會是按下enter或離開輸入框才會變 -->
            <input
              v-model.lazy="keyword"
              type="search"
              maxlength="50"
              placeholder="搜尋文章標題，例如：保養、Altis"
              class="w-full bg-brand-gray border border-gray-200 text-sm rounded-xl pl-10 pr-3.5 py-2.5 focus:bg-white focus:outline-none focus:border-brand-black"
            />
          </label>
          <div class="relative lg:col-span-2">
            <select v-model="category" :class="selectCls" aria-label="分類">
              <option value="">全部分類</option>
              <option v-for="(l, k) in CATEGORY_LABEL" :key="k" :value="k">
                {{ l }}
              </option>
            </select>
            <ChevronDown
              class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none"
            />
          </div>
          <div class="relative lg:col-span-2">
            <select v-model="brand" :class="selectCls" aria-label="品牌">
              <option value="">全部品牌</option>
              <option v-for="b in brands" :key="b">{{ b }}</option>
            </select>
            <ChevronDown
              class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none"
            />
          </div>
          <div class="relative col-span-2 lg:col-span-2">
            <select v-model="sort" :class="selectCls" aria-label="排序">
              <option value="newest">最新發表</option>
              <option value="comments">留言最多</option>
            </select>
            <ChevronDown
              class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none"
            />
          </div>
        </div>
        <div
          v-if="chips.length"
          class="flex flex-wrap items-center gap-2 mt-4 pt-4 border-t border-gray-100"
        >
          <span class="text-xs text-gray-400 mr-1">已套用篩選：</span>
          <span
            v-for="ch in chips"
            :key="ch.key"
            class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-brand-gray text-xs font-medium border border-gray-200"
          >
            {{ ch.label }}
            <button
              type="button"
              :aria-label="`移除篩選：${ch.label}`"
              @click="removeFilter(ch.key)"
              class="w-4 h-4 rounded-full hover:bg-gray-300 flex items-center justify-center text-gray-500"
            >
              <X class="w-3 h-3" />
            </button>
          </span>
          <button
            type="button"
            @click="clearFilters"
            class="text-xs text-brand-accent hover:underline font-medium ml-auto"
          >
            重設全部
          </button>
        </div>
      </div>

      <div class="flex items-center justify-between gap-4 mt-8 mb-4">
        <p class="flex items-center gap-2.5 text-sm text-gray-600">
          <span class="w-1.5 h-6 rounded-full bg-brand-accent"></span>共
          <span class="text-lg font-bold text-brand-black">{{
            totalCount
          }}</span>
          篇文章
        </p>
        <RouterLink
          to="/forum/new"
          class="inline-flex items-center gap-2 px-5 py-2.5 rounded-xl bg-brand-accent hover:bg-red-700 text-white text-sm font-semibold shadow-sm transition-colors"
          ><PenSquare class="w-4 h-4" />發表文章</RouterLink
        >
      </div>

      <template v-if="posts.length">
        <div
          class="bg-white rounded-2xl shadow-sm border border-gray-100 divide-y divide-gray-100 overflow-hidden"
        >
          <PostRow v-for="p in posts" :key="p.id" :post="p" />
        </div>
        <AppPagination v-if="totalPages > 1" :page="page" :total-pages="totalPages" @change="changePage"  />
      </template>
      <div v-else class="bg-white rounded-2xl border border-gray-100 shadow-sm">
        <EmptyState
          :icon="MessageSquareDashed"
          title="找不到符合條件的文章"
          description="試試其他關鍵字，或清除篩選條件看看全部的討論。"
        >
          <button
            type="button"
            @click="clearFilters"
            class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-white border border-gray-300 hover:bg-brand-gray text-sm font-semibold"
          >
            <RotateCcw class="w-4 h-4" />清除篩選
          </button>
          <RouterLink
            to="/forum/new"
            class="inline-flex items-center gap-2 px-6 py-3 rounded-full bg-brand-black hover:bg-brand-accent text-white text-sm font-semibold"
            ><PenSquare class="w-4 h-4" />發表文章</RouterLink
          >
        </EmptyState>
      </div>
    </div>
  </main>
</template>

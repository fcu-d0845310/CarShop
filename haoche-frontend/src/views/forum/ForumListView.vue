<script setup lang="ts">
import { computed, ref, onMounted } from "vue";
import { useRoute } from "vue-router";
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
import { cars } from "@/mock";
import { CATEGORY_LABEL } from "@/constants";
import { carTitle } from "@/utils/format";
import { usePreview } from "@/composables/usePreview";
import { getPosts } from "@/api/posts";
import type { PostListItem } from "@/types";
// 之後改成呼叫 GET /api/posts?keyword=&category=&brand=&carId=&sort=&page=，篩選條件和網址同步
const route = useRoute();
const keyword = ref("");
const category = ref("");
const brand = ref("");
const sort = ref("newest");
const posts = ref<PostListItem[]>([]);
const totalCount = ref(0);
const loading = ref(false);
onMounted(async () => {
  loading.value = true
  try {
    const result = await getPosts({
      keyword: keyword.value,
      category: category.value,
      brand: brand.value,
      sort: sort.value,
    })
    posts.value = result.items
    totalCount.value = result.totalCount
  } finally {
    loading.value = false
  }
})
const { state } = usePreview();
const brands = [...new Set(cars.map((c) => c.brand))].sort();
const carIdFilter = computed(() =>
  route.query.carId ? Number(route.query.carId) : null,
);

// ---- 版面預覽：?state=filter 套用篩選、?state=empty 沒有結果、?carId= 從車輛頁進來 ----
const chips = computed(() => {
  if (carIdFilter.value)
    return [`車輛：${carTitle(cars.find((c) => c.id === carIdFilter.value)!)}`];
  if (state.value === "filter" || state.value === "empty")
    return ["關鍵字：實測", "分類：心得"];
  return [];
});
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
          <label class="relative flex items-center col-span-2 lg:col-span-4">
            <Search
              class="w-4 h-4 text-gray-400 absolute left-3.5 pointer-events-none"
            />
            <input
              v-model="keyword"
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
          <div class="relative lg:col-span-2">
            <select :class="selectCls" aria-label="關聯車輛">
              <option value="">全部車輛</option>
              <option
                v-for="c in cars"
                :key="c.id"
                :value="c.id"
                :selected="c.id === carIdFilter"
              >
                {{ carTitle(c) }}
              </option>
            </select>
            <ChevronDown
              class="w-4 h-4 text-gray-500 absolute right-3.5 top-1/2 -translate-y-1/2 pointer-events-none"
            />
          </div>
          <div class="relative lg:col-span-2">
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
            :key="ch"
            class="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-brand-gray text-xs font-medium border border-gray-200"
          >
            {{ ch
            }}<button
              type="button"
              aria-label="移除篩選"
              class="w-4 h-4 rounded-full hover:bg-gray-300 flex items-center justify-center text-gray-500"
            >
              <X class="w-3 h-3" />
            </button>
          </span>
          <button
            type="button"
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
        <AppPagination :page="1" :total-pages="9" />
      </template>
      <div v-else class="bg-white rounded-2xl border border-gray-100 shadow-sm">
        <EmptyState
          :icon="MessageSquareDashed"
          title="找不到符合條件的文章"
          description="試試其他關鍵字，或清除篩選條件看看全部的討論。"
        >
          <button
            type="button"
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

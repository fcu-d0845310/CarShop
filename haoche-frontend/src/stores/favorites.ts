import { defineStore } from "pinia";
import { computed, ref, watch } from "vue";
import { addFavorite, getFavorites, removeFavorite } from "@/api/member";
import type { FavoriteItem } from "@/types";
import { useAuthStore } from "./auth";

// 收藏清單：車輛卡片、車輛頁、會員中心共用，登入狀態改變時重新載入
export const useFavoriteStore = defineStore("favorites", () => {
    const auth = useAuthStore();
    const items = ref<FavoriteItem[]>([]);
    const ids = computed(() => new Set(items.value.map((i) => i.id)));

    async function load() {
        items.value = auth.isLoggedIn ? await getFavorites() : [];
    }

    function has(carId: number) {
        return ids.value.has(carId);
    }

    async function toggle(carId: number) {
        if (has(carId)) await removeFavorite(carId);
        else await addFavorite(carId);
        await load();
    }

    watch(() => auth.isLoggedIn, () => { load().catch(() => {}) }, { immediate: true });

    return { items, has, toggle, load };
})

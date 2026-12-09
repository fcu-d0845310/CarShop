import { defineStore } from "pinia";
import { ref } from "vue";

// 畫面下方的短暫提示訊息（收藏失敗、送出成功等）
export const useToastStore = defineStore("toast", () => {
    const message = ref<string | null>(null);
    let timer: ReturnType<typeof setTimeout> | undefined;

    function show(text: string) {
        message.value = text;
        clearTimeout(timer);
        timer = setTimeout(() => { message.value = null }, 3000);
    }

    return { message, show };
})

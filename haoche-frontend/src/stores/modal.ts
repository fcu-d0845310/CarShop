import { defineStore } from "pinia";
import { ref } from "vue";
import type { CarBrief } from "@/types";

export const useModalStore = defineStore("modal",() =>{
    //紀錄目前是哪一個彈窗
    const current = ref<string | null>(null);
    // 預約、議價、付訂彈窗要顯示的車輛；從導覽列開預約時為 null（在彈窗裡選車）
    const car = ref<CarBrief | null>(null);

    function open(name:string, payload: CarBrief | null = null){
        current.value = name;
        car.value = payload;
    }

    function close(){
        current.value = null;
        car.value = null;
    }

    return {current,car,open,close};
})

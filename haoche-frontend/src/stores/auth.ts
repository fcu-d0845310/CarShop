import { defineStore } from "pinia";
import { computed, ref } from "vue";
import {login as apilogin, register as apiRegister} from "@/api/auth";
import { getMe } from "@/api/me";
import type { MeProfile, RegisterRequest, TokenResult } from "@/types";

export const useAuthStore = defineStore("auth",() => {
    const token = ref(localStorage.getItem("token"));
    const user = ref<MeProfile | null>(null);

    async function loadMe(){
        user.value = await getMe()
    }
    const isLoggedIn = computed(() => {
        if(token.value){
            return true;
        }
        return false;
    });


    async function saveToken(res: TokenResult){
        token.value = res.accessToken;
        localStorage.setItem("token",token.value);
        await loadMe()
    }

    async function login(email:string, password:string){
        await saveToken(await apilogin({email,password}));
    }

    // 註冊成功後端直接回傳 token，等同登入
    async function register(req: RegisterRequest){
        await saveToken(await apiRegister(req));
    }

    function logout(){
        token.value = null;
        localStorage.removeItem("token");
        user.value = null;
    }
    return{token,isLoggedIn,login,register,logout,user,loadMe}
})

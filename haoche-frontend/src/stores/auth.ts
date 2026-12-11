import { defineStore } from "pinia";
import { computed, ref } from "vue";
import {login as apilogin, register as apiRegister, googleCallback, completeProfile as apiCompleteProfile} from "@/api/auth";
import { getMe } from "@/api/me";
import type { CompleteProfileRequest, MeProfile, RegisterRequest, TokenResult } from "@/types";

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

    // Google 導回後用 code、state 換我們的 token
    async function googleLogin(code: string, state: string){
        await saveToken(await googleCallback({code, state}));
    }

    // 補填完成後換成新的 token（profile_completed = True）
    async function completeProfile(req: CompleteProfileRequest){
        await saveToken(await apiCompleteProfile(req));
    }

    function logout(){
        token.value = null;
        localStorage.removeItem("token");
        user.value = null;
    }
    return{token,isLoggedIn,login,register,googleLogin,completeProfile,logout,user,loadMe}
})

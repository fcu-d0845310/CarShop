import { useAuthStore } from "@/stores/auth";
import { useModalStore } from "@/stores/modal";
import axios from "axios";

const http = axios.create({
    baseURL: '/api',
})
http.interceptors.request.use((config) => {
    
    // 每次請求才去拿token
    const auth = useAuthStore()

    if(auth.token){
        // Bearer後面加上空格才是正確格式
        config.headers.Authorization = `Bearer ${auth.token}`
    }
    return config
})

http.interceptors.response.use(
    (res) => res,
    (error) => {
        const auth = useAuthStore()
        if(error.response?.status === 401 && auth.isLoggedIn){
            // token 失效：登出並開啟登入彈窗
            auth.logout()
            useModalStore().open('login')
        }
        return Promise.reject(error)
    }
)
export default http
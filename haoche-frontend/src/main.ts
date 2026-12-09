import { createApp} from 'vue'
import { createPinia } from 'pinia'
import App from './App.vue'
import router from './router'
import './style.css'

// Pinia 要先安裝：路由守衛在第一次導覽時就會用到 store
createApp(App).use(createPinia()).use(router).mount('#app')

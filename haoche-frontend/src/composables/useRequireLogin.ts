import { useAuthStore } from '@/stores/auth'
import { useModalStore } from '@/stores/modal'

// 需要登入的操作：未登入時開啟登入彈窗，不執行 action
export function useRequireLogin() {
  const auth = useAuthStore()
  const modal = useModalStore()
  return (action: () => void) => {
    if (!auth.isLoggedIn) {
      modal.open('login')
      return
    }
    action()
  }
}

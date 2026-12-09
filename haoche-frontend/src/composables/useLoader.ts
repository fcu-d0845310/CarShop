import { ref, type Ref } from 'vue'
import { getErrorMessage } from '@/api/errors'

// 載入資料的共用流程：loading、error、data 三個狀態，各頁不用重寫 try/catch
export function useLoader<T>(fetcher: () => Promise<T>, initial: T) {
  const data = ref(initial) as Ref<T>
  const loading = ref(false)
  const error = ref('')

  async function load() {
    loading.value = true
    error.value = ''
    try {
      data.value = await fetcher()
    } catch (e) {
      error.value = getErrorMessage(e)
    } finally {
      loading.value = false
    }
  }

  return { data, loading, error, load }
}

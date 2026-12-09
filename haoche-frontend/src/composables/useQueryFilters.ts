import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

// 篩選條件存在網址的 query string：重新整理、上一頁、分享網址都會保留條件
export function useQueryFilters() {
  const route = useRoute()
  const router = useRouter()

  // 讀取 query 參數，沒有時為空字串
  function get(key: string) {
    const value = route.query[key]
    return typeof value === 'string' ? value : ''
  }

  // 合併新的參數後更新網址；空值會從網址移除
  function update(changes: Record<string, string | number | undefined>) {
    const query: Record<string, string> = {}
    for (const [key, value] of Object.entries({ ...route.query, ...changes })) {
      if (value !== undefined && value !== '' && value !== null) query[key] = String(value)
    }
    router.push({ query })
  }

  // 可讀可寫的篩選條件，給 v-model 用；改條件時回到第 1 頁
  function param(key: string) {
    return computed({
      get: () => get(key),
      set: (value: string) => update({ [key]: value, page: undefined }),
    })
  }

  function clear() {
    router.push({ query: {} })
  }

  return { get, update, param, clear }
}

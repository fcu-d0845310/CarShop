<script setup lang="ts">
import { onUnmounted, reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import { ChevronDown, ImagePlus, X } from 'lucide-vue-next'
import SectionCard from '@/components/common/SectionCard.vue'
import AlertBox from '@/components/common/AlertBox.vue'
import { createTradeIn } from '@/api/member'
import { getErrorMessage, getFieldErrors } from '@/api/errors'
import { useToastStore } from '@/stores/toast'

// POST /api/trade-ins（multipart/form-data，含照片）。照片 jpg／png／webp、每張 5 MB、1～10 張
const MAX_IMAGES = 10
const MAX_SIZE = 5 * 1024 * 1024
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp']
const thisYear = new Date().getFullYear()
const years = Array.from({ length: thisYear - 1950 + 1 }, (_, i) => thisYear - i)

const router = useRouter()
const toast = useToastStore()

const form = reactive({ brand: '', model: '', productionYear: '', mileage: '' as number | '', expectedPrice: '' as number | '' })
// 選好的照片與預覽網址（URL.createObjectURL 產生的本機網址）
const photos = ref<{ file: File; url: string }[]>([])
const fieldErrors = ref<Record<string, string>>({})
const error = ref('')
const submitting = ref(false)

function addPhotos(event: Event) {
  const input = event.target as HTMLInputElement
  const files = Array.from(input.files ?? [])
  input.value = ''   // 清空，才能再選同一張
  for (const file of files) {
    if (!ALLOWED_TYPES.includes(file.type)) { toast.show(`${file.name} 不是 jpg、png、webp`); continue }
    if (file.size > MAX_SIZE) { toast.show(`${file.name} 超過 5 MB`); continue }
    if (photos.value.length >= MAX_IMAGES) { toast.show(`照片最多 ${MAX_IMAGES} 張`); break }
    photos.value.push({ file, url: URL.createObjectURL(file) })
  }
}

function removePhoto(index: number) {
  URL.revokeObjectURL(photos.value[index].url)
  photos.value.splice(index, 1)
}

// 離開頁面時釋放預覽網址佔用的記憶體
onUnmounted(() => photos.value.forEach((p) => URL.revokeObjectURL(p.url)))

function validate() {
  const errors: Record<string, string> = {}
  if (!form.brand.trim()) errors.brand = '請輸入品牌'
  if (!form.model.trim()) errors.model = '請輸入型號'
  if (!form.productionYear) errors.productionYear = '請選擇出廠年份'
  if (form.mileage === '' || form.mileage < 0) errors.mileage = '請輸入里程'
  if (form.expectedPrice === '' || form.expectedPrice <= 0) errors.expectedPrice = '請輸入期望價格'
  if (!photos.value.length) errors.images = '請至少上傳 1 張照片'
  return errors
}

async function submit() {
  error.value = ''
  fieldErrors.value = validate()
  if (Object.keys(fieldErrors.value).length) return

  // 文字欄位與照片放進同一個 FormData；照片欄位名稱 images 重複多次
  const data = new FormData()
  data.append('brand', form.brand.trim())
  data.append('model', form.model.trim())
  data.append('productionYear', String(form.productionYear))
  data.append('mileage', String(form.mileage))
  data.append('expectedPrice', String(form.expectedPrice))
  photos.value.forEach((p) => data.append('images', p.file))

  submitting.value = true
  try {
    await createTradeIn(data)
    toast.show('已送出賣車申請')
    router.push('/member/trade-ins')
  } catch (e) {
    fieldErrors.value = getFieldErrors(e)
    if (!Object.keys(fieldErrors.value).length) error.value = getErrorMessage(e)
  } finally {
    submitting.value = false
  }
}
</script>

<template>
  <SectionCard title="新增賣車申請" description="照片可上傳 jpg、png、webp，每張最大 5 MB，最多 10 張。">
    <form class="space-y-5" novalidate @submit.prevent="submit">
      <AlertBox v-if="error">{{ error }}</AlertBox>
      <div class="grid grid-cols-1 sm:grid-cols-2 gap-5">
        <div>
          <label for="ti-brand" class="form-label">品牌 <span class="text-brand-accent">*</span></label>
          <input id="ti-brand" v-model="form.brand" type="text" maxlength="50" placeholder="例如：Toyota" :class="{ 'is-invalid': fieldErrors.brand }" class="form-input" />
          <p v-if="fieldErrors.brand" class="form-error">{{ fieldErrors.brand }}</p>
        </div>
        <div>
          <label for="ti-model" class="form-label">型號 <span class="text-brand-accent">*</span></label>
          <input id="ti-model" v-model="form.model" type="text" maxlength="50" placeholder="例如：Yaris 1.5" :class="{ 'is-invalid': fieldErrors.model }" class="form-input" />
          <p v-if="fieldErrors.model" class="form-error">{{ fieldErrors.model }}</p>
        </div>
        <div>
          <label for="ti-year" class="form-label">出廠年份 <span class="text-brand-accent">*</span></label>
          <div class="relative"><select id="ti-year" v-model="form.productionYear" :class="{ 'is-invalid': fieldErrors.productionYear }" class="form-input appearance-none pr-10 cursor-pointer"><option value="">請選擇</option><option v-for="y in years" :key="y" :value="String(y)">{{ y }}</option></select><ChevronDown class="w-4 h-4 text-gray-500 absolute right-4 top-1/2 -translate-y-1/2 pointer-events-none" /></div>
          <p v-if="fieldErrors.productionYear" class="form-error">{{ fieldErrors.productionYear }}</p>
        </div>
        <div>
          <label for="ti-mileage" class="form-label">行駛里程（公里） <span class="text-brand-accent">*</span></label>
          <input id="ti-mileage" v-model="form.mileage" type="number" min="0" placeholder="例如：88000" :class="{ 'is-invalid': fieldErrors.mileage }" class="form-input" />
          <p v-if="fieldErrors.mileage" class="form-error">{{ fieldErrors.mileage }}</p>
        </div>
      </div>
      <div>
        <label for="ti-price" class="form-label">期望價格（元） <span class="text-brand-accent">*</span></label>
        <input id="ti-price" v-model="form.expectedPrice" type="number" min="1" step="1000" placeholder="例如：280000" :class="{ 'is-invalid': fieldErrors.expectedPrice }" class="form-input" />
        <p v-if="fieldErrors.expectedPrice" class="form-error">{{ fieldErrors.expectedPrice }}</p>
      </div>
      <div>
        <p class="form-label">車輛照片 <span class="text-brand-accent">*</span></p>
        <div class="grid grid-cols-3 sm:grid-cols-5 gap-3">
          <div v-for="(p, i) in photos" :key="p.url" class="relative aspect-square rounded-xl overflow-hidden bg-gray-100 border border-gray-200">
            <img :src="p.url" alt="" class="w-full h-full object-cover" />
            <button type="button" @click="removePhoto(i)" aria-label="移除照片" class="absolute top-1.5 right-1.5 w-6 h-6 rounded-full bg-black/70 text-white flex items-center justify-center"><X class="w-3.5 h-3.5" /></button>
          </div>
          <label v-if="photos.length < MAX_IMAGES" class="aspect-square rounded-xl border-2 border-dashed border-gray-300 hover:border-brand-black flex flex-col items-center justify-center gap-1.5 text-gray-500 hover:text-brand-black cursor-pointer transition-colors">
            <ImagePlus class="w-6 h-6" /><span class="text-xs font-semibold">加入照片</span>
            <input type="file" accept=".jpg,.jpeg,.png,.webp" multiple class="sr-only" @change="addPhotos" />
          </label>
        </div>
        <p v-if="fieldErrors.images" class="form-error">{{ fieldErrors.images }}</p>
        <p v-else class="form-hint">建議拍外觀四個角度、內裝與儀表板（里程）。</p>
      </div>
      <div class="grid grid-cols-2 sm:flex sm:justify-end gap-3 pt-5 border-t border-gray-100">
        <RouterLink to="/member/trade-ins" class="px-6 py-3 rounded-xl border border-gray-300 hover:bg-brand-gray text-sm font-semibold text-center">取消</RouterLink>
        <button type="submit" :disabled="submitting" class="px-7 py-3 rounded-xl bg-brand-accent hover:bg-red-700 disabled:opacity-60 text-white text-sm font-bold shadow-sm">{{ submitting ? '送出中…' : '送出申請' }}</button>
      </div>
    </form>
  </SectionCard>
</template>

// 產生「單一 HTML 預覽檔」，雙擊就能看畫面（不需要 npm run dev）
import { defineConfig, mergeConfig } from 'vite'
import { viteSingleFile } from 'vite-plugin-singlefile'
import baseConfig from './vite.config'

export default mergeConfig(baseConfig, defineConfig({
  plugins: [viteSingleFile()],
  build: { outDir: 'dist-standalone' },
}))

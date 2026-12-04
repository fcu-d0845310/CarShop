/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{vue,ts}'],
  theme: {
    extend: {
      fontFamily: { sans: ['Inter', 'Noto Sans TC', 'sans-serif'] },
      colors: {
        brand: { black: '#0A0A0A', dark: '#141418', gray: '#F5F5F7', accent: '#BB0A30', gold: '#C5A059' },
      },
    },
  },
  plugins: [],
}

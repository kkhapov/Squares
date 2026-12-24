import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/check': 'http://localhost:5027',
      '/session': 'http://localhost:5027',
    },
  },
})

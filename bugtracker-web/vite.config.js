import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Geliştirmede /api ve /hubs istekleri API'ye yönlendirilir (Docker'da aynı işi Nginx yapar)
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5000',
      '/hubs': { target: 'http://localhost:5000', ws: true },
    },
  },
})

import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

export default defineConfig({
  plugins: [tailwindcss()],
  test: {
    environment: 'jsdom',    // This simulates the browser DOM (defines document)
    globals: true,           // so you can use describe, it, expect without imports
    setupFiles: './src/setupTests.js', // (optional) for jest-dom extensions
    clearMocks: true,
  },
})


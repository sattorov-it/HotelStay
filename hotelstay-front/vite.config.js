import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

// порт 3000, потому что бэкенд (CORS) разрешает только http://localhost:3000
export default defineConfig({
  plugins: [react()],
  server: { port: 3000, strictPort: true },
});

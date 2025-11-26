import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";

export default defineConfig({
	plugins: [react()],
	server: {
		port: 5173,
		host: "0.0.0.0",
		strictPort: true,
		watch: {
			usePolling: true,
		},
		hmr: {
			clientPort: 80,
		},
		allowedHosts: ["proxy"],
	},
	test: {
		globals: true,
		environment: "jsdom",
		setupFiles: "./src/test/setup.js",
		css: true,
		coverage: {
			provider: "v8",
			reporter: ["text", "json", "html"],
			exclude: [
				"node_modules/",
				"src/test/",
				"**/*.test.{js,jsx}",
				"**/*.spec.{js,jsx}",
			],
		},
	},
});

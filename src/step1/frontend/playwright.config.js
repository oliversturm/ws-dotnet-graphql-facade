import { defineConfig, devices } from "@playwright/test";

/**
 * Playwright configuration for E2E tests
 * Tests run in Docker containers and connect to services via Docker network
 */
export default defineConfig({
	testDir: "./e2e",
	fullyParallel: true,
	forbidOnly: !!process.env.CI,
	retries: process.env.CI ? 2 : 0,
	workers: process.env.CI ? 1 : undefined,
	reporter: "list",
	use: {
		// Base URL depends on environment
		// In Docker: http://proxy (via Docker network)
		// On host: http://localhost
		baseURL: process.env.BASE_URL || "http://proxy",
		trace: "on-first-retry",
		screenshot: "only-on-failure",
	},

	projects: [
		{
			name: "chromium",
			use: { ...devices["Desktop Chrome"] },
		},
	],

	// Web server is managed externally (docker compose up)
	// Don't start a dev server here
});

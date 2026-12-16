import { defineConfig } from '@playwright/test';

export default defineConfig({
	testMatch: '**/*.frontend.ts',
	use: {
		baseURL: 'http://localhost:4174',
		browserName: 'chromium',
		timezoneId: 'UTC'
	},
	webServer: {
		command: 'npm run dev -- --host localhost --port 4174 --strictPort',
		url: 'http://localhost:4174',
		reuseExistingServer: false,
		timeout: 120_000
	}
});

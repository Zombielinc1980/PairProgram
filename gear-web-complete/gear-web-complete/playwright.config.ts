import { defineConfig } from '@playwright/test';
import { randomUUID } from 'node:crypto';
import { mkdirSync, rmSync } from 'node:fs';
import { join } from 'node:path';

const databaseDirectory = join(process.cwd(), '.svelte-kit', 'e2e');
mkdirSync(databaseDirectory, { recursive: true });
const databasePath = join(databaseDirectory, `gearkeeper-${randomUUID()}.db`);
process.once('exit', () => {
	for (const suffix of ['', '-wal', '-shm']) rmSync(databasePath + suffix, { force: true });
});

export default defineConfig({
	testMatch: '**/*.e2e.{ts,js}',
	workers: 1,
	use: {
		baseURL: 'http://localhost:4173',
		browserName: 'chromium'
	},
	webServer: [
		{
			command: 'dotnet run --project ../GearKeeper.Api --no-launch-profile --urls http://localhost:51277',
			url: 'http://localhost:51277/api/equipment',
			env: {
				ASPNETCORE_ENVIRONMENT: 'Development',
				ConnectionStrings__GearKeeper: `Data Source=${databasePath}`
			},
			reuseExistingServer: false,
			timeout: 120_000
		},
		{
			command: 'npm run dev -- --host localhost --port 4173 --strictPort',
			url: 'http://localhost:4173',
			reuseExistingServer: false,
			timeout: 120_000
		}
	]
});

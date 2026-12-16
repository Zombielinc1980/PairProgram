import { expect, test } from '@playwright/test';
import type { BorrowerResponse, EquipmentResponse, LoanResponse } from '../src/lib/api/types.gen.js';

const equipment: EquipmentResponse[] = [
	{ id: 17, name: 'Camera', description: 'Digital camera', condition: 'Good' },
	{ id: 99, name: 'Projector', description: 'Portable projector', condition: 'Good' },
	{ id: 45, name: 'Tripod', description: 'Camera tripod', condition: 'Fair' }
];
const borrowers: BorrowerResponse[] = [
	{ id: 29, name: 'Alex', email: 'alex@example.com' },
	{ id: 47, name: 'Sam', email: 'sam@example.com' }
];
const loans: LoanResponse[] = [
	{
		id: 33,
		equipmentId: 99,
		borrowerId: 47,
		checkedOutAt: '2026-01-01T00:00:00Z',
		dueAt: '2100-01-01T00:00:00Z',
		returnedAt: null,
		status: 'Active'
	},
	{
		id: 34,
		equipmentId: 45,
		borrowerId: 29,
		checkedOutAt: '2026-01-01T00:00:00Z',
		dueAt: '2026-01-02T00:00:00Z',
		returnedAt: '2026-01-02T00:00:00Z',
		status: 'Returned'
	}
];

test.beforeEach(async ({ page }) => {
	await page.route('http://localhost:5181/api/**', async (route) => {
		const request = route.request();
		const url = new URL(request.url());
		if (url.origin !== 'http://localhost:5181' || request.method() !== 'GET') {
			await route.fulfill({ status: 500, json: { detail: 'Unexpected frontend request.' } });
			return;
		}
		const data: Record<string, unknown> = {
			'/api/equipment': equipment,
			'/api/borrowers': borrowers,
			'/api/loans': loans,
			'/api/equipment/17': equipment[0]
		};
		const body = data[url.pathname];
		if (!body) {
			await route.fulfill({ status: 404, json: { detail: 'Not found.' } });
			return;
		}
		await route.fulfill({ json: body });
	});
});

test('shows borrowers and only available equipment in checkout', async ({ page }) => {
	await page.goto('/');
	const borrower = page.getByLabel('Who is borrowing?');
	const item = page.getByLabel('What are they borrowing?');

	await expect(borrower.getByRole('option', { name: 'Alex' })).toHaveCount(1);
	await expect(borrower.getByRole('option', { name: 'Sam' })).toHaveCount(1);
	await expect(item.getByRole('option', { name: 'Camera' })).toHaveCount(1);
	await expect(item.getByRole('option', { name: 'Tripod' })).toHaveCount(1);
	await expect(item.getByRole('option', { name: 'Projector' })).toHaveCount(0);
	await expect(page.getByText('Sam borrowed Projector — Active')).toBeVisible();
	await expect(page.getByText('Alex borrowed Tripod — Returned')).toBeVisible();
});

test('submits the borrower and equipment selected in the form', async ({ page }) => {
	let submitted: unknown;
	await page.route('**/api/loans', async (route) => {
		if (route.request().method() !== 'POST') {
			await route.fallback();
			return;
		}
		submitted = route.request().postDataJSON();
		await route.fulfill({
			status: 201,
			json: {
				id: 35,
				equipmentId: 17,
				borrowerId: 47,
				checkedOutAt: '2026-01-01T00:00:00Z',
				dueAt: '2100-01-01T12:00:00Z',
				returnedAt: null,
				status: 'Active'
			}
		});
	});
	await page.goto('/');
	const borrower = page.getByLabel('Who is borrowing?');
	const item = page.getByLabel('What are they borrowing?');
	await expect(borrower.getByRole('option', { name: 'Sam' })).toHaveCount(1);
	await borrower.selectOption({ label: 'Sam' });
	await item.selectOption({ label: 'Camera' });
	await page.getByLabel('Due date and time').fill('2100-01-01T12:00');
	await page.getByRole('button', { name: 'Check out', exact: true }).click();

	await expect(page.getByRole('status')).toHaveText('Equipment checked out.');
	expect(submitted).toEqual({ borrowerId: 47, equipmentId: 17, dueAt: '2100-01-01T12:00:00.000Z' });
	await expect(borrower).toHaveValue('');
	await expect(item).toHaveValue('');
});

test('loads the chosen item into its edit form and submits changes', async ({ page }) => {
	let updated: unknown;
	await page.route('**/api/equipment/17', async (route) => {
		if (route.request().method() !== 'PUT') {
			await route.fallback();
			return;
		}
		updated = route.request().postDataJSON();
		await route.fulfill({
			json: { id: 17, name: 'Updated Camera', description: 'Digital camera', condition: 'Good' }
		});
	});
	await page.goto('/');
	const edit = page.getByRole('button', { name: 'Edit Camera' });
	await expect(edit).toBeVisible();
	await edit.click();
	const form = page.locator('form').filter({ has: page.getByRole('button', { name: 'Save changes' }) });
	await expect(form.getByLabel('Name')).toHaveValue('Camera');
	await form.getByLabel('Name').fill('Updated Camera');
	await form.getByRole('button', { name: 'Save changes' }).click();

	await expect(page.getByRole('status')).toHaveText('Equipment updated.');
	expect(updated).toEqual({ name: 'Updated Camera', description: 'Digital camera', condition: 'Good' });
});

test('shows the API error and preserves the checkout selection', async ({ page }) => {
	await page.route('**/api/loans', async (route) => {
		if (route.request().method() !== 'POST') {
			await route.fallback();
			return;
		}
		await route.fulfill({ status: 409, json: { detail: 'This equipment is already checked out.' } });
	});
	await page.goto('/');
	const borrower = page.getByLabel('Who is borrowing?');
	const item = page.getByLabel('What are they borrowing?');
	await expect(borrower.getByRole('option', { name: 'Sam' })).toHaveCount(1);
	await borrower.selectOption({ label: 'Sam' });
	await item.selectOption({ label: 'Camera' });
	await page.getByLabel('Due date and time').fill('2100-01-01T12:00');
	await page.getByRole('button', { name: 'Check out', exact: true }).click();

	await expect(page.getByRole('alert')).toHaveText('This equipment is already checked out.');
	await expect(borrower).toHaveValue('47');
	await expect(item).toHaveValue('17');
});

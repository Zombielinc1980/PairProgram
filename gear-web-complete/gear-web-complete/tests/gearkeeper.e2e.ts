import { expect, test } from '@playwright/test';

test.beforeEach(async ({ page }) => {
	await page.route('http://localhost:5181/api/**', async (route) => {
		const target = new URL(route.request().url());
		target.port = '51277';
		const response = await route.fetch({
			url: target.toString(),
			headers: { ...route.request().headers(), origin: 'http://localhost:5173' }
		});
		await route.fulfill({
			response,
			headers: { ...response.headers(), 'access-control-allow-origin': 'http://localhost:4173' }
		});
	});
});

test('create, edit, check out, inspect and return equipment', async ({ page }) => {
	const requests: string[] = [];
	page.on('request', (request) => {
		const url = new URL(request.url());
		if (url.port === '5181') requests.push(`${request.method()} ${url.pathname}`);
	});

	await page.goto('/');
	const equipmentSection = page.locator('section').filter({
		has: page.getByRole('heading', { name: 'Equipment', exact: true })
	});
	const borrowerSection = page.locator('section').filter({
		has: page.getByRole('heading', { name: 'Borrowers', exact: true })
	});
	const checkoutSection = page.locator('section').filter({
		has: page.getByRole('heading', { name: 'Check out equipment' })
	});

	await expect(page.getByRole('option', { name: 'Digital Camera' })).toHaveCount(1);
	const equipmentForm = equipmentSection.locator('form').last();
	await equipmentForm.getByLabel('Name').fill('Test Projector');
	await equipmentForm.getByLabel('Description').fill('Portable projector');
	await equipmentForm.getByLabel('Condition').fill('Good');
	await equipmentForm.getByRole('button', { name: 'Add equipment' }).click();
	await expect(page.getByRole('status')).toHaveText('Equipment added.');

	await equipmentSection.getByRole('button', { name: 'Edit Test Projector' }).click();
	const editForm = equipmentSection.locator('form').first();
	await expect(editForm.getByLabel('Name')).toHaveValue('Test Projector');
	await editForm.getByLabel('Name').fill('Updated Projector');
	await editForm.getByRole('button', { name: 'Save changes' }).click();
	await expect(page.getByRole('status')).toHaveText('Equipment updated.');

	const borrowerForm = borrowerSection.locator('form');
	await borrowerForm.getByLabel('Name').fill('Taylor Test');
	await borrowerForm.getByLabel('Email').fill('taylor@example.com');
	await borrowerForm.getByRole('button', { name: 'Add borrower' }).click();
	await expect(page.getByRole('status')).toHaveText('Borrower added.');
	await borrowerSection.getByRole('button', { name: 'View Taylor Test' }).click();
	await expect(borrowerSection.getByText('Taylor Test — taylor@example.com')).toBeVisible();

	const borrowerSelect = checkoutSection.getByLabel('Who is borrowing?');
	const equipmentSelect = checkoutSection.getByLabel('What are they borrowing?');
	await borrowerSelect.selectOption({ label: 'Taylor Test' });
	await equipmentSelect.selectOption({ label: 'Updated Projector' });
	const borrowerId = await borrowerSelect.inputValue();
	const equipmentId = await equipmentSelect.inputValue();
	await checkoutSection.getByLabel('Due date and time').fill('2100-01-01T12:00');
	await checkoutSection.getByRole('button', { name: 'Check out', exact: true }).click();
	await expect(page.getByRole('status')).toHaveText('Equipment checked out.');
	await expect(page.getByText('Taylor Test borrowed Updated Projector — Active')).toBeVisible();
	await expect(equipmentSelect.getByRole('option', { name: 'Updated Projector' })).toHaveCount(0);

	await page.getByRole('button', { name: 'View loan for Updated Projector borrowed by Taylor Test' }).click();
	await expect(page.getByRole('heading', { name: 'Loan details' })).toBeVisible();
	await page.getByRole('button', { name: 'Return equipment' }).click();
	await expect(page.getByRole('status')).toHaveText('Equipment returned.');
	await expect(page.getByText('Taylor Test borrowed Updated Projector — Returned')).toBeVisible();
	await expect(equipmentSelect.getByRole('option', { name: 'Updated Projector' })).toHaveCount(1);

	await expect.poll(() => requests).toEqual(expect.arrayContaining([
		'GET /api/equipment',
		'POST /api/equipment',
		`GET /api/equipment/${equipmentId}`,
		`PUT /api/equipment/${equipmentId}`,
		'GET /api/borrowers',
		'POST /api/borrowers',
		`GET /api/borrowers/${borrowerId}`,
		'GET /api/loans',
		'POST /api/loans'
	]));
	expect(requests.some((request) => /^GET \/api\/loans\/\d+$/.test(request))).toBe(true);
	expect(requests.some((request) => /^POST \/api\/loans\/\d+\/return$/.test(request))).toBe(true);
});

test('shows a validation error without creating a loan', async ({ page }) => {
	await page.goto('/');
	const borrower = page.getByLabel('Who is borrowing?');
	const equipment = page.getByLabel('What are they borrowing?');
	await expect(borrower.getByRole('option', { name: 'Alex Rivera' })).toHaveCount(1);
	await borrower.selectOption({ label: 'Alex Rivera' });
	await equipment.selectOption({ label: 'Digital Camera' });
	await page.getByLabel('Due date and time').fill('2020-01-01T12:00');
	await page.getByRole('button', { name: 'Check out', exact: true }).click();
	await expect(page.getByRole('alert')).toHaveText('The due date must be after checkout.');
	await expect(borrower).toHaveValue('1');
	await expect(equipment.getByRole('option', { name: 'Digital Camera' })).toHaveCount(1);
});

test('reports a conflict if another user checks out the selected item', async ({ page, request }) => {
	await page.goto('/');
	const borrower = page.getByLabel('Who is borrowing?');
	const equipment = page.getByLabel('What are they borrowing?');
	await expect(equipment.getByRole('option', { name: 'Tripod' })).toHaveCount(1);
	await borrower.selectOption({ label: 'Alex Rivera' });
	await equipment.selectOption({ label: 'Tripod' });

	const response = await request.post('http://localhost:51277/api/loans', {
		data: {
			equipmentId: Number(await equipment.inputValue()),
			borrowerId: Number(await borrower.inputValue()),
			dueAt: '2100-01-01T12:00:00Z'
		}
	});
	expect(response.status()).toBe(201);

	await page.getByLabel('Due date and time').fill('2100-01-01T12:00');
	await page.getByRole('button', { name: 'Check out', exact: true }).click();
	await expect(page.getByRole('alert')).toHaveText('This equipment is already checked out.');
	await page.getByRole('button', { name: 'Refresh loans' }).click();
	await expect(equipment.getByRole('option', { name: 'Tripod' })).toHaveCount(0);
});

test('shows API failures instead of hiding them', async ({ page }) => {
	await page.goto('/');
	await expect(page.getByRole('option', { name: 'Alex Rivera' })).toHaveCount(1);
	await page.route('http://localhost:5181/api/loans', async (route) => {
		await route.fulfill({
			status: 503,
			contentType: 'application/problem+json',
			headers: { 'access-control-allow-origin': 'http://localhost:4173' },
			body: JSON.stringify({ title: 'Service unavailable', detail: 'Loans are unavailable.' })
		});
	});
	await page.getByRole('button', { name: 'Refresh loans' }).click();
	await expect(page.getByRole('alert')).toHaveText('Loans are unavailable.');
});

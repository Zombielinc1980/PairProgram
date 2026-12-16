<script lang="ts">
	import { onMount } from 'svelte';
	import {
		getApiBorrowers,
		getApiBorrowersById,
		getApiEquipment,
		getApiEquipmentById,
		getApiLoans,
		getApiLoansById,
		postApiBorrowers,
		postApiEquipment,
		postApiLoans,
		postApiLoansByIdReturn,
		putApiEquipmentById,
		type BorrowerResponse,
		type EquipmentResponse,
		type LoanResponse
	} from '#lib/api/index.js';

	let equipment = $state<EquipmentResponse[]>([]);
	let borrowers = $state<BorrowerResponse[]>([]);
	let loans = $state<LoanResponse[]>([]);
	let selectedEquipment = $state<EquipmentResponse | null>(null);
	let selectedBorrower = $state<BorrowerResponse | null>(null);
	let selectedLoan = $state<LoanResponse | null>(null);

	let newEquipmentName = $state('');
	let newEquipmentDescription = $state('');
	let newEquipmentCondition = $state('');
	let equipmentName = $state('');
	let equipmentDescription = $state('');
	let equipmentCondition = $state('');
	let borrowerName = $state('');
	let borrowerEmail = $state('');
	let loanEquipmentId = $state('');
	let loanBorrowerId = $state('');
	let loanDueAt = $state('');
	let busy = $state(false);
	let error = $state('');
	let message = $state('');

	let availableEquipment = $derived(
		equipment.filter(
			(item) => !loans.some((loan) => String(loan.equipmentId) === String(item.id) && !loan.returnedAt)
		)
	);

	function equipmentNameFor(id: number | string): string {
		return equipment.find((item) => String(item.id) === String(id))?.name ?? `Unknown equipment (${id})`;
	}

	function borrowerNameFor(id: number | string): string {
		return borrowers.find((borrower) => String(borrower.id) === String(id))?.name ?? `Unknown borrower (${id})`;
	}

	function errorMessage(reason: unknown): string {
		if (reason instanceof Error) return reason.message;
		if (typeof reason === 'object' && reason !== null) {
			if ('detail' in reason && typeof reason.detail === 'string') return reason.detail;
			if ('title' in reason && typeof reason.title === 'string') return reason.title;
		}
		return 'The request failed. Check that the API is running.';
	}

	async function run(action: () => Promise<void>) {
		busy = true;
		error = '';
		message = '';
		try {
			await action();
		} catch (reason) {
			error = errorMessage(reason);
		} finally {
			busy = false;
		}
	}

	async function loadEquipment() {
		equipment = (await getApiEquipment({ throwOnError: true })).data;
	}

	async function loadBorrowers() {
		borrowers = (await getApiBorrowers({ throwOnError: true })).data;
	}

	async function loadLoans() {
		loans = (await getApiLoans({ throwOnError: true })).data;
	}

	onMount(() => {
		void run(async () => {
			await Promise.all([loadEquipment(), loadBorrowers(), loadLoans()]);
		});
	});

	async function showEquipment(id: number) {
		selectedEquipment = (await getApiEquipmentById({ path: { id }, throwOnError: true })).data;
		equipmentName = selectedEquipment.name;
		equipmentDescription = selectedEquipment.description;
		equipmentCondition = selectedEquipment.condition;
	}

	async function addEquipment() {
		await postApiEquipment({
			body: {
				name: newEquipmentName,
				description: newEquipmentDescription,
				condition: newEquipmentCondition
			},
			throwOnError: true
		});
		newEquipmentName = '';
		newEquipmentDescription = '';
		newEquipmentCondition = '';
		message = 'Equipment added.';
		await loadEquipment();
	}

	async function saveEquipment() {
		if (!selectedEquipment) return;
		selectedEquipment = (
			await putApiEquipmentById({
				path: { id: Number(selectedEquipment.id) },
				body: { name: equipmentName, description: equipmentDescription, condition: equipmentCondition },
				throwOnError: true
			})
		).data;
		message = 'Equipment updated.';
		await loadEquipment();
	}

	async function addBorrower() {
		await postApiBorrowers({
			body: { name: borrowerName, email: borrowerEmail },
			throwOnError: true
		});
		borrowerName = '';
		borrowerEmail = '';
		message = 'Borrower added.';
		await loadBorrowers();
	}

	async function showBorrower(id: number) {
		selectedBorrower = (await getApiBorrowersById({ path: { id }, throwOnError: true })).data;
	}

	async function addLoan() {
		await postApiLoans({
			body: {
				equipmentId: Number(loanEquipmentId),
				borrowerId: Number(loanBorrowerId),
				dueAt: new Date(loanDueAt).toISOString()
			},
			throwOnError: true
		});
		loanEquipmentId = '';
		loanBorrowerId = '';
		loanDueAt = '';
		message = 'Equipment checked out.';
		await loadLoans();
	}

	async function showLoan(id: number) {
		selectedLoan = (await getApiLoansById({ path: { id }, throwOnError: true })).data;
	}

	async function returnLoan(id: number) {
		selectedLoan = (await postApiLoansByIdReturn({ path: { id }, throwOnError: true })).data;
		message = 'Equipment returned.';
		await loadLoans();
	}
</script>

<svelte:head>
	<title>GearKeeper</title>
</svelte:head>

<h1>GearKeeper</h1>

{#if busy}
	<p>Loading...</p>
{/if}
{#if error}
	<p role="alert">{error}</p>
{/if}
{#if message}
	<p role="status">{message}</p>
{/if}

<section>
	<h2>Check out equipment</h2>
	<form
		onsubmit={(event) => {
			event.preventDefault();
			void run(addLoan);
		}}
	>
		<label>
			Who is borrowing?
			<select bind:value={loanBorrowerId} required>
				<option value="">Choose a borrower</option>
				{#each borrowers as borrower (borrower.id)}
					<option value={String(borrower.id)}>{borrower.name}</option>
				{/each}
			</select>
		</label>
		<label>
			What are they borrowing?
			<select bind:value={loanEquipmentId} required>
				<option value="">Choose available equipment</option>
				{#each availableEquipment as item (item.id)}
					<option value={String(item.id)}>{item.name}</option>
				{/each}
			</select>
		</label>
		<label>Due date and time <input type="datetime-local" bind:value={loanDueAt} required /></label>
		<button type="submit" disabled={busy}>Check out</button>
	</form>
	{#if borrowers.length === 0}<p>Add a borrower below to create a loan.</p>{/if}
	{#if availableEquipment.length === 0}<p>No equipment is currently available.</p>{/if}
</section>

<section>
	<h2>Loans</h2>
	<button type="button" disabled={busy} onclick={() => run(loadLoans)}>Refresh loans</button>
	<ul>
		{#each loans as loan (loan.id)}
			<li>
				{borrowerNameFor(loan.borrowerId)} borrowed {equipmentNameFor(loan.equipmentId)} — {loan.status}
				<button
					type="button"
					disabled={busy}
					aria-label="View loan for {equipmentNameFor(loan.equipmentId)} borrowed by {borrowerNameFor(loan.borrowerId)}"
					onclick={() => run(() => showLoan(Number(loan.id)))}
				>
					View loan
				</button>
			</li>
		{/each}
	</ul>
	{#if selectedLoan}
		<h3>Loan details</h3>
		<p>{borrowerNameFor(selectedLoan.borrowerId)} borrowed {equipmentNameFor(selectedLoan.equipmentId)}</p>
		<p>Checked out: {selectedLoan.checkedOutAt}</p>
		<p>Due: {selectedLoan.dueAt}</p>
		<p>Status: {selectedLoan.status}</p>
		{#if selectedLoan.returnedAt}
			<p>Returned: {selectedLoan.returnedAt}</p>
		{:else}
			<button type="button" disabled={busy} onclick={() => run(() => returnLoan(Number(selectedLoan?.id)))}>
				Return equipment
			</button>
		{/if}
	{/if}
</section>

<section>
	<h2>Equipment</h2>
	<button type="button" disabled={busy} onclick={() => run(loadEquipment)}>Refresh equipment</button>
	<ul>
		{#each equipment as item (item.id)}
			<li>
				{item.name} — {item.condition}
				<button
					type="button"
					disabled={busy}
					aria-label="Edit {item.name}"
					onclick={() => run(() => showEquipment(Number(item.id)))}
				>Edit</button>
			</li>
		{/each}
	</ul>
	{#if selectedEquipment}
		<h3>Edit {selectedEquipment.name}</h3>
		<form
			onsubmit={(event) => {
				event.preventDefault();
				void run(saveEquipment);
			}}
		>
			<label>Name <input bind:value={equipmentName} required maxlength="200" /></label>
			<label>Description <input bind:value={equipmentDescription} required maxlength="1000" /></label>
			<label>Condition <input bind:value={equipmentCondition} required maxlength="100" /></label>
			<button type="submit" disabled={busy}>Save changes</button>
			<button type="button" disabled={busy} onclick={() => (selectedEquipment = null)}>Cancel</button>
		</form>
	{/if}
	<h3>Add equipment</h3>
	<form
		onsubmit={(event) => {
			event.preventDefault();
			void run(addEquipment);
		}}
	>
		<label>Name <input bind:value={newEquipmentName} required maxlength="200" /></label>
		<label>Description <input bind:value={newEquipmentDescription} required maxlength="1000" /></label>
		<label>Condition <input bind:value={newEquipmentCondition} required maxlength="100" /></label>
		<button type="submit" disabled={busy}>Add equipment</button>
	</form>
</section>

<section>
	<h2>Borrowers</h2>
	<button type="button" disabled={busy} onclick={() => run(loadBorrowers)}>Refresh borrowers</button>
	<ul>
		{#each borrowers as borrower (borrower.id)}
			<li>
				{borrower.name}
				<button
					type="button"
					disabled={busy}
					aria-label="View {borrower.name}"
					onclick={() => run(() => showBorrower(Number(borrower.id)))}
				>View details</button>
			</li>
		{/each}
	</ul>
	{#if selectedBorrower}
		<p>{selectedBorrower.name} — {selectedBorrower.email}</p>
	{/if}
	<h3>Add borrower</h3>
	<form
		onsubmit={(event) => {
			event.preventDefault();
			void run(addBorrower);
		}}
	>
		<label>Name <input bind:value={borrowerName} required maxlength="200" /></label>
		<label>Email <input type="email" bind:value={borrowerEmail} required maxlength="254" /></label>
		<button type="submit" disabled={busy}>Add borrower</button>
	</form>
</section>

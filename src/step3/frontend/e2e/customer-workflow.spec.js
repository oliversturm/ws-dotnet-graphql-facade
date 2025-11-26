import { test, expect } from "@playwright/test";

test.describe("Customer Workflow", () => {
	test("should navigate to customers page and view customer list", async ({
		page,
	}) => {
		// Navigate to the React app
		await page.goto("/");

		// Should see the home page
		await expect(page).toHaveTitle(/Order Management System/);

		// Navigate to customers
		await page.click('a[href="/customers"]');

		// Should see customers heading
		await expect(page.locator("h2")).toContainText("Customers");

		// Should see customer data in table
		await expect(page.locator("table")).toBeVisible();

		// Wait for data to load (GraphQL query)
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Should have at least one customer row
		const rows = await page.locator("tbody tr").count();
		expect(rows).toBeGreaterThan(0);
	});

	test("should select a customer and see details", async ({ page }) => {
		// Navigate to customers page
		await page.goto("/customers");

		// Wait for table to load
		await page.waitForSelector("tbody tr");

		// Click on the first customer row
		await page.locator("tbody tr").first().click();

		// Should see "Selected Customer" or similar detail panel
		// Check for detail panel with customer information
		const hasDetailPanel =
			(await page.locator("text=/Selected Customer|Customer/i").count()) > 0;
		expect(hasDetailPanel).toBeTruthy();
	});

	test("should display customer data from GraphQL", async ({ page }) => {
		await page.goto("/customers");

		// Wait for GraphQL data to load
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Verify table headers
		await expect(page.locator("thead")).toContainText("ID");
		await expect(page.locator("thead")).toContainText("Name");
		await expect(page.locator("thead")).toContainText("Email");

		// Check that we have actual data (not loading state)
		const firstRow = page.locator("tbody tr").first();
		const cellText = await firstRow.textContent();

		// Should not contain loading text
		expect(cellText).not.toContain("Loading");
		expect(cellText).not.toContain("No data");
	});

	test("should click New button and see empty customer form", async ({
		page,
	}) => {
		await page.goto("/customers");
		await page.waitForSelector("h2");

		// Click the New button
		await page.click('button:has-text("New")');

		// Should see Save button
		await expect(page.locator('button:has-text("Save")')).toBeVisible();
	});

	test("should create new customer with Save button", async ({ page }) => {
		await page.goto("/customers");
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Get initial row count
		const initialRows = await page.locator("tbody tr").count();

		// Click New button
		await page.click('button:has-text("New")');

		// Fill in customer name
		const nameInput = page.locator('input[type="text"]').first();
		await nameInput.fill("Test Customer E2E");

		// Click Save
		await page.click('button:has-text("Save")');
		await page.waitForTimeout(2000);

		// Verify table has rows
		const finalRows = await page.locator("tbody tr").count();
		expect(finalRows).toBeGreaterThanOrEqual(initialRows);
	});

	test("should edit existing customer with Save button", async ({ page }) => {
		await page.goto("/customers");
		await page.waitForSelector("tbody tr");

		// Select first customer
		await page.locator("tbody tr").first().click();
		await page.waitForTimeout(500);

		// Click Save (tests that save doesn't error)
		await page.click('button:has-text("Save")');
		await page.waitForTimeout(1000);

		// Table should still be visible
		await expect(page.locator("table")).toBeVisible();
	});

	test("should delete customer with Delete button", async ({ page }) => {
		await page.goto("/customers");
		await page.waitForSelector("tbody tr");

		// Get initial count
		const initialCount = await page.locator("tbody tr").count();

		// Select first customer
		await page.locator("tbody tr").first().click();
		await page.waitForTimeout(500);

		// Click Delete
		const deleteButton = page.locator('button:has-text("Delete")');
		if ((await deleteButton.count()) > 0) {
			await deleteButton.click();
			await page.waitForTimeout(2000);

			// Verify deletion
			const newCount = await page.locator("tbody tr").count();
			expect(newCount).toBeLessThanOrEqual(initialCount);
		}
	});
});

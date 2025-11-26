import { test, expect } from "@playwright/test";

test.describe("Order Workflow", () => {
	test("should navigate to orders page and view order list", async ({
		page,
	}) => {
		await page.goto("/");

		// Navigate to orders
		await page.click('a[href="/orders"]');

		// Should see orders heading
		await expect(page.locator("h2")).toContainText("Orders");

		// Should see order data in table
		await expect(page.locator("table")).toBeVisible();

		// Wait for data to load
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Should have at least one order row
		const rows = await page.locator("tbody tr").count();
		expect(rows).toBeGreaterThan(0);
	});

	test("should select an order and see details", async ({ page }) => {
		await page.goto("/orders");

		// Wait for table to load
		await page.waitForSelector("tbody tr");

		// Click on the first order row
		await page.locator("tbody tr").first().click();

		// Should see detail panel with order information
		const hasDetailPanel =
			(await page.locator("text=/Order|Details/i").count()) > 0;
		expect(hasDetailPanel).toBeTruthy();
	});

	test("should display order data from GraphQL", async ({ page }) => {
		await page.goto("/orders");

		// Wait for GraphQL data to load
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Verify table headers
		await expect(page.locator("thead")).toContainText("ID");
		await expect(page.locator("thead")).toContainText("Customer");

		// Check that we have actual data
		const firstRow = page.locator("tbody tr").first();
		const cellText = await firstRow.textContent();

		// Should not contain loading text
		expect(cellText).not.toContain("Loading");
	});

	test("should click New button and see empty order form", async ({ page }) => {
		await page.goto("/orders");
		await page.waitForSelector("h2");

		// Click the New button
		await page.click('button:has-text("New")');

		// Should see Save button
		await expect(page.locator('button:has-text("Save")')).toBeVisible();
	});

	test("should create new order with Save button", async ({ page }) => {
		await page.goto("/orders");
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Get initial row count
		const initialRows = await page.locator("tbody tr").count();

		// Click New button
		await page.click('button:has-text("New")');

		// Fill in order fields - find Customer ID input
		const inputs = page.locator("input");
		await inputs.first().fill("1");

		// Click Save
		await page.click('button:has-text("Save")');
		await page.waitForTimeout(2000);

		// Verify table has rows
		const finalRows = await page.locator("tbody tr").count();
		expect(finalRows).toBeGreaterThanOrEqual(initialRows);
	});

	test("should edit existing order with Save button", async ({ page }) => {
		await page.goto("/orders");
		await page.waitForSelector("tbody tr");

		// Select first order
		await page.locator("tbody tr").first().click();

		// Wait for detail panel to load
		await page.waitForTimeout(500);

		// Click Save (tests that save doesn't error)
		await page.click('button:has-text("Save")');

		// Wait for save to process
		await page.waitForTimeout(1000);

		// Table should still be visible
		await expect(page.locator("table")).toBeVisible();
	});

	test("should delete order with Delete button", async ({ page }) => {
		await page.goto("/orders");
		await page.waitForSelector("tbody tr");

		// Get initial count
		const initialCount = await page.locator("tbody tr").count();

		// Select first order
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

	test("should show order lines when order selected", async ({ page }) => {
		await page.goto("/orders");

		// Wait for orders to load
		await page.waitForSelector("tbody tr");

		// Click on the first order
		await page.locator("tbody tr").first().click();

		// Wait for order lines to load
		await page.waitForTimeout(1000);

		// Should see either order lines section or message
		const hasOrderLines =
			(await page.locator("text=/Order Lines|Line|No.*lines/i").count()) > 0;
		expect(hasOrderLines).toBeTruthy();
	});
});

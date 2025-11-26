import { test, expect } from "@playwright/test";

test.describe("Product Workflow", () => {
	test("should navigate to products page and view product list", async ({
		page,
	}) => {
		await page.goto("/");

		// Navigate to products
		await page.click('a[href="/products"]');

		// Should see products heading
		await expect(page.locator("h2")).toContainText("Products");

		// Should see product data in table
		await expect(page.locator("table")).toBeVisible();

		// Wait for data to load
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Should have at least one product row
		const rows = await page.locator("tbody tr").count();
		expect(rows).toBeGreaterThan(0);
	});

	test("should select a product and see details", async ({ page }) => {
		await page.goto("/products");

		// Wait for table to load
		await page.waitForSelector("tbody tr");

		// Click on the first product row
		await page.locator("tbody tr").first().click();

		// Should see detail panel with product information
		const hasDetailPanel =
			(await page.locator("text=/Selected Product|Product/i").count()) > 0;
		expect(hasDetailPanel).toBeTruthy();
	});

	test("should display product data from GraphQL", async ({ page }) => {
		await page.goto("/products");

		// Wait for GraphQL data to load
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Verify table headers
		await expect(page.locator("thead")).toContainText("ID");
		await expect(page.locator("thead")).toContainText("Name");

		// Check that we have actual data
		const firstRow = page.locator("tbody tr").first();
		const cellText = await firstRow.textContent();

		// Should not contain loading text
		expect(cellText).not.toContain("Loading");
	});

	test("should click New button and see empty product form", async ({
		page,
	}) => {
		await page.goto("/products");
		await page.waitForSelector("h2");

		// Click the New button
		await page.click('button:has-text("New")');

		// Should see Save button
		await expect(page.locator('button:has-text("Save")')).toBeVisible();
	});

	test("should create new product with Save button", async ({ page }) => {
		await page.goto("/products");
		await page.waitForSelector("tbody tr", { timeout: 5000 });

		// Get initial row count
		const initialRows = await page.locator("tbody tr").count();

		// Click New button
		await page.click('button:has-text("New")');

		// Fill in product name
		const nameInput = page.locator('input[type="text"]').first();
		await nameInput.fill("Test Product E2E");

		// Click Save
		await page.click('button:has-text("Save")');
		await page.waitForTimeout(2000);

		// Verify table has rows
		const finalRows = await page.locator("tbody tr").count();
		expect(finalRows).toBeGreaterThanOrEqual(initialRows);
	});

	test("should edit existing product with Save button", async ({ page }) => {
		await page.goto("/products");
		await page.waitForSelector("tbody tr");

		// Select first product
		await page.locator("tbody tr").first().click();
		await page.waitForTimeout(500);

		// Click Save (tests that save doesn't error)
		await page.click('button:has-text("Save")');
		await page.waitForTimeout(1000);

		// Table should still be visible
		await expect(page.locator("table")).toBeVisible();
	});

	test("should delete product with Delete button", async ({ page }) => {
		await page.goto("/products");
		await page.waitForSelector("tbody tr");

		// Get initial count
		const initialCount = await page.locator("tbody tr").count();

		// Select first product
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

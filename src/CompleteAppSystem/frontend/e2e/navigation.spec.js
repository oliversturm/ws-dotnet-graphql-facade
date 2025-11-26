import { test, expect } from "@playwright/test";

test.describe("Navigation", () => {
	test("should load the React application", async ({ page }) => {
		await page.goto("/");

		// Should see the main heading
		await expect(page.locator("h1")).toContainText("Order Management System");

		// Should see the instruction text on home page
		await expect(page.locator("body")).toContainText("Select a section from the menu above");
	});

	test("should navigate between main sections", async ({ page }) => {
		await page.goto("/");

		// Navigate to each main section
		const sections = [
			{ link: "/customers", heading: "Customers" },
			{ link: "/products", heading: "Products" },
			{ link: "/orders", heading: "Orders" },
		];

		for (const section of sections) {
			// Click navigation link
			await page.click(`a[href="${section.link}"]`);

			// Verify heading
			await expect(page.locator("h2")).toContainText(section.heading);

			// Should see a table (all sections use DataGrid)
			await expect(page.locator("table")).toBeVisible();
		}
	});

	test("should handle navigation to home", async ({ page }) => {
		// Start at a different page
		await page.goto("/customers");

		// Click home/logo link (look for link to "/")
		await page.click('a[href="/"]');

		// Should see home page
		await expect(page.locator("h1")).toContainText("Order Management System");
	});
});

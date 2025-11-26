import { describe, it, expect, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import Pagination from "./Pagination";

describe("Pagination Component", () => {
	it("should not render when there is only one page or less", () => {
		const { container } = render(
			<Pagination
				currentPage={0}
				totalCount={10}
				pageSize={20}
				onPageChange={() => {}}
			/>,
		);

		expect(container.firstChild).toBeNull();
	});

	it("should render pagination controls when there are multiple pages", () => {
		render(
			<Pagination
				currentPage={0}
				totalCount={50}
				pageSize={10}
				onPageChange={() => {}}
			/>,
		);

		expect(screen.getAllByText("Previous")).toHaveLength(2); // Mobile and desktop versions
		expect(screen.getAllByText("Next")).toHaveLength(2);
		expect(screen.getByText(/Showing page/)).toBeInTheDocument();
	});

	it("should display correct page information", () => {
		const { container } = render(
			<Pagination
				currentPage={2}
				totalCount={50}
				pageSize={10}
				onPageChange={() => {}}
			/>,
		);

		// Check that page numbers are displayed
		expect(screen.getByText("3")).toBeInTheDocument();
		expect(screen.getByText("5")).toBeInTheDocument();
		expect(screen.getByText(/Showing page/)).toBeInTheDocument();
	});

	it("should disable Previous button on first page", () => {
		render(
			<Pagination
				currentPage={0}
				totalCount={50}
				pageSize={10}
				onPageChange={() => {}}
			/>,
		);

		const previousButtons = screen.getAllByText("Previous");
		previousButtons.forEach((button) => {
			expect(button).toBeDisabled();
		});
	});

	it("should disable Next button on last page", () => {
		render(
			<Pagination
				currentPage={4}
				totalCount={50}
				pageSize={10}
				onPageChange={() => {}}
			/>,
		);

		const nextButtons = screen.getAllByText("Next");
		nextButtons.forEach((button) => {
			expect(button).toBeDisabled();
		});
	});

	it("should call onPageChange with correct page number when clicking Next", async () => {
		const user = userEvent.setup();
		const onPageChange = vi.fn();

		render(
			<Pagination
				currentPage={1}
				totalCount={50}
				pageSize={10}
				onPageChange={onPageChange}
			/>,
		);

		const nextButtons = screen.getAllByText("Next");
		await user.click(nextButtons[0]);

		expect(onPageChange).toHaveBeenCalledWith(2);
	});

	it("should call onPageChange with correct page number when clicking Previous", async () => {
		const user = userEvent.setup();
		const onPageChange = vi.fn();

		render(
			<Pagination
				currentPage={2}
				totalCount={50}
				pageSize={10}
				onPageChange={onPageChange}
			/>,
		);

		const previousButtons = screen.getAllByText("Previous");
		await user.click(previousButtons[0]);

		expect(onPageChange).toHaveBeenCalledWith(1);
	});

	it("should calculate total pages correctly", () => {
		const { container } = render(
			<Pagination
				currentPage={0}
				totalCount={47}
				pageSize={10}
				onPageChange={() => {}}
			/>,
		);

		// 47 items with page size 10 = 5 pages
		expect(screen.getByText("1")).toBeInTheDocument();
		expect(screen.getByText("5")).toBeInTheDocument();
		expect(screen.getByText(/Showing page/)).toBeInTheDocument();
	});
});

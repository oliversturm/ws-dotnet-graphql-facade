import { describe, it, expect, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import DataGrid from "./DataGrid";

describe("DataGrid Component", () => {
	const mockColumns = [
		{ key: "id", label: "ID" },
		{ key: "name", label: "Name" },
		{ key: "email", label: "Email" },
	];

	const mockData = [
		{ id: 1, name: "John Doe", email: "john@example.com" },
		{ id: 2, name: "Jane Smith", email: "jane@example.com" },
		{ id: 3, name: "Bob Johnson", email: "bob@example.com" },
	];

	it("should display loading state", () => {
		render(
			<DataGrid
				data={[]}
				columns={mockColumns}
				selectedId={null}
				onSelect={() => {}}
				loading={true}
			/>,
		);

		expect(screen.getByText("Loading...")).toBeInTheDocument();
	});

	it("should display no data message when data is empty", () => {
		render(
			<DataGrid
				data={[]}
				columns={mockColumns}
				selectedId={null}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		expect(screen.getByText("No data available")).toBeInTheDocument();
	});

	it("should render table with correct headers", () => {
		render(
			<DataGrid
				data={mockData}
				columns={mockColumns}
				selectedId={null}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		expect(screen.getByText("ID")).toBeInTheDocument();
		expect(screen.getByText("Name")).toBeInTheDocument();
		expect(screen.getByText("Email")).toBeInTheDocument();
	});

	it("should render all data rows", () => {
		render(
			<DataGrid
				data={mockData}
				columns={mockColumns}
				selectedId={null}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		expect(screen.getByText("John Doe")).toBeInTheDocument();
		expect(screen.getByText("Jane Smith")).toBeInTheDocument();
		expect(screen.getByText("Bob Johnson")).toBeInTheDocument();
		expect(screen.getByText("john@example.com")).toBeInTheDocument();
		expect(screen.getByText("jane@example.com")).toBeInTheDocument();
		expect(screen.getByText("bob@example.com")).toBeInTheDocument();
	});

	it("should highlight selected row", () => {
		const { container } = render(
			<DataGrid
				data={mockData}
				columns={mockColumns}
				selectedId={2}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		// Find the row with Jane Smith (id: 2)
		const rows = container.querySelectorAll("tbody tr");
		expect(rows[1]).toHaveClass("bg-blue-50");
	});

	it("should call onSelect when row is clicked", async () => {
		const user = userEvent.setup();
		const onSelect = vi.fn();

		render(
			<DataGrid
				data={mockData}
				columns={mockColumns}
				selectedId={null}
				onSelect={onSelect}
				loading={false}
			/>,
		);

		const johnRow = screen.getByText("John Doe").closest("tr");
		await user.click(johnRow);

		expect(onSelect).toHaveBeenCalledWith(mockData[0]);
	});

	it("should use custom render function when provided", () => {
		const columnsWithRender = [
			{ key: "id", label: "ID" },
			{
				key: "name",
				label: "Name",
				render: (value) => `Mr/Ms ${value}`,
			},
		];

		render(
			<DataGrid
				data={mockData}
				columns={columnsWithRender}
				selectedId={null}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		expect(screen.getByText("Mr/Ms John Doe")).toBeInTheDocument();
		expect(screen.getByText("Mr/Ms Jane Smith")).toBeInTheDocument();
	});

	it("should handle null data gracefully", () => {
		render(
			<DataGrid
				data={null}
				columns={mockColumns}
				selectedId={null}
				onSelect={() => {}}
				loading={false}
			/>,
		);

		expect(screen.getByText("No data available")).toBeInTheDocument();
	});
});

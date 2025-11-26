import { describe, it, expect, vi } from "vitest";
import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import DetailPanel from "./DetailPanel";

describe("DetailPanel Component", () => {
	const mockFields = [
		{ key: "id", label: "ID", readOnly: true },
		{ key: "name", label: "Name", type: "text" },
		{ key: "description", label: "Description", type: "textarea", rows: 4 },
		{ key: "price", label: "Price", type: "number", step: "0.01" },
		{ key: "active", label: "Active", type: "checkbox" },
		{
			key: "category",
			label: "Category",
			type: "select",
			options: [
				{ value: "electronics", label: "Electronics" },
				{ value: "books", label: "Books" },
				{ value: "clothing", label: "Clothing" },
			],
		},
	];

	const mockData = {
		id: "123",
		name: "Test Product",
		description: "Test description",
		price: 19.99,
		active: true,
		category: "electronics",
	};

	describe("No Data State", () => {
		it("should display message when no data is provided", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={null}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			expect(screen.getByText("Product Details")).toBeInTheDocument();
			expect(
				screen.getByText("Select a row to view details"),
			).toBeInTheDocument();
		});

		it("should show New button when no data", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={null}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const newButtons = screen.getAllByText("New");
			expect(newButtons.length).toBe(1);
		});

		it("should call onNew when New button is clicked in no-data state", async () => {
			const user = userEvent.setup();
			const onNew = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={null}
					onChange={() => {}}
					onSave={() => {}}
					onNew={onNew}
				/>,
			);

			await user.click(screen.getByText("New"));
			expect(onNew).toHaveBeenCalledTimes(1);
		});
	});

	describe("With Data State", () => {
		it("should render title and all field labels", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			expect(screen.getByText("Product Details")).toBeInTheDocument();
			expect(screen.getByText("ID")).toBeInTheDocument();
			expect(screen.getByText("Name")).toBeInTheDocument();
			expect(screen.getByText("Description")).toBeInTheDocument();
			expect(screen.getByText("Price")).toBeInTheDocument();
			expect(screen.getByText("Active")).toBeInTheDocument();
			expect(screen.getByText("Category")).toBeInTheDocument();
		});

		it("should display read-only field as text", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			// ID field should be read-only and display the value
			const idValue = screen.getByText("123");
			expect(idValue).toBeInTheDocument();
			expect(idValue.tagName).toBe("DIV");
		});

		it("should render text input with correct value", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const nameInput = screen.getByDisplayValue("Test Product");
			expect(nameInput).toBeInTheDocument();
			expect(nameInput.tagName).toBe("INPUT");
			expect(nameInput.type).toBe("text");
		});

		it("should render textarea with correct value", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const descriptionInput = screen.getByDisplayValue("Test description");
			expect(descriptionInput).toBeInTheDocument();
			expect(descriptionInput.tagName).toBe("TEXTAREA");
			expect(descriptionInput.rows).toBe(4);
		});

		it("should render number input with correct value", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const priceInput = screen.getByDisplayValue("19.99");
			expect(priceInput).toBeInTheDocument();
			expect(priceInput.type).toBe("number");
			expect(priceInput.step).toBe("0.01");
		});

		it("should render checkbox with correct checked state", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const activeCheckbox = screen.getByRole("checkbox");
			expect(activeCheckbox).toBeInTheDocument();
			expect(activeCheckbox.checked).toBe(true);
		});

		it("should render select with correct value", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const categorySelect = screen.getByDisplayValue("Electronics");
			expect(categorySelect).toBeInTheDocument();
			expect(categorySelect.tagName).toBe("SELECT");
		});

		it("should render all select options", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			expect(screen.getByText("Electronics")).toBeInTheDocument();
			expect(screen.getByText("Books")).toBeInTheDocument();
			expect(screen.getByText("Clothing")).toBeInTheDocument();
		});
	});

	describe("User Interactions", () => {
		it("should call onChange when text input changes", async () => {
			const user = userEvent.setup();
			const onChange = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={onChange}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const nameInput = screen.getByDisplayValue("Test Product");
			await user.type(nameInput, "X");

			// Should be called with the appended character
			expect(onChange).toHaveBeenCalledWith("name", "Test ProductX");
		});

		it("should call onChange when textarea changes", async () => {
			const user = userEvent.setup();
			const onChange = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={onChange}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const descriptionInput = screen.getByDisplayValue("Test description");
			await user.type(descriptionInput, "!");

			expect(onChange).toHaveBeenCalledWith("description", "Test description!");
		});

		it("should call onChange with number when number input changes", async () => {
			const user = userEvent.setup();
			const onChange = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={onChange}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const priceInput = screen.getByDisplayValue("19.99");
			await user.type(priceInput, "5");

			// Should parse to float - appending "5" to "19.99" gives "19.995"
			expect(onChange).toHaveBeenCalledWith("price", 19.995);
		});

		it("should call onChange when checkbox is toggled", async () => {
			const user = userEvent.setup();
			const onChange = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={onChange}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const activeCheckbox = screen.getByRole("checkbox");
			await user.click(activeCheckbox);

			expect(onChange).toHaveBeenCalledWith("active", false);
		});

		it("should call onChange when select value changes", async () => {
			const user = userEvent.setup();
			const onChange = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={onChange}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const categorySelect = screen.getByDisplayValue("Electronics");
			await user.selectOptions(categorySelect, "books");

			expect(onChange).toHaveBeenCalledWith("category", "books");
		});
	});

	describe("Button Actions", () => {
		it("should render New, Save buttons when data is present", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			expect(screen.getByText("New")).toBeInTheDocument();
			expect(screen.getByText("Save")).toBeInTheDocument();
		});

		it("should call onNew when New button is clicked", async () => {
			const user = userEvent.setup();
			const onNew = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={onNew}
				/>,
			);

			await user.click(screen.getByText("New"));
			expect(onNew).toHaveBeenCalledTimes(1);
		});

		it("should call onSave when Save button is clicked", async () => {
			const user = userEvent.setup();
			const onSave = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={onSave}
					onNew={() => {}}
				/>,
			);

			await user.click(screen.getByText("Save"));
			expect(onSave).toHaveBeenCalledTimes(1);
		});

		it("should render Delete button when onDelete is provided", () => {
			const onDelete = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
					onDelete={onDelete}
				/>,
			);

			expect(screen.getByText("Delete")).toBeInTheDocument();
		});

		it("should not render Delete button when onDelete is not provided", () => {
			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			expect(screen.queryByText("Delete")).not.toBeInTheDocument();
		});

		it("should call onDelete when Delete button is clicked", async () => {
			const user = userEvent.setup();
			const onDelete = vi.fn();

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={mockData}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
					onDelete={onDelete}
				/>,
			);

			await user.click(screen.getByText("Delete"));
			expect(onDelete).toHaveBeenCalledTimes(1);
		});
	});

	describe("Edge Cases", () => {
		it("should handle empty string values in text inputs", () => {
			const dataWithEmpty = { ...mockData, name: "" };

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={dataWithEmpty}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			// Find input by placeholder or by looking for text inputs
			const inputs = screen.getAllByRole("textbox");
			const nameInput = inputs.find((input) => input.type === "text");
			expect(nameInput.value).toBe("");
		});

		it("should handle null values in fields", () => {
			const dataWithNull = { ...mockData, name: null };

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={dataWithNull}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			// Find input by looking for text inputs (excluding textarea)
			const inputs = screen.getAllByRole("textbox");
			const nameInput = inputs.find((input) => input.type === "text");
			expect(nameInput.value).toBe("");
		});

		it("should handle false value for checkbox", () => {
			const dataWithFalse = { ...mockData, active: false };

			render(
				<DetailPanel
					title="Product Details"
					fields={mockFields}
					data={dataWithFalse}
					onChange={() => {}}
					onSave={() => {}}
					onNew={() => {}}
				/>,
			);

			const activeCheckbox = screen.getByRole("checkbox");
			expect(activeCheckbox.checked).toBe(false);
		});
	});
});

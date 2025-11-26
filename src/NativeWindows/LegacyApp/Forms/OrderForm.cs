using System;
using System.Data;
using System.Windows.Forms;
using LegacyApp.DataAccess;

namespace LegacyApp.Forms
{
    public partial class OrderForm : Form
    {
        private DataTable _ordersTable;
        private DataTable _customersTable;
        private DataTable _productsTable;
        private DataTable _orderLinesTable;
        private bool _isNewRecord = false;
        private bool _isNewLine = false;

        public OrderForm()
        {
            InitializeComponent();
            this.Load += OrderForm_Load;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadProducts();
            LoadOrders();
        }

        private void LoadCustomers()
        {
            try
            {
                _customersTable = CustomerRepository.GetAll();
                cboCustomer.DataSource = _customersTable;
                cboCustomer.DisplayMember = "Name";
                cboCustomer.ValueMember = "CustomerId";
                cboCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading customers: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadProducts()
        {
            try
            {
                _productsTable = ProductRepository.GetAll();
                cboProduct.DataSource = _productsTable;
                cboProduct.DisplayMember = "Name";
                cboProduct.ValueMember = "ProductId";
                cboProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading products: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadOrders()
        {
            try
            {
                _ordersTable = OrderRepository.GetAll();
                dataGridView.DataSource = _ordersTable;

                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["OrderId"].HeaderText = "Order ID";
                    dataGridView.Columns["OrderId"].Width = 70;
                    dataGridView.Columns["CustomerId"].Visible = false;
                    dataGridView.Columns["CustomerName"].HeaderText = "Customer";
                    dataGridView.Columns["CustomerName"].Width = 150;
                    dataGridView.Columns["OrderDate"].Width = 120;
                    dataGridView.Columns["OrderDate"].DefaultCellStyle.Format = "g";
                    dataGridView.Columns["Status"].Width = 80;
                    dataGridView.Columns["TotalAmount"].Width = 100;
                    dataGridView.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                    dataGridView.Columns["ShippingAddress"].Visible = false;
                    dataGridView.Columns["Notes"].Visible = false;
                }

                ClearEditor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading orders: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadOrderLines(int orderId)
        {
            try
            {
                _orderLinesTable = OrderRepository.GetOrderLines(orderId);
                orderLineGridView.DataSource = _orderLinesTable;

                if (orderLineGridView.Columns.Count > 0)
                {
                    orderLineGridView.Columns["OrderLineId"].HeaderText = "Line ID";
                    orderLineGridView.Columns["OrderLineId"].Width = 60;
                    orderLineGridView.Columns["OrderId"].Visible = false;
                    orderLineGridView.Columns["ProductId"].Visible = false;
                    orderLineGridView.Columns["ProductName"].HeaderText = "Product";
                    orderLineGridView.Columns["ProductName"].Width = 200;
                    orderLineGridView.Columns["Quantity"].Width = 80;
                    orderLineGridView.Columns["UnitPrice"].Width = 100;
                    orderLineGridView.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                    orderLineGridView.Columns["LineTotal"].HeaderText = "Total";
                    orderLineGridView.Columns["LineTotal"].Width = 100;
                    orderLineGridView.Columns["LineTotal"].DefaultCellStyle.Format = "C2";
                }

                ClearLineEditor();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error loading order lines: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ClearOrderLines()
        {
            orderLineGridView.DataSource = null;
            ClearLineEditor();
        }

        private void ClearEditor()
        {
            txtOrderId.Text = "";
            cboCustomer.SelectedIndex = -1;
            dtpOrderDate.Value = DateTime.Now;
            cboStatus.SelectedIndex = 0;
            txtTotalAmount.Text = "";
            txtShippingAddress.Text = "";
            txtNotes.Text = "";
            _isNewRecord = false;
            ClearOrderLines();
        }

        private void ClearLineEditor()
        {
            txtOrderLineId.Text = "";
            cboProduct.SelectedIndex = -1;
            numQuantity.Value = 1;
            numUnitPrice.Value = 0;
            txtLineTotal.Text = "";
            _isNewLine = false;
        }

        private void LoadSelectedRecord()
        {
            if (dataGridView.CurrentRow == null)
            {
                ClearOrderLines();
                return;
            }

            var row = dataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
            {
                ClearOrderLines();
                return;
            }

            txtOrderId.Text = row["OrderId"].ToString();
            if (row["CustomerId"] != DBNull.Value)
            {
                cboCustomer.SelectedValue = row["CustomerId"];
            }
            if (row["OrderDate"] != DBNull.Value)
            {
                dtpOrderDate.Value = (DateTime)row["OrderDate"];
            }
            cboStatus.Text = row["Status"]?.ToString() ?? "Pending";
            txtTotalAmount.Text =
                row["TotalAmount"] != DBNull.Value
                    ? ((decimal)row["TotalAmount"]).ToString("C2")
                    : "";
            txtShippingAddress.Text = row["ShippingAddress"]?.ToString() ?? "";
            txtNotes.Text = row["Notes"]?.ToString() ?? "";
            _isNewRecord = false;

            // Load order lines for selected order
            if (int.TryParse(txtOrderId.Text, out int orderId))
            {
                LoadOrderLines(orderId);
            }
        }

        private void LoadSelectedLine()
        {
            if (orderLineGridView.CurrentRow == null)
                return;

            var row = orderLineGridView.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
                return;

            txtOrderLineId.Text = row["OrderLineId"].ToString();
            if (row["ProductId"] != DBNull.Value && cboProduct.ValueMember != "")
            {
                cboProduct.SelectedValue = row["ProductId"];
            }
            numQuantity.Value =
                row["Quantity"] != DBNull.Value ? (int)row["Quantity"] : 1;
            numUnitPrice.Value =
                row["UnitPrice"] != DBNull.Value ? (decimal)row["UnitPrice"] : 0;
            txtLineTotal.Text =
                row["LineTotal"] != DBNull.Value
                    ? ((decimal)row["LineTotal"]).ToString("C2")
                    : "";
            _isNewLine = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearEditor();
            _isNewRecord = true;
            cboCustomer.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a customer.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                var customerId = (int)cboCustomer.SelectedValue;
                var orderDate = dtpOrderDate.Value;
                var status = cboStatus.Text;
                var shippingAddress = txtShippingAddress.Text;
                var notes = txtNotes.Text;

                if (_isNewRecord)
                {
                    var newOrderId = OrderRepository.Insert(
                        customerId,
                        orderDate,
                        status,
                        shippingAddress,
                        notes
                    );

                    LoadOrders();

                    // Select the newly created order
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (
                            row.Cells["OrderId"].Value != null
                            && (int)row.Cells["OrderId"].Value == newOrderId
                        )
                        {
                            dataGridView.CurrentCell = row.Cells[0];
                            break;
                        }
                    }

                    MessageBox.Show(
                        "Order created successfully. You can now add order lines.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    if (!int.TryParse(txtOrderId.Text, out int orderId))
                    {
                        MessageBox.Show(
                            "Please select an order to update.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    OrderRepository.Update(
                        orderId,
                        customerId,
                        orderDate,
                        status,
                        shippingAddress,
                        notes
                    );

                    LoadOrders();
                    MessageBox.Show(
                        "Order saved successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving order: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderId.Text, out int orderId))
            {
                MessageBox.Show(
                    "Please select an order to delete.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete order #{orderId}? This will also delete all order lines.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    OrderRepository.Delete(orderId);
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error deleting order: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void btnNewLine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderId.Text) || _isNewRecord)
            {
                MessageBox.Show(
                    "Please save the order first before adding lines.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            ClearLineEditor();
            _isNewLine = true;
            cboProduct.Focus();
        }

        private void btnSaveLine_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderId.Text) || _isNewRecord)
            {
                MessageBox.Show(
                    "Please save the order first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (cboProduct.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a product.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                var orderId = int.Parse(txtOrderId.Text);
                var productId = (int)cboProduct.SelectedValue;
                var quantity = (int)numQuantity.Value;
                var unitPrice = numUnitPrice.Value;

                if (_isNewLine)
                {
                    OrderRepository.InsertOrderLine(orderId, productId, quantity, unitPrice);
                }
                else
                {
                    if (!int.TryParse(txtOrderLineId.Text, out int orderLineId))
                    {
                        MessageBox.Show(
                            "Please select an order line to update.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    OrderRepository.UpdateOrderLine(orderLineId, productId, quantity, unitPrice);
                }

                LoadOrderLines(orderId);

                // Reload orders to update total amount
                var currentOrderId = orderId;
                LoadOrders();

                // Reselect the order
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (
                        row.Cells["OrderId"].Value != null
                        && (int)row.Cells["OrderId"].Value == currentOrderId
                    )
                    {
                        dataGridView.CurrentCell = row.Cells[0];
                        break;
                    }
                }

                MessageBox.Show(
                    "Order line saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving order line: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDeleteLine_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtOrderLineId.Text, out int orderLineId))
            {
                MessageBox.Show(
                    "Please select an order line to delete.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var result = MessageBox.Show(
                "Are you sure you want to delete this order line?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    var orderId = int.Parse(txtOrderId.Text);
                    OrderRepository.DeleteOrderLine(orderLineId);
                    LoadOrderLines(orderId);

                    // Reload orders to update total amount
                    var currentOrderId = orderId;
                    LoadOrders();

                    // Reselect the order
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (
                            row.Cells["OrderId"].Value != null
                            && (int)row.Cells["OrderId"].Value == currentOrderId
                        )
                        {
                            dataGridView.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error deleting order line: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedRecord();
        }

        private void orderLineGridView_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedLine();
        }

        private void cboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-fill unit price from product
            if (
                cboProduct.SelectedValue != null
                && _productsTable != null
                && cboProduct.SelectedValue is int
            )
            {
                var productId = (int)cboProduct.SelectedValue;
                foreach (DataRow row in _productsTable.Rows)
                {
                    if ((int)row["ProductId"] == productId)
                    {
                        numUnitPrice.Value = (decimal)row["UnitPrice"];
                        break;
                    }
                }
            }
        }
    }
}

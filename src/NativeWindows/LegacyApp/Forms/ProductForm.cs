using System;
using System.Data;
using System.Windows.Forms;
using LegacyApp.DataAccess;

namespace LegacyApp.Forms
{
    public partial class ProductForm : Form
    {
        private DataTable _productsTable;
        private bool _isNewRecord = false;

        public ProductForm()
        {
            InitializeComponent();
            this.Load += ProductForm_Load;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _productsTable = ProductRepository.GetAll();
                dataGridView.DataSource = _productsTable;

                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["ProductId"].HeaderText = "ID";
                    dataGridView.Columns["ProductId"].Width = 50;
                    dataGridView.Columns["Name"].Width = 150;
                    dataGridView.Columns["Description"].Visible = false;
                    dataGridView.Columns["SKU"].Width = 100;
                    dataGridView.Columns["UnitPrice"].Width = 80;
                    dataGridView.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                    dataGridView.Columns["StockQuantity"].HeaderText = "Stock";
                    dataGridView.Columns["StockQuantity"].Width = 60;
                    dataGridView.Columns["Category"].Width = 100;
                    dataGridView.Columns["IsActive"].HeaderText = "Active";
                    dataGridView.Columns["IsActive"].Width = 50;
                }

                ClearEditor();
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

        private void ClearEditor()
        {
            txtProductId.Text = "";
            txtName.Text = "";
            txtDescription.Text = "";
            txtSKU.Text = "";
            numUnitPrice.Value = 0;
            numStockQuantity.Value = 0;
            txtCategory.Text = "";
            chkIsActive.Checked = true;
            _isNewRecord = false;
        }

        private void LoadSelectedRecord()
        {
            if (dataGridView.CurrentRow == null)
                return;

            var row = dataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
                return;

            txtProductId.Text = row["ProductId"].ToString();
            txtName.Text = row["Name"]?.ToString() ?? "";
            txtDescription.Text = row["Description"]?.ToString() ?? "";
            txtSKU.Text = row["SKU"]?.ToString() ?? "";
            numUnitPrice.Value =
                row["UnitPrice"] != DBNull.Value ? (decimal)row["UnitPrice"] : 0;
            numStockQuantity.Value =
                row["StockQuantity"] != DBNull.Value ? (int)row["StockQuantity"] : 0;
            txtCategory.Text = row["Category"]?.ToString() ?? "";
            chkIsActive.Checked =
                row["IsActive"] != DBNull.Value && (bool)row["IsActive"];
            _isNewRecord = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearEditor();
            _isNewRecord = true;
            txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                    "Name is required.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSKU.Text))
            {
                MessageBox.Show(
                    "SKU is required.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                if (_isNewRecord)
                {
                    ProductRepository.Insert(
                        txtName.Text,
                        txtDescription.Text,
                        txtSKU.Text,
                        numUnitPrice.Value,
                        (int)numStockQuantity.Value,
                        txtCategory.Text,
                        chkIsActive.Checked
                    );
                }
                else
                {
                    if (!int.TryParse(txtProductId.Text, out int productId))
                    {
                        MessageBox.Show(
                            "Please select a product to update.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    ProductRepository.Update(
                        productId,
                        txtName.Text,
                        txtDescription.Text,
                        txtSKU.Text,
                        numUnitPrice.Value,
                        (int)numStockQuantity.Value,
                        txtCategory.Text,
                        chkIsActive.Checked
                    );
                }

                LoadData();
                MessageBox.Show(
                    "Product saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving product: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int productId))
            {
                MessageBox.Show(
                    "Please select a product to delete.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete product '{txtName.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    ProductRepository.Delete(productId);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error deleting product: {ex.Message}",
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
    }
}

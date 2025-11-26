using System;
using System.Data;
using System.Windows.Forms;
using LegacyApp.DataAccess;

namespace LegacyApp.Forms
{
    public partial class CustomerForm : Form
    {
        private DataTable _customersTable;
        private bool _isNewRecord = false;

        public CustomerForm()
        {
            InitializeComponent();
            this.Load += CustomerForm_Load;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _customersTable = CustomerRepository.GetAll();
                dataGridView.DataSource = _customersTable;

                // Configure grid columns
                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["CustomerId"].HeaderText = "ID";
                    dataGridView.Columns["CustomerId"].Width = 50;
                    dataGridView.Columns["Name"].Width = 150;
                    dataGridView.Columns["Email"].Width = 180;
                    dataGridView.Columns["Phone"].Visible = false;
                    dataGridView.Columns["Address"].Visible = false;
                    dataGridView.Columns["City"].Width = 100;
                    dataGridView.Columns["Country"].Width = 100;
                    dataGridView.Columns["CreatedDate"].Visible = false;
                }

                ClearEditor();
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

        private void ClearEditor()
        {
            txtCustomerId.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            txtCountry.Text = "";
            _isNewRecord = false;
        }

        private void LoadSelectedRecord()
        {
            if (dataGridView.CurrentRow == null)
                return;

            var row = dataGridView.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
                return;

            txtCustomerId.Text = row["CustomerId"].ToString();
            txtName.Text = row["Name"]?.ToString() ?? "";
            txtEmail.Text = row["Email"]?.ToString() ?? "";
            txtPhone.Text = row["Phone"]?.ToString() ?? "";
            txtAddress.Text = row["Address"]?.ToString() ?? "";
            txtCity.Text = row["City"]?.ToString() ?? "";
            txtCountry.Text = row["Country"]?.ToString() ?? "";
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

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show(
                    "Email is required.",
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
                    CustomerRepository.Insert(
                        txtName.Text,
                        txtEmail.Text,
                        txtPhone.Text,
                        txtAddress.Text,
                        txtCity.Text,
                        txtCountry.Text
                    );
                }
                else
                {
                    if (!int.TryParse(txtCustomerId.Text, out int customerId))
                    {
                        MessageBox.Show(
                            "Please select a customer to update.",
                            "Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    CustomerRepository.Update(
                        customerId,
                        txtName.Text,
                        txtEmail.Text,
                        txtPhone.Text,
                        txtAddress.Text,
                        txtCity.Text,
                        txtCountry.Text
                    );
                }

                LoadData();
                MessageBox.Show(
                    "Customer saved successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error saving customer: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int customerId))
            {
                MessageBox.Show(
                    "Please select a customer to delete.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete customer '{txtName.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    CustomerRepository.Delete(customerId);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error deleting customer: {ex.Message}",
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

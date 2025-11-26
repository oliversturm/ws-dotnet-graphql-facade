using System;
using System.Windows.Forms;

namespace LegacyApp.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void customersToolStripButton_Click(object sender, EventArgs e)
        {
            ShowChildForm<CustomerForm>();
        }

        private void productsToolStripButton_Click(object sender, EventArgs e)
        {
            ShowChildForm<ProductForm>();
        }

        private void ordersToolStripButton_Click(object sender, EventArgs e)
        {
            ShowChildForm<OrderForm>();
        }

        private void ShowChildForm<T>()
            where T : Form, new()
        {
            foreach (Form child in MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            var form = new T { MdiParent = this };
            form.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

namespace LegacyApp.Forms
{
    partial class OrderForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.btnNew = new System.Windows.Forms.ToolStripButton();
            this.btnSave = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnNewLine = new System.Windows.Forms.ToolStripButton();
            this.btnSaveLine = new System.Windows.Forms.ToolStripButton();
            this.btnDeleteLine = new System.Windows.Forms.ToolStripButton();
            this.mainSplitContainer = new System.Windows.Forms.SplitContainer();
            this.orderSplitContainer = new System.Windows.Forms.SplitContainer();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.editorPanel = new System.Windows.Forms.Panel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtShippingAddress = new System.Windows.Forms.TextBox();
            this.lblShippingAddress = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtOrderId = new System.Windows.Forms.TextBox();
            this.lblOrderId = new System.Windows.Forms.Label();
            this.orderLineSplitContainer = new System.Windows.Forms.SplitContainer();
            this.orderLineGridView = new System.Windows.Forms.DataGridView();
            this.orderLineEditorPanel = new System.Windows.Forms.Panel();
            this.lblLineTotal = new System.Windows.Forms.Label();
            this.txtLineTotal = new System.Windows.Forms.TextBox();
            this.lblUnitPrice = new System.Windows.Forms.Label();
            this.numUnitPrice = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblOrderLineId = new System.Windows.Forms.Label();
            this.txtOrderLineId = new System.Windows.Forms.TextBox();
            this.lblOrderLinesTitle = new System.Windows.Forms.Label();
            this.toolStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).BeginInit();
            this.mainSplitContainer.Panel1.SuspendLayout();
            this.mainSplitContainer.Panel2.SuspendLayout();
            this.mainSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderSplitContainer)).BeginInit();
            this.orderSplitContainer.Panel1.SuspendLayout();
            this.orderSplitContainer.Panel2.SuspendLayout();
            this.orderSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.editorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderLineSplitContainer)).BeginInit();
            this.orderLineSplitContainer.Panel1.SuspendLayout();
            this.orderLineSplitContainer.Panel2.SuspendLayout();
            this.orderLineSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderLineGridView)).BeginInit();
            this.orderLineEditorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            //
            // toolStrip
            //
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRefresh,
            this.btnNew,
            this.btnSave,
            this.btnDelete,
            this.toolStripSeparator1,
            this.btnNewLine,
            this.btnSaveLine,
            this.btnDeleteLine});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(984, 25);
            this.toolStrip.TabIndex = 0;
            //
            // btnRefresh
            //
            this.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(50, 22);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // btnNew
            //
            this.btnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(70, 22);
            this.btnNew.Text = "New Order";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            //
            // btnSave
            //
            this.btnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(71, 22);
            this.btnSave.Text = "Save Order";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(77, 22);
            this.btnDelete.Text = "Delete Order";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            //
            // btnNewLine
            //
            this.btnNewLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNewLine.Name = "btnNewLine";
            this.btnNewLine.Size = new System.Drawing.Size(57, 22);
            this.btnNewLine.Text = "New Line";
            this.btnNewLine.Click += new System.EventHandler(this.btnNewLine_Click);
            //
            // btnSaveLine
            //
            this.btnSaveLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSaveLine.Name = "btnSaveLine";
            this.btnSaveLine.Size = new System.Drawing.Size(58, 22);
            this.btnSaveLine.Text = "Save Line";
            this.btnSaveLine.Click += new System.EventHandler(this.btnSaveLine_Click);
            //
            // btnDeleteLine
            //
            this.btnDeleteLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDeleteLine.Name = "btnDeleteLine";
            this.btnDeleteLine.Size = new System.Drawing.Size(64, 22);
            this.btnDeleteLine.Text = "Delete Line";
            this.btnDeleteLine.Click += new System.EventHandler(this.btnDeleteLine_Click);
            //
            // mainSplitContainer
            //
            this.mainSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainSplitContainer.Location = new System.Drawing.Point(0, 25);
            this.mainSplitContainer.Name = "mainSplitContainer";
            this.mainSplitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.mainSplitContainer.Panel1.Controls.Add(this.orderSplitContainer);
            this.mainSplitContainer.Panel2.Controls.Add(this.orderLineSplitContainer);
            this.mainSplitContainer.Size = new System.Drawing.Size(984, 536);
            this.mainSplitContainer.SplitterDistance = 268;
            this.mainSplitContainer.TabIndex = 1;
            //
            // orderSplitContainer
            //
            this.orderSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.orderSplitContainer.Name = "orderSplitContainer";
            this.orderSplitContainer.Panel1.Controls.Add(this.dataGridView);
            this.orderSplitContainer.Panel2.Controls.Add(this.editorPanel);
            this.orderSplitContainer.Size = new System.Drawing.Size(984, 268);
            this.orderSplitContainer.SplitterDistance = 650;
            this.orderSplitContainer.TabIndex = 0;
            //
            // dataGridView
            //
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(0, 0);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(650, 268);
            this.dataGridView.TabIndex = 0;
            this.dataGridView.SelectionChanged += new System.EventHandler(this.dataGridView_SelectionChanged);
            //
            // editorPanel
            //
            this.editorPanel.AutoScroll = true;
            this.editorPanel.Controls.Add(this.txtNotes);
            this.editorPanel.Controls.Add(this.lblNotes);
            this.editorPanel.Controls.Add(this.txtShippingAddress);
            this.editorPanel.Controls.Add(this.lblShippingAddress);
            this.editorPanel.Controls.Add(this.txtTotalAmount);
            this.editorPanel.Controls.Add(this.lblTotalAmount);
            this.editorPanel.Controls.Add(this.cboStatus);
            this.editorPanel.Controls.Add(this.lblStatus);
            this.editorPanel.Controls.Add(this.dtpOrderDate);
            this.editorPanel.Controls.Add(this.lblOrderDate);
            this.editorPanel.Controls.Add(this.cboCustomer);
            this.editorPanel.Controls.Add(this.lblCustomer);
            this.editorPanel.Controls.Add(this.txtOrderId);
            this.editorPanel.Controls.Add(this.lblOrderId);
            this.editorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorPanel.Location = new System.Drawing.Point(0, 0);
            this.editorPanel.Name = "editorPanel";
            this.editorPanel.Padding = new System.Windows.Forms.Padding(10);
            this.editorPanel.Size = new System.Drawing.Size(330, 268);
            this.editorPanel.TabIndex = 0;
            //
            // txtNotes
            //
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(113, 212);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(204, 40);
            this.txtNotes.TabIndex = 13;
            //
            // lblNotes
            //
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(10, 215);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(35, 13);
            this.lblNotes.TabIndex = 12;
            this.lblNotes.Text = "Notes";
            //
            // txtShippingAddress
            //
            this.txtShippingAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtShippingAddress.Location = new System.Drawing.Point(113, 160);
            this.txtShippingAddress.Multiline = true;
            this.txtShippingAddress.Name = "txtShippingAddress";
            this.txtShippingAddress.Size = new System.Drawing.Size(204, 46);
            this.txtShippingAddress.TabIndex = 11;
            //
            // lblShippingAddress
            //
            this.lblShippingAddress.AutoSize = true;
            this.lblShippingAddress.Location = new System.Drawing.Point(10, 163);
            this.lblShippingAddress.Name = "lblShippingAddress";
            this.lblShippingAddress.Size = new System.Drawing.Size(90, 13);
            this.lblShippingAddress.TabIndex = 10;
            this.lblShippingAddress.Text = "Shipping Address";
            //
            // txtTotalAmount
            //
            this.txtTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalAmount.Location = new System.Drawing.Point(113, 134);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(204, 20);
            this.txtTotalAmount.TabIndex = 9;
            //
            // lblTotalAmount
            //
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Location = new System.Drawing.Point(10, 137);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(70, 13);
            this.lblTotalAmount.TabIndex = 8;
            this.lblTotalAmount.Text = "Total Amount";
            //
            // cboStatus
            //
            this.cboStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Pending",
            "Processing",
            "Shipped",
            "Completed",
            "Cancelled"});
            this.cboStatus.Location = new System.Drawing.Point(113, 108);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(204, 21);
            this.cboStatus.TabIndex = 7;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(10, 111);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Status";
            //
            // dtpOrderDate
            //
            this.dtpOrderDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpOrderDate.CustomFormat = "g";
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOrderDate.Location = new System.Drawing.Point(113, 82);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(204, 20);
            this.dtpOrderDate.TabIndex = 5;
            //
            // lblOrderDate
            //
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.Location = new System.Drawing.Point(10, 85);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(59, 13);
            this.lblOrderDate.TabIndex = 4;
            this.lblOrderDate.Text = "Order Date";
            //
            // cboCustomer
            //
            this.cboCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(113, 56);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(204, 21);
            this.cboCustomer.TabIndex = 3;
            //
            // lblCustomer
            //
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Location = new System.Drawing.Point(10, 59);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(51, 13);
            this.lblCustomer.TabIndex = 2;
            this.lblCustomer.Text = "Customer";
            //
            // txtOrderId
            //
            this.txtOrderId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOrderId.Location = new System.Drawing.Point(113, 30);
            this.txtOrderId.Name = "txtOrderId";
            this.txtOrderId.ReadOnly = true;
            this.txtOrderId.Size = new System.Drawing.Size(204, 20);
            this.txtOrderId.TabIndex = 1;
            //
            // lblOrderId
            //
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.Location = new System.Drawing.Point(10, 33);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Size = new System.Drawing.Size(47, 13);
            this.lblOrderId.TabIndex = 0;
            this.lblOrderId.Text = "Order ID";
            //
            // orderLineSplitContainer
            //
            this.orderLineSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderLineSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.orderLineSplitContainer.Name = "orderLineSplitContainer";
            this.orderLineSplitContainer.Panel1.Controls.Add(this.lblOrderLinesTitle);
            this.orderLineSplitContainer.Panel1.Controls.Add(this.orderLineGridView);
            this.orderLineSplitContainer.Panel2.Controls.Add(this.orderLineEditorPanel);
            this.orderLineSplitContainer.Size = new System.Drawing.Size(984, 264);
            this.orderLineSplitContainer.SplitterDistance = 650;
            this.orderLineSplitContainer.TabIndex = 0;
            //
            // orderLineGridView
            //
            this.orderLineGridView.AllowUserToAddRows = false;
            this.orderLineGridView.AllowUserToDeleteRows = false;
            this.orderLineGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.orderLineGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.orderLineGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderLineGridView.Location = new System.Drawing.Point(0, 20);
            this.orderLineGridView.MultiSelect = false;
            this.orderLineGridView.Name = "orderLineGridView";
            this.orderLineGridView.ReadOnly = true;
            this.orderLineGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.orderLineGridView.Size = new System.Drawing.Size(650, 244);
            this.orderLineGridView.TabIndex = 0;
            this.orderLineGridView.SelectionChanged += new System.EventHandler(this.orderLineGridView_SelectionChanged);
            //
            // orderLineEditorPanel
            //
            this.orderLineEditorPanel.AutoScroll = true;
            this.orderLineEditorPanel.Controls.Add(this.lblLineTotal);
            this.orderLineEditorPanel.Controls.Add(this.txtLineTotal);
            this.orderLineEditorPanel.Controls.Add(this.lblUnitPrice);
            this.orderLineEditorPanel.Controls.Add(this.numUnitPrice);
            this.orderLineEditorPanel.Controls.Add(this.lblQuantity);
            this.orderLineEditorPanel.Controls.Add(this.numQuantity);
            this.orderLineEditorPanel.Controls.Add(this.lblProduct);
            this.orderLineEditorPanel.Controls.Add(this.cboProduct);
            this.orderLineEditorPanel.Controls.Add(this.lblOrderLineId);
            this.orderLineEditorPanel.Controls.Add(this.txtOrderLineId);
            this.orderLineEditorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.orderLineEditorPanel.Location = new System.Drawing.Point(0, 0);
            this.orderLineEditorPanel.Name = "orderLineEditorPanel";
            this.orderLineEditorPanel.Padding = new System.Windows.Forms.Padding(10);
            this.orderLineEditorPanel.Size = new System.Drawing.Size(330, 264);
            this.orderLineEditorPanel.TabIndex = 0;
            //
            // lblLineTotal
            //
            this.lblLineTotal.AutoSize = true;
            this.lblLineTotal.Location = new System.Drawing.Point(10, 163);
            this.lblLineTotal.Name = "lblLineTotal";
            this.lblLineTotal.Size = new System.Drawing.Size(55, 13);
            this.lblLineTotal.TabIndex = 9;
            this.lblLineTotal.Text = "Line Total";
            //
            // txtLineTotal
            //
            this.txtLineTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLineTotal.Location = new System.Drawing.Point(113, 160);
            this.txtLineTotal.Name = "txtLineTotal";
            this.txtLineTotal.ReadOnly = true;
            this.txtLineTotal.Size = new System.Drawing.Size(204, 20);
            this.txtLineTotal.TabIndex = 8;
            //
            // lblUnitPrice
            //
            this.lblUnitPrice.AutoSize = true;
            this.lblUnitPrice.Location = new System.Drawing.Point(10, 137);
            this.lblUnitPrice.Name = "lblUnitPrice";
            this.lblUnitPrice.Size = new System.Drawing.Size(53, 13);
            this.lblUnitPrice.TabIndex = 7;
            this.lblUnitPrice.Text = "Unit Price";
            //
            // numUnitPrice
            //
            this.numUnitPrice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numUnitPrice.DecimalPlaces = 2;
            this.numUnitPrice.Location = new System.Drawing.Point(113, 134);
            this.numUnitPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numUnitPrice.Name = "numUnitPrice";
            this.numUnitPrice.Size = new System.Drawing.Size(204, 20);
            this.numUnitPrice.TabIndex = 6;
            this.numUnitPrice.ThousandsSeparator = true;
            //
            // lblQuantity
            //
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(10, 111);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(46, 13);
            this.lblQuantity.TabIndex = 5;
            this.lblQuantity.Text = "Quantity";
            //
            // numQuantity
            //
            this.numQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numQuantity.Location = new System.Drawing.Point(113, 108);
            this.numQuantity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(204, 20);
            this.numQuantity.TabIndex = 4;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // lblProduct
            //
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(10, 59);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(44, 13);
            this.lblProduct.TabIndex = 3;
            this.lblProduct.Text = "Product";
            //
            // cboProduct
            //
            this.cboProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.FormattingEnabled = true;
            this.cboProduct.Location = new System.Drawing.Point(113, 56);
            this.cboProduct.Name = "cboProduct";
            this.cboProduct.Size = new System.Drawing.Size(204, 21);
            this.cboProduct.TabIndex = 2;
            this.cboProduct.SelectedIndexChanged += new System.EventHandler(this.cboProduct_SelectedIndexChanged);
            //
            // lblOrderLineId
            //
            this.lblOrderLineId.AutoSize = true;
            this.lblOrderLineId.Location = new System.Drawing.Point(10, 33);
            this.lblOrderLineId.Name = "lblOrderLineId";
            this.lblOrderLineId.Size = new System.Drawing.Size(43, 13);
            this.lblOrderLineId.TabIndex = 1;
            this.lblOrderLineId.Text = "Line ID";
            //
            // txtOrderLineId
            //
            this.txtOrderLineId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOrderLineId.Location = new System.Drawing.Point(113, 30);
            this.txtOrderLineId.Name = "txtOrderLineId";
            this.txtOrderLineId.ReadOnly = true;
            this.txtOrderLineId.Size = new System.Drawing.Size(204, 20);
            this.txtOrderLineId.TabIndex = 0;
            //
            // lblOrderLinesTitle
            //
            this.lblOrderLinesTitle.AutoSize = true;
            this.lblOrderLinesTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderLinesTitle.Location = new System.Drawing.Point(3, 4);
            this.lblOrderLinesTitle.Name = "lblOrderLinesTitle";
            this.lblOrderLinesTitle.Size = new System.Drawing.Size(74, 13);
            this.lblOrderLinesTitle.TabIndex = 1;
            this.lblOrderLinesTitle.Text = "Order Lines";
            //
            // OrderForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.mainSplitContainer);
            this.Controls.Add(this.toolStrip);
            this.Name = "OrderForm";
            this.Text = "Order Management";
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.mainSplitContainer.Panel1.ResumeLayout(false);
            this.mainSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainSplitContainer)).EndInit();
            this.mainSplitContainer.ResumeLayout(false);
            this.orderSplitContainer.Panel1.ResumeLayout(false);
            this.orderSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.orderSplitContainer)).EndInit();
            this.orderSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.editorPanel.ResumeLayout(false);
            this.editorPanel.PerformLayout();
            this.orderLineSplitContainer.Panel1.ResumeLayout(false);
            this.orderLineSplitContainer.Panel1.PerformLayout();
            this.orderLineSplitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.orderLineSplitContainer)).EndInit();
            this.orderLineSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.orderLineGridView)).EndInit();
            this.orderLineEditorPanel.ResumeLayout(false);
            this.orderLineEditorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUnitPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.ToolStripButton btnNew;
        private System.Windows.Forms.ToolStripButton btnSave;
        private System.Windows.Forms.ToolStripButton btnDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnNewLine;
        private System.Windows.Forms.ToolStripButton btnSaveLine;
        private System.Windows.Forms.ToolStripButton btnDeleteLine;
        private System.Windows.Forms.SplitContainer mainSplitContainer;
        private System.Windows.Forms.SplitContainer orderSplitContainer;
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.Panel editorPanel;
        private System.Windows.Forms.TextBox txtOrderId;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtShippingAddress;
        private System.Windows.Forms.Label lblShippingAddress;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.SplitContainer orderLineSplitContainer;
        private System.Windows.Forms.DataGridView orderLineGridView;
        private System.Windows.Forms.Label lblOrderLinesTitle;
        private System.Windows.Forms.Panel orderLineEditorPanel;
        private System.Windows.Forms.TextBox txtOrderLineId;
        private System.Windows.Forms.Label lblOrderLineId;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numUnitPrice;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtLineTotal;
        private System.Windows.Forms.Label lblLineTotal;
    }
}

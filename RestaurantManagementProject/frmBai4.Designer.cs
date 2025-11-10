namespace RestaurantManagementProject
{
    partial class frmBai4
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.GroupBox grpMenu;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.GroupBox grpOrder;
        private System.Windows.Forms.DataGridView dgvOrderDetails;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button btnNewOrder;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnSplitTable;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnLoadBills;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpOpenBills;
        private System.Windows.Forms.DataGridView dgvOpenBills;

        private System.Windows.Forms.Label lblBillID;
        private System.Windows.Forms.TextBox txtBillID;
        private System.Windows.Forms.Label lblTableID;
        private System.Windows.Forms.TextBox txtTableID;
        private System.Windows.Forms.Label lblAccount;
        private System.Windows.Forms.TextBox txtAccount;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.grpMenu = new System.Windows.Forms.GroupBox();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.grpOpenBills = new System.Windows.Forms.GroupBox();
            this.dgvOpenBills = new System.Windows.Forms.DataGridView();
            this.grpOrder = new System.Windows.Forms.GroupBox();
            this.dgvOrderDetails = new System.Windows.Forms.DataGridView();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.lblBillID = new System.Windows.Forms.Label();
            this.txtBillID = new System.Windows.Forms.TextBox();
            this.lblTableID = new System.Windows.Forms.Label();
            this.txtTableID = new System.Windows.Forms.TextBox();
            this.lblAccount = new System.Windows.Forms.Label();
            this.txtAccount = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.btnNewOrder = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnSplitTable = new System.Windows.Forms.Button();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnLoadBills = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.grpOpenBills.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenBills)).BeginInit();
            this.grpOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.grpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(8, 8);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.grpMenu);
            this.splitContainerMain.Panel1.Controls.Add(this.grpOpenBills);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.grpOrder);
            this.splitContainerMain.Panel2.Controls.Add(this.grpActions);
            this.splitContainerMain.Size = new System.Drawing.Size(980, 520);
            this.splitContainerMain.SplitterDistance = 480;
            this.splitContainerMain.TabIndex = 0;
            // 
            // grpMenu
            // 
            this.grpMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpMenu.Controls.Add(this.dgvMenu);
            this.grpMenu.Location = new System.Drawing.Point(8, 8);
            this.grpMenu.Name = "grpMenu";
            this.grpMenu.Size = new System.Drawing.Size(464, 320);
            this.grpMenu.TabIndex = 0;
            this.grpMenu.TabStop = false;
            this.grpMenu.Text = "Menu (Foods)";
            // 
            // dgvMenu
            // 
            this.dgvMenu.AllowUserToAddRows = false;
            this.dgvMenu.AllowUserToDeleteRows = false;
            this.dgvMenu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMenu.Location = new System.Drawing.Point(3, 16);
            this.dgvMenu.MultiSelect = false;
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.ReadOnly = true;
            this.dgvMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMenu.Size = new System.Drawing.Size(458, 301);
            this.dgvMenu.TabIndex = 0;
            // 
            // grpOpenBills
            // 
            this.grpOpenBills.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpOpenBills.Controls.Add(this.dgvOpenBills);
            this.grpOpenBills.Location = new System.Drawing.Point(8, 336);
            this.grpOpenBills.Name = "grpOpenBills";
            this.grpOpenBills.Size = new System.Drawing.Size(464, 176);
            this.grpOpenBills.TabIndex = 1;
            this.grpOpenBills.TabStop = false;
            this.grpOpenBills.Text = "Open Bills";
            // 
            // dgvOpenBills
            // 
            this.dgvOpenBills.AllowUserToAddRows = false;
            this.dgvOpenBills.AllowUserToDeleteRows = false;
            this.dgvOpenBills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOpenBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOpenBills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpenBills.Location = new System.Drawing.Point(3, 16);
            this.dgvOpenBills.MultiSelect = false;
            this.dgvOpenBills.Name = "dgvOpenBills";
            this.dgvOpenBills.ReadOnly = true;
            this.dgvOpenBills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOpenBills.Size = new System.Drawing.Size(458, 157);
            this.dgvOpenBills.TabIndex = 0;
            this.dgvOpenBills.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpenBills_CellClick);
            // 
            // grpOrder
            // 
            this.grpOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpOrder.Controls.Add(this.dgvOrderDetails);
            this.grpOrder.Location = new System.Drawing.Point(8, 8);
            this.grpOrder.Name = "grpOrder";
            this.grpOrder.Size = new System.Drawing.Size(472, 360);
            this.grpOrder.TabIndex = 0;
            this.grpOrder.TabStop = false;
            this.grpOrder.Text = "Order Details";
            // 
            // dgvOrderDetails
            // 
            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.AllowUserToDeleteRows = false;
            this.dgvOrderDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderDetails.Location = new System.Drawing.Point(3, 16);
            this.dgvOrderDetails.Name = "dgvOrderDetails";
            this.dgvOrderDetails.ReadOnly = true;
            this.dgvOrderDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderDetails.Size = new System.Drawing.Size(466, 341);
            this.dgvOrderDetails.TabIndex = 0;
            // 
            // grpActions
            // 
            this.grpActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpActions.Controls.Add(this.lblBillID);
            this.grpActions.Controls.Add(this.txtBillID);
            this.grpActions.Controls.Add(this.lblTableID);
            this.grpActions.Controls.Add(this.txtTableID);
            this.grpActions.Controls.Add(this.lblAccount);
            this.grpActions.Controls.Add(this.txtAccount);
            this.grpActions.Controls.Add(this.lblQuantity);
            this.grpActions.Controls.Add(this.txtQuantity);
            this.grpActions.Controls.Add(this.lblDiscount);
            this.grpActions.Controls.Add(this.txtDiscount);
            this.grpActions.Controls.Add(this.lblTax);
            this.grpActions.Controls.Add(this.txtTax);
            this.grpActions.Controls.Add(this.lblTotal);
            this.grpActions.Controls.Add(this.txtTotal);
            this.grpActions.Controls.Add(this.btnNewOrder);
            this.grpActions.Controls.Add(this.btnAddItem);
            this.grpActions.Controls.Add(this.btnSplitTable);
            this.grpActions.Controls.Add(this.btnCheckout);
            this.grpActions.Controls.Add(this.btnLoadBills);
            this.grpActions.Controls.Add(this.btnRefresh);
            this.grpActions.Location = new System.Drawing.Point(8, 376);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(472, 136);
            this.grpActions.TabIndex = 1;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "Actions / Payment";
            // 
            // lblBillID
            // 
            this.lblBillID.Location = new System.Drawing.Point(12, 22);
            this.lblBillID.Name = "lblBillID";
            this.lblBillID.Size = new System.Drawing.Size(60, 20);
            this.lblBillID.TabIndex = 0;
            this.lblBillID.Text = "Mã Bill:";
            // 
            // txtBillID
            // 
            this.txtBillID.Location = new System.Drawing.Point(78, 20);
            this.txtBillID.Name = "txtBillID";
            this.txtBillID.ReadOnly = true;
            this.txtBillID.Size = new System.Drawing.Size(80, 20);
            this.txtBillID.TabIndex = 1;
            // 
            // lblTableID
            // 
            this.lblTableID.Location = new System.Drawing.Point(170, 22);
            this.lblTableID.Name = "lblTableID";
            this.lblTableID.Size = new System.Drawing.Size(60, 20);
            this.lblTableID.TabIndex = 2;
            this.lblTableID.Text = "Bàn:";
            // 
            // txtTableID
            // 
            this.txtTableID.Location = new System.Drawing.Point(230, 20);
            this.txtTableID.Name = "txtTableID";
            this.txtTableID.Size = new System.Drawing.Size(80, 20);
            this.txtTableID.TabIndex = 3;
            // 
            // lblAccount
            // 
            this.lblAccount.Location = new System.Drawing.Point(170, 52);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(60, 20);
            this.lblAccount.TabIndex = 4;
            this.lblAccount.Text = "Account:";
            // 
            // txtAccount
            // 
            this.txtAccount.Location = new System.Drawing.Point(230, 50);
            this.txtAccount.Name = "txtAccount";
            this.txtAccount.Size = new System.Drawing.Size(80, 20);
            this.txtAccount.TabIndex = 5;
            // 
            // lblQuantity
            // 
            this.lblQuantity.Location = new System.Drawing.Point(12, 50);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(60, 20);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Số lượng:";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(78, 48);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(80, 20);
            this.txtQuantity.TabIndex = 7;
            this.txtQuantity.Text = "1";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Location = new System.Drawing.Point(12, 78);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(60, 20);
            this.lblDiscount.TabIndex = 10;
            this.lblDiscount.Text = "Giảm:";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(78, 76);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(80, 20);
            this.txtDiscount.TabIndex = 11;
            this.txtDiscount.Text = "0";
            // 
            // lblTax
            // 
            this.lblTax.Location = new System.Drawing.Point(170, 78);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(60, 20);
            this.lblTax.TabIndex = 12;
            this.lblTax.Text = "Thuế";
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(230, 76);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(80, 20);
            this.txtTax.TabIndex = 13;
            this.txtTax.Text = "0";
            // 
            // lblTotal
            // 
            this.lblTotal.Location = new System.Drawing.Point(320, 78);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(40, 20);
            this.lblTotal.TabIndex = 14;
            this.lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(360, 76);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(100, 20);
            this.txtTotal.TabIndex = 15;
            // 
            // btnNewOrder
            // 
            this.btnNewOrder.Location = new System.Drawing.Point(12, 102);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Size = new System.Drawing.Size(80, 24);
            this.btnNewOrder.TabIndex = 16;
            this.btnNewOrder.Text = "New Order";
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(98, 102);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(80, 24);
            this.btnAddItem.TabIndex = 17;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnSplitTable
            // 
            this.btnSplitTable.Location = new System.Drawing.Point(184, 102);
            this.btnSplitTable.Name = "btnSplitTable";
            this.btnSplitTable.Size = new System.Drawing.Size(80, 24);
            this.btnSplitTable.TabIndex = 18;
            this.btnSplitTable.Text = "Split";
            this.btnSplitTable.Click += new System.EventHandler(this.btnSplitTable_Click);
            // 
            // btnCheckout
            // 
            this.btnCheckout.Location = new System.Drawing.Point(270, 102);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(80, 24);
            this.btnCheckout.TabIndex = 19;
            this.btnCheckout.Text = "Checkout";
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            // 
            // btnLoadBills
            // 
            this.btnLoadBills.Location = new System.Drawing.Point(356, 102);
            this.btnLoadBills.Name = "btnLoadBills";
            this.btnLoadBills.Size = new System.Drawing.Size(48, 24);
            this.btnLoadBills.TabIndex = 20;
            this.btnLoadBills.Text = "Load";
            this.btnLoadBills.Click += new System.EventHandler(this.btnLoadBills_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(406, 102);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(48, 24);
            this.btnRefresh.TabIndex = 21;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // frmBai4
            // 
            this.ClientSize = new System.Drawing.Size(996, 536);
            this.Controls.Add(this.splitContainerMain);
            this.Name = "frmBai4";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Text = "Order / Invoice";
            this.Load += new System.EventHandler(this.frmBai4_Load);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.grpMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.grpOpenBills.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpenBills)).EndInit();
            this.grpOrder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.grpActions.ResumeLayout(false);
            this.grpActions.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
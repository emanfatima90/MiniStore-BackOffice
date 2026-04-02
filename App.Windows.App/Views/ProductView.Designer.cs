namespace App.WindowsApp.Views{
    partial class ProductView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductView));
            pnlToolbar = new Panel();
            tblProducts = new TableLayoutPanel();
            tsProducts = new ToolStrip();
            tsbAdd = new ToolStripButton();
            tsbEdit = new ToolStripButton();
            tsbView = new ToolStripButton();
            tsbDelete = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tsbRefresh = new ToolStripButton();
            pnlfilters = new Panel();
            cnb = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSearch = new TextBox();
            cmbCategory = new ComboBox();
            cmbStockStatus = new ComboBox();
            pnlGrid = new Panel();
            dgvproducts = new DataGridView();
            ColID = new DataGridViewTextBoxColumn();
            ColName = new DataGridViewTextBoxColumn();
            ColCateogry = new DataGridViewTextBoxColumn();
            ColPrice = new DataGridViewTextBoxColumn();
            ColStock = new DataGridViewTextBoxColumn();
            ColStatus = new DataGridViewTextBoxColumn();
            pnlToolbar.SuspendLayout();
            tblProducts.SuspendLayout();
            tsProducts.SuspendLayout();
            pnlfilters.SuspendLayout();
            cnb.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvproducts).BeginInit();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(tblProducts);
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Margin = new Padding(3, 4, 3, 4);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1027, 864);
            pnlToolbar.TabIndex = 0;
            // 
            // tblProducts
            // 
            tblProducts.ColumnCount = 1;
            tblProducts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblProducts.Controls.Add(tsProducts, 0, 0);
            tblProducts.Controls.Add(pnlfilters, 0, 1);
            tblProducts.Controls.Add(pnlGrid, 0, 2);
            tblProducts.Dock = DockStyle.Fill;
            tblProducts.Location = new Point(0, 0);
            tblProducts.Margin = new Padding(3, 4, 3, 4);
            tblProducts.Name = "tblProducts";
            tblProducts.Padding = new Padding(18, 20, 18, 20);
            tblProducts.RowCount = 3;
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            tblProducts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblProducts.Size = new Size(1027, 864);
            tblProducts.TabIndex = 0;
            // 
            // tsProducts
            // 
            tsProducts.Dock = DockStyle.None;
            tsProducts.GripStyle = ToolStripGripStyle.Hidden;
            tsProducts.ImageScalingSize = new Size(24, 24);
            tsProducts.Items.AddRange(new ToolStripItem[] { tsbAdd, tsbEdit, tsbView, tsbDelete, toolStripSeparator1, tsbRefresh });
            tsProducts.Location = new Point(18, 20);
            tsProducts.Name = "tsProducts";
            tsProducts.Size = new Size(419, 34);
            tsProducts.TabIndex = 1;
            tsProducts.Text = "toolStrip1";
            // 
            // tsbAdd
            // 
            tsbAdd.Image = (Image)resources.GetObject("tsbAdd.Image");
            tsbAdd.ImageTransparentColor = Color.Magenta;
            tsbAdd.Name = "tsbAdd";
            tsbAdd.Size = new Size(74, 29);
            tsbAdd.Text = "Add";
            tsbAdd.Click += tsbAdd_Click;
            // 
            // tsbEdit
            // 
            tsbEdit.Image = (Image)resources.GetObject("tsbEdit.Image");
            tsbEdit.ImageTransparentColor = Color.Magenta;
            tsbEdit.Name = "tsbEdit";
            tsbEdit.Size = new Size(70, 29);
            tsbEdit.Text = "Edit";
            tsbEdit.Click += tsbEdit_Click;
            // 
            // tsbView
            // 
            tsbView.Image = (Image)resources.GetObject("tsbView.Image");
            tsbView.ImageTransparentColor = Color.Magenta;
            tsbView.Name = "tsbView";
            tsbView.Size = new Size(77, 29);
            tsbView.Text = "View";
            tsbView.Click += tsbView_Click;
            // 
            // tsbDelete
            // 
            tsbDelete.Image = (Image)resources.GetObject("tsbDelete.Image");
            tsbDelete.ImageTransparentColor = Color.Magenta;
            tsbDelete.Name = "tsbDelete";
            tsbDelete.Size = new Size(90, 29);
            tsbDelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 34);
            // 
            // tsbRefresh
            // 
            tsbRefresh.Image = (Image)resources.GetObject("tsbRefresh.Image");
            tsbRefresh.ImageTransparentColor = Color.Magenta;
            tsbRefresh.Name = "tsbRefresh";
            tsbRefresh.Size = new Size(98, 29);
            tsbRefresh.Text = "Refresh";
            // 
            // pnlfilters
            // 
            pnlfilters.Controls.Add(cnb);
            pnlfilters.Dock = DockStyle.Fill;
            pnlfilters.Location = new Point(21, 94);
            pnlfilters.Margin = new Padding(3, 4, 3, 4);
            pnlfilters.Name = "pnlfilters";
            pnlfilters.Padding = new Padding(13, 12, 13, 12);
            pnlfilters.Size = new Size(985, 97);
            pnlfilters.TabIndex = 2;
            // 
            // cnb
            // 
            cnb.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cnb.ColumnCount = 3;
            cnb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            cnb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            cnb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            cnb.Controls.Add(label1, 0, 0);
            cnb.Controls.Add(label2, 1, 0);
            cnb.Controls.Add(label3, 2, 0);
            cnb.Controls.Add(txtSearch, 0, 1);
            cnb.Controls.Add(cmbCategory, 1, 1);
            cnb.Controls.Add(cmbStockStatus, 2, 1);
            cnb.Dock = DockStyle.Fill;
            cnb.Location = new Point(13, 12);
            cnb.Margin = new Padding(3, 4, 3, 4);
            cnb.Name = "cnb";
            cnb.RowCount = 2;
            cnb.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            cnb.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            cnb.Size = new Size(959, 73);
            cnb.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.ForeColor = Color.FromArgb(102, 102, 110);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(377, 36);
            label1.TabIndex = 0;
            label1.Text = "Search";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.ForeColor = Color.FromArgb(102, 102, 110);
            label2.Location = new Point(386, 0);
            label2.Name = "label2";
            label2.Size = new Size(281, 36);
            label2.TabIndex = 1;
            label2.Text = "Catogries";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.ForeColor = Color.FromArgb(102, 102, 110);
            label3.Location = new Point(673, 0);
            label3.Name = "label3";
            label3.Size = new Size(283, 36);
            label3.TabIndex = 2;
            label3.Text = "StockStatus";
            // 
            // txtSearch
            // 
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Location = new Point(3, 40);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(377, 29);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.Dock = DockStyle.Fill;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(386, 40);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(281, 29);
            cmbCategory.TabIndex = 4;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // cmbStockStatus
            // 
            cmbStockStatus.Dock = DockStyle.Fill;
            cmbStockStatus.FormattingEnabled = true;
            cmbStockStatus.Location = new Point(673, 40);
            cmbStockStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStockStatus.Name = "cmbStockStatus";
            cmbStockStatus.Size = new Size(283, 29);
            cmbStockStatus.TabIndex = 5;
            cmbStockStatus.SelectedIndexChanged += cmbStockStatus_SelectedIndexChanged;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvproducts);
            pnlGrid.Location = new Point(21, 199);
            pnlGrid.Margin = new Padding(3, 4, 3, 4);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(13, 15, 13, 15);
            pnlGrid.Size = new Size(984, 259);
            pnlGrid.TabIndex = 3;
            // 
            // dgvproducts
            // 
            dgvproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvproducts.BackgroundColor = Color.White;
            dgvproducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvproducts.Columns.AddRange(new DataGridViewColumn[] { ColID, ColName, ColCateogry, ColPrice, ColStock, ColStatus });
            dgvproducts.Dock = DockStyle.Fill;
            dgvproducts.Location = new Point(13, 15);
            dgvproducts.Margin = new Padding(3, 4, 3, 4);
            dgvproducts.MultiSelect = false;
            dgvproducts.Name = "dgvproducts";
            dgvproducts.ReadOnly = true;
            dgvproducts.RowHeadersVisible = false;
            dgvproducts.RowHeadersWidth = 62;
            dgvproducts.RowTemplate.Height = 28;
            dgvproducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvproducts.Size = new Size(958, 229);
            dgvproducts.TabIndex = 0;
            dgvproducts.CellContentClick += dgvproducts_CellContentClick;
            // 
            // ColID
            // 
            ColID.DataPropertyName = "ID";
            ColID.HeaderText = "ID";
            ColID.MinimumWidth = 8;
            ColID.Name = "ColID";
            ColID.ReadOnly = true;
            // 
            // ColName
            // 
            ColName.DataPropertyName = "Name";
            ColName.HeaderText = "Name";
            ColName.MinimumWidth = 8;
            ColName.Name = "ColName";
            ColName.ReadOnly = true;
            // 
            // ColCateogry
            // 
            ColCateogry.DataPropertyName = "Category";
            ColCateogry.HeaderText = "Category";
            ColCateogry.MinimumWidth = 8;
            ColCateogry.Name = "ColCateogry";
            ColCateogry.ReadOnly = true;
            // 
            // ColPrice
            // 
            ColPrice.DataPropertyName = "Price";
            ColPrice.HeaderText = "Price";
            ColPrice.MinimumWidth = 8;
            ColPrice.Name = "ColPrice";
            ColPrice.ReadOnly = true;
            // 
            // ColStock
            // 
            ColStock.DataPropertyName = "Stock";
            ColStock.HeaderText = "Stock";
            ColStock.MinimumWidth = 8;
            ColStock.Name = "ColStock";
            ColStock.ReadOnly = true;
            // 
            // ColStatus
            // 
            ColStatus.DataPropertyName = "Status";
            ColStatus.HeaderText = "Status";
            ColStatus.MinimumWidth = 8;
            ColStatus.Name = "ColStatus";
            ColStatus.ReadOnly = true;
            // 
            // ProductView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlToolbar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ProductView";
            Size = new Size(1027, 864);
            Load += ProductView_Load;
            pnlToolbar.ResumeLayout(false);
            tblProducts.ResumeLayout(false);
            tblProducts.PerformLayout();
            tsProducts.ResumeLayout(false);
            tsProducts.PerformLayout();
            pnlfilters.ResumeLayout(false);
            cnb.ResumeLayout(false);
            cnb.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvproducts).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.TableLayoutPanel tblProducts;
        private System.Windows.Forms.ToolStrip tsProducts;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbEdit;
        private System.Windows.Forms.ToolStripButton tsbView;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbRefresh;
        private System.Windows.Forms.Panel pnlfilters;
        private System.Windows.Forms.TableLayoutPanel cnb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.ComboBox cmbStockStatus;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvproducts;
        private DataGridViewTextBoxColumn ColID;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn ColCateogry;
        private DataGridViewTextBoxColumn ColPrice;
        private DataGridViewTextBoxColumn ColStock;
        private DataGridViewTextBoxColumn ColStatus;
    }
}

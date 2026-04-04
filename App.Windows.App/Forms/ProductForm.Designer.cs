namespace App.WindowsApp.Forms
{
    partial class ProductForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tblProductForm = new TableLayoutPanel();
            lblName = new Label();
            lblCateogry = new Label();
            lblPrice = new Label();
            lblStock = new Label();
            lblStatus = new Label();
            lblID = new Label();
            txtName = new TextBox();
            txtID = new TextBox();
            cmbCategory = new ComboBox();
            numericUpDownPrice = new NumericUpDown();
            numericUpDownStock = new NumericUpDown();
            cmbStatus = new ComboBox();
            flpProduct = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            tblProductForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).BeginInit();
            flpProduct.SuspendLayout();
            SuspendLayout();
            // 
            // tblProductForm
            // 
            tblProductForm.ColumnCount = 2;
            tblProductForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.70215F));
            tblProductForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 83.2978439F));
            tblProductForm.Controls.Add(lblName, 0, 0);
            tblProductForm.Controls.Add(lblCateogry, 0, 1);
            tblProductForm.Controls.Add(lblPrice, 0, 2);
            tblProductForm.Controls.Add(lblStock, 0, 3);
            tblProductForm.Controls.Add(lblStatus, 0, 4);
            tblProductForm.Controls.Add(lblID, 0, 5);
            tblProductForm.Controls.Add(txtName, 1, 0);
            tblProductForm.Controls.Add(txtID, 1, 5);
            tblProductForm.Controls.Add(cmbCategory, 1, 1);
            tblProductForm.Controls.Add(numericUpDownPrice, 1, 2);
            tblProductForm.Controls.Add(numericUpDownStock, 1, 3);
            tblProductForm.Controls.Add(cmbStatus, 1, 4);
            tblProductForm.Dock = DockStyle.Top;
            tblProductForm.Location = new Point(0, 0);
            tblProductForm.Name = "tblProductForm";
            tblProductForm.RowCount = 6;
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblProductForm.Size = new Size(981, 188);
            tblProductForm.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(3, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 25);
            lblName.TabIndex = 6;
            lblName.Text = "Name";
            // 
            // lblCateogry
            // 
            lblCateogry.AutoSize = true;
            lblCateogry.Location = new Point(3, 30);
            lblCateogry.Name = "lblCateogry";
            lblCateogry.Size = new Size(84, 25);
            lblCateogry.TabIndex = 7;
            lblCateogry.Text = "Cateogry";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(3, 60);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(49, 25);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(3, 90);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(55, 25);
            lblStock.TabIndex = 9;
            lblStock.Text = "Stock";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(3, 120);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Status";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(3, 150);
            lblID.Name = "lblID";
            lblID.Size = new Size(30, 25);
            lblID.TabIndex = 11;
            lblID.Text = "ID";
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Fill;
            txtName.Location = new Point(166, 3);
            txtName.Name = "txtName";
            txtName.Size = new Size(812, 31);
            txtName.TabIndex = 0;
            // 
            // txtID
            // 
            txtID.Dock = DockStyle.Fill;
            txtID.Location = new Point(166, 153);
            txtID.Name = "txtID";
            txtID.Size = new Size(812, 31);
            txtID.TabIndex = 5;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(166, 33);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(812, 33);
            cmbCategory.TabIndex = 1;
            // 
            // numericUpDownPrice
            // 
            numericUpDownPrice.Location = new Point(166, 63);
            numericUpDownPrice.Name = "numericUpDownPrice";
            numericUpDownPrice.Size = new Size(812, 31);
            numericUpDownPrice.TabIndex = 2;
            // 
            // numericUpDownStock
            // 
            numericUpDownStock.Location = new Point(166, 93);
            numericUpDownStock.Name = "numericUpDownStock";
            numericUpDownStock.Size = new Size(812, 31);
            numericUpDownStock.TabIndex = 3;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(166, 123);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(812, 33);
            cmbStatus.TabIndex = 4;
            // 
            // flpProduct
            // 
            flpProduct.Controls.Add(btnSave);
            flpProduct.Controls.Add(btnCancel);
            flpProduct.FlowDirection = FlowDirection.RightToLeft;
            flpProduct.Location = new Point(3, 404);
            flpProduct.Name = "flpProduct";
            flpProduct.Size = new Size(978, 111);
            flpProduct.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(863, 3);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(745, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 513);
            Controls.Add(flpProduct);
            Controls.Add(tblProductForm);
            Name = "ProductForm";
            Text = "s";
            Load += ProductForm_Load;
            Click += ProductForm_Click;
            tblProductForm.ResumeLayout(false);
            tblProductForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).EndInit();
            flpProduct.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblProductForm;
        private Label lblName;
        private Label lblCateogry;
        private Label lblPrice;
        private Label lblStock;
        private Label lblStatus;
        private Label lblID;
        private FlowLayoutPanel flpProduct;
        private Button btnSave;
        private Button btnCancel;
        private TextBox txtName;
        private TextBox txtID;
        private ComboBox cmbCategory;
        private NumericUpDown numericUpDownPrice;
        private NumericUpDown numericUpDownStock;
        private ComboBox cmbStatus;
    }
}
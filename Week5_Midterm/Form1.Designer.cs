namespace Week5_Midterm
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblItem = new Label();
            txtItem = new TextBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvOrders = new DataGridView();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            //
            // lblCustomer
            //
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(20, 20);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Text = "Customer name";
            //
            // txtCustomer
            //
            txtCustomer.Location = new Point(20, 42);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(280, 27);
            txtCustomer.TabIndex = 0;
            //
            // lblItem
            //
            lblItem.AutoSize = true;
            lblItem.Location = new Point(320, 20);
            lblItem.Name = "lblItem";
            lblItem.Text = "Item";
            //
            // txtItem
            //
            txtItem.Location = new Point(320, 42);
            txtItem.Name = "txtItem";
            txtItem.Size = new Size(180, 27);
            txtItem.TabIndex = 1;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(520, 20);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "txtQuantity (1-10)";
            //
            // txtQuantity
            //
            txtQuantity.Location = new Point(520, 42);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(100, 27);
            txtQuantity.TabIndex = 2;
            //
            // btnAdd
            //
            btnAdd.Location = new Point(20, 85);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 34);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnUpdate
            //
            btnUpdate.Location = new Point(150, 85);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(150, 34);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update Selected";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(310, 85);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 34);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // dgvOrders
            //
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Location = new Point(20, 135);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(600, 240);
            dgvOrders.TabIndex = 6;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 395);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Ready";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(644, 435);
            Controls.Add(lblCustomer);
            Controls.Add(txtCustomer);
            Controls.Add(lblItem);
            Controls.Add(txtItem);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(dgvOrders);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "Canteen Orders";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblCustomer;
        private TextBox txtCustomer;
        private Label lblItem;
        private TextBox txtItem;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvOrders;
        private Label lblStatus;
    }
}
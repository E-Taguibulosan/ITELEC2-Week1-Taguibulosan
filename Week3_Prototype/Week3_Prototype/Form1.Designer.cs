namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            btnAdd = new Button();
            lstOrders = new ListBox();
            btnRemove = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(22, 36);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(116, 20);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Customer Name";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(22, 69);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(211, 27);
            txtCustomer.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(22, 124);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add Order";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lstOrders
            // 
            lstOrders.Location = new Point(12, 196);
            lstOrders.Name = "lstOrders";
            lstOrders.Size = new Size(765, 224);
            lstOrders.TabIndex = 2;
            lstOrders.SelectedIndexChanged += lstOrders_SelectedIndexChanged;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(139, 124);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Remove Selected";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 173);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(49, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            lblStatus.Click += lblStatus_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnRemove);
            Controls.Add(lstOrders);
            Controls.Add(btnAdd);
            Controls.Add(txtCustomer);
            Controls.Add(lblCustomer);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomer;
        private TextBox txtCustomer;
        private Button btnAdd;
        private ListBox lstOrders;
        private Button btnRemove;
        private Label lblStatus;
    }
}

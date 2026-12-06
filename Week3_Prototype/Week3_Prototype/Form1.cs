namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblCustomer_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                lblStatus.Text = "Customer name is required.";
                return;
            }

            lstOrders.Items.Add(txtCustomer.Text.Trim());
            txtCustomer.Clear();
            lblStatus.Text = $"{lstOrders.Items.Count} order(s) saved.";
            txtCustomer.Focus();
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstOrders.SelectedItem == null)
            {
                lblStatus.Text = "Select an order to remove.";
                return;
            }

            var result = MessageBox.Show("Remove this order?", "Confirm",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                lstOrders.Items.Remove(lstOrders.SelectedItem);
                lblStatus.Text = "Order removed.";
            }
            else
            {
                lblStatus.Text = "Removal cancelled.";
            }
        }

        private void lstOrders_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}

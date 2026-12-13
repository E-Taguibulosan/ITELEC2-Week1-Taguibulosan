using Microsoft.Data.SqlClient;

namespace Week5_Midterm;

public partial class Form1 : Form
{
    private readonly OrderRepository _repo = new(
        @"Server=(localdb)\MSSQLLocalDB;Database=CanteenTestDb;Integrated Security=true;TrustServerCertificate=true;");

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e) => RefreshGrid();

    private void RefreshGrid()
    {
        try
        {
            dgvOrders.DataSource = _repo.GetAll();
            dgvOrders.CurrentCell = null;
            dgvOrders.ClearSelection();
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error. Please check the connection and try again.";
        }
    }

    private bool TryReadInput(out string customer, out string item, out int qty)
    {
        customer = txtCustomer.Text.Trim();
        item = txtItem.Text.Trim();
        qty = 0;

        if (customer == "" || item == "")
        {
            lblStatus.Text = "Customer and item are required.";
            return false;
        }
        if (customer.Length > 100 || item.Length > 50)
        {
            lblStatus.Text = "Name or item is too long.";
            return false;
        }
        if (!int.TryParse(txtQuantity.Text, out qty))
        {
            lblStatus.Text = "Quantity must be a number.";
            return false;
        }
        if (qty < 1 || qty > 10)
        {
            lblStatus.Text = "Quantity must be between 1 and 10.";
            return false;
        }
        return true;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryReadInput(out string c, out string i, out int q)) return;
        try
        {
            _repo.Add(c, i, q);
            lblStatus.Text = "Order added.";
            txtCustomer.Clear(); txtItem.Clear(); txtQuantity.Clear();
            RefreshGrid();
            txtCustomer.Focus();
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error. Please check the connection and try again.";
        }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not Order selected)
        {
            lblStatus.Text = "Select an order to update.";
            return;
        }
        if (!TryReadInput(out string c, out string i, out int q)) return;
        try
        {
            lblStatus.Text = _repo.Update(selected.Id, c, i, q)
                ? "Order updated." : "No order with that ID.";
            RefreshGrid();
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error. Please check the connection and try again.";
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is not Order selected)
        {
            lblStatus.Text = "Select an order to delete.";
            return;
        }
        var result = MessageBox.Show($"Delete the order for {selected.Customer}?",
            "Confirm", MessageBoxButtons.YesNo);
        if (result != DialogResult.Yes)
        {
            lblStatus.Text = "Deletion cancelled.";
            return;
        }
        try
        {
            lblStatus.Text = _repo.Delete(selected.Id)
                ? "Order deleted." : "No order with that ID.";
            RefreshGrid();
        }
        catch (SqlException)
        {
            lblStatus.Text = "Database error. Please check the connection and try again.";
        }
    }
}
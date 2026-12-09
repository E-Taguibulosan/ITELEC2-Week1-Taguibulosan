using Microsoft.Data.SqlClient;

var repo = new OrderRepository(
    @"Server=(localdb)\MSSQLLocalDB;Database=CanteenTestDb;Integrated Security=true;TrustServerCertificate=true;");

while (true)
{
    Console.WriteLine("\n1 Add   2 List   3 Update   4 Delete   0 Exit");
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();
    try
    {
        switch (choice)
        {
            case "1": AddOrder(); break;
            case "2": ListOrders(); break;
            case "3": UpdateOrder(); break;
            case "4": DeleteOrder(); break;
            case "0": return;
            default: Console.WriteLine("Invalid choice."); break;
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Please check the connection and try again.");
    }
}

void AddOrder()
{
    if (!ReadOrder(out string c, out string i, out int q)) return;
    repo.Add(c, i, q);
    Console.WriteLine("Order added.");
}

void ListOrders()
{
    foreach (var o in repo.GetAll())
        Console.WriteLine($"{o.Id}: {o.Customer} | {o.Item} | x{o.Quantity}");
}

void UpdateOrder()
{
    if (!ReadId(out int id)) return;
    if (!ReadOrder(out string c, out string i, out int q)) return;
    Console.WriteLine(repo.Update(id, c, i, q) ? "Order updated." : "No order with that ID.");
}

void DeleteOrder()
{
    if (!ReadId(out int id)) return;
    Console.WriteLine(repo.Delete(id) ? "Order deleted." : "No order with that ID.");
}

bool ReadId(out int id)
{
    Console.Write("Order ID: ");
    if (int.TryParse(Console.ReadLine(), out id)) return true;
    Console.WriteLine("ID must be a number.");
    return false;
}

bool ReadOrder(out string customer, out string item, out int quantity)
{
    quantity = 0;
    Console.Write("Customer name: ");
    customer = (Console.ReadLine() ?? "").Trim();
    Console.Write("Item: ");
    item = (Console.ReadLine() ?? "").Trim();
    Console.Write("Quantity (1-10): ");
    string? qtyText = Console.ReadLine();

    if (customer == "" || item == "")
    {
        Console.WriteLine("Customer and item are required.");
        return false;
    }
    if (customer.Length > 100 || item.Length > 50)
    {
        Console.WriteLine("Name or item is too long.");
        return false;
    }
    if (!int.TryParse(qtyText, out quantity))
    {
        Console.WriteLine("Quantity must be a number.");
        return false;
    }
    if (quantity < 1 || quantity > 10)
    {
        Console.WriteLine("Quantity must be between 1 and 10.");
        return false;
    }
    return true;
}
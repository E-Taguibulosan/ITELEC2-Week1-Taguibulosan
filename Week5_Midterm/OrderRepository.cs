using System.Data;
using Microsoft.Data.SqlClient;

record Order(int Id, string Customer, string Item, int Quantity);

class OrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool Add(string customer, string item, int quantity)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO Orders (CustomerName, Item, Quantity) VALUES (@c, @i, @q)", conn);
        cmd.Parameters.Add("@c", SqlDbType.NVarChar, 100).Value = customer;
        cmd.Parameters.Add("@i", SqlDbType.NVarChar, 50).Value = item;
        cmd.Parameters.Add("@q", SqlDbType.Int).Value = quantity;
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    public List<Order> GetAll()
    {
        var list = new List<Order>();
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "SELECT OrderId, CustomerName, Item, Quantity FROM Orders", conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(new Order(reader.GetInt32(0), reader.GetString(1),
                               reader.GetString(2), reader.GetInt32(3)));
        return list;
    }

    public bool Update(int id, string customer, string item, int quantity)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(
            "UPDATE Orders SET CustomerName=@c, Item=@i, Quantity=@q WHERE OrderId=@id", conn);
        cmd.Parameters.Add("@c", SqlDbType.NVarChar, 100).Value = customer;
        cmd.Parameters.Add("@i", SqlDbType.NVarChar, 50).Value = item;
        cmd.Parameters.Add("@q", SqlDbType.Int).Value = quantity;
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }

    public bool Delete(int id)
    {
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("DELETE FROM Orders WHERE OrderId=@id", conn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        conn.Open();
        return cmd.ExecuteNonQuery() == 1;
    }
}
using System.Data;
using Microsoft.Data.SqlClient;

static class Auth
{
    public static bool Verify(string username, string password)
    {
        try
        {
            using var conn = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand("SELECT Salt, Hash FROM Users WHERE Username=@u", conn);
            cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
            conn.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return false;
            return PasswordHelper.Verify(password, (byte[])r["Salt"], (byte[])r["Hash"]);
        }
        catch (SqlException)
        {
            Logger.Log("ERROR", "Database error during login");
            return false;
        }
    }

    public static bool Register(string username, string password)
    {
        try
        {
            var (salt, hash) = PasswordHelper.Create(password);
            using var conn = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Users (Username, Salt, Hash) VALUES (@u, @s, @h)", conn);
            cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
            cmd.Parameters.Add("@s", SqlDbType.VarBinary, 16).Value = salt;
            cmd.Parameters.Add("@h", SqlDbType.VarBinary, 32).Value = hash;
            conn.Open();
            return cmd.ExecuteNonQuery() == 1;
        }
        catch (SqlException)
        {
            Logger.Log("ERROR", $"Could not create user {username}");
            return false;
        }
    }
}
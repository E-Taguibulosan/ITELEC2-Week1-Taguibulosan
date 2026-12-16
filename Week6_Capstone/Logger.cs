static class Logger
{
    private static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CanteenOrders");

    public static string LogPath => Path.Combine(Dir, "app.log");

    public static void Log(string level, string message)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.AppendAllText(LogPath,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] v{Application.ProductVersion} {message}{Environment.NewLine}");
        }
        catch { /* logging must never crash the app */ }
    }
}
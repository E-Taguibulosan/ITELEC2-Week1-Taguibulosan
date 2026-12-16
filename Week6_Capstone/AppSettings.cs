static class AppSettings
{
    private static readonly string Dir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CanteenOrders");
    private static string FilePath => Path.Combine(Dir, "settings.txt");

    public static void SaveLastItem(string item)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, item);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Logger.Log("ERROR", "Could not save settings: " + ex.Message);
            MessageBox.Show("Your settings could not be saved.");
        }
    }

    public static string LoadLastItem()
    {
        try { return File.Exists(FilePath) ? File.ReadAllText(FilePath) : ""; }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException) { return ""; }
    }
}
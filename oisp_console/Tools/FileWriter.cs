namespace oisp_console.Tools;

public static class FileWriter
{
    public static readonly string StorageDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data");
    
    public static void WriteToFile(string filename, string content)
    {
        File.WriteAllText(Path.Combine(StorageDirectory, filename), content);
    }

    public static string? ReadFromFile(string filename)
    {
        if (!File.Exists(Path.Combine(StorageDirectory, filename)))
            return null;
        
        return File.ReadAllText(Path.Combine(StorageDirectory, filename));
    }
}
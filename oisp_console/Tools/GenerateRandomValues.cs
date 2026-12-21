using System.Text;

namespace oisp_console.Tools;

public static class GenerateRandomValues
{
    public static string[] names = { "Ugljesa", "Petar", "Darko", "Milica", "Milena", "Zarko" };
    public static string[] lastnames = { "Starcevic", "Markovic", "Grujic", "Desankovic", "Peric", "Milikic" };
    public static string[] bookStart = { "Above the ", "Across the ", "In the ", "Of the " };
    public static string[] bookEnd = { "Skies", "Floor", "Stars", "Seas", "Fields" };
    public static string[] cities = { "Novi Sad", "Beograd", "Zrenjanin", "Bec", "Nis" };
    public static string[] countries = { "Srbija", "Crna Gora", "Belgija", "Rusija", "Ukrajina" };
    
    public static string GetRandomString(string[] strings)
    {
        return strings[new Random().Next(strings.Length)];
    }

    public static string GenerateRandomNumbers(int amount)
    {
        string allowed = "0123456789";
        StringBuilder sb = new();
        for (int i = 0; i < amount; i++)
        {
            sb.Append(allowed[new Random().Next(allowed.Length)]);
        }

        return sb.ToString();
    }
}
namespace oisp_console.Repositories;

public static class Linker
{
    static Dictionary<Type, Repo<object>> repos = [];

    public static void LinkRepo(Type t, Repo<object> r)
    {
        repos.Add(t, r);
    }
    
    public static void LinkAll()
    {
        
    }

    public static void Link(Type t)
    {
        if (!repos.ContainsKey(t))
            throw new KeyNotFoundException("That type hasnt been registered yet");

        Repo<object> repo = repos[t];

        var links = t.GetProperties().Where(p => p.PropertyType.IsClass);

        foreach (var prop in links)
        {
            
        }
    }
}
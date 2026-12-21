using System.Reflection;
using System.Runtime.CompilerServices;
using oisp_console.Attributes;
using oisp_console.Models;
using oisp_console.Models.Keys;
using oisp_console.Repositories;

namespace oisp_console.Tools;

using GRV = GenerateRandomValues;

public class ModelIO
{
    List<object> repos = [
        new Repo<Adresa>(),
        new Repo<Autor>(),
        new Repo<Izdavac>(),
        new Repo<Knjiga>(),
        new Repo<Kupovina>(),
        new Repo<Posetilac>()
    ];

    public ModelIO AddRepo(object repo) {
        repos.Add(repo);
        return this;
    }

    public void DoIO()
    {
        var temp = (Repo<Adresa>)repos[0];
        temp.Add(new(GRV.GetRandomString(GRV.names) + GRV.GetRandomString(GRV.lastnames),
            GRV.GenerateRandomNumbers(2), GRV.GetRandomString(GRV.cities),
            GRV.GetRandomString(GRV.countries)));
        temp.Add(new(GRV.GetRandomString(GRV.names) + GRV.GetRandomString(GRV.lastnames),
            GRV.GenerateRandomNumbers(2), GRV.GetRandomString(GRV.cities),
            GRV.GetRandomString(GRV.countries)));

        Read();

        string input;
        while(true)
        {
            Console.WriteLine("\t=====");
            Console.WriteLine("0. Adresa");
            Console.WriteLine("1. Autor");
            Console.WriteLine("2. Izdavac");
            Console.WriteLine("3. Knjiga");
            Console.WriteLine("4. Kupovina");
            Console.WriteLine("5. Posetilac");
            Console.WriteLine("Select model type:");
            input = Console.ReadLine();

            if (input == "exit")
                break;

            if (!int.TryParse(input, out int a))
            {
                Console.WriteLine("Not valid");
                continue;
            }

            switch (a)
            {
                case 0:
                    DoAdresa();
                    break;
                case 1:
                    DoAutor();
                    break;
                case 2:
                    DoIzdavac();
                    break;
                case 3:
                    DoKnjiga();
                    break;
                case 4:
                    DoKupovina();
                    break;
                case 5:
                    DoPosetilac();
                    break;
                default:
                    Console.WriteLine("Broj van opsega\n");
                    break;
            }

        }

        FileWriter.WriteToFile("adrese.csv", CSVSerializer.SerializeCollection(((Repo<Adresa>)repos[0]).GetEntries()));
        FileWriter.WriteToFile("autori.csv", CSVSerializer.SerializeCollection(((Repo<Autor>)repos[1]).GetEntries()));
        FileWriter.WriteToFile("izadavaci.csv", CSVSerializer.SerializeCollection(((Repo<Izdavac>)repos[2]).GetEntries()));
        FileWriter.WriteToFile("knjige.csv", CSVSerializer.SerializeCollection(((Repo<Knjiga>)repos[3]).GetEntries()));
        FileWriter.WriteToFile("kupovine.csv", CSVSerializer.SerializeCollection(((Repo<Kupovina>)repos[4]).GetEntries()));
        FileWriter.WriteToFile("posetioci.csv", CSVSerializer.SerializeCollection(((Repo<Posetilac>)repos[5]).GetEntries()));
    }

    private void Read()
    {
        ((Repo<Adresa>)repos[0]).AddRange(CSVSerializer.DeserializeCollection<Adresa>(FileWriter.ReadFromFile("adrese.csv") ?? throw new NullReferenceException("Path not found")));
        ((Repo<Autor>)repos[1]).AddRange(CSVSerializer.DeserializeCollection<Autor>(FileWriter.ReadFromFile("autori.csv") ?? throw new NullReferenceException("Path not found")));
        ((Repo<Izdavac>)repos[2]).AddRange(CSVSerializer.DeserializeCollection<Izdavac>(FileWriter.ReadFromFile("izadavaci.csv") ?? throw new NullReferenceException("Path not found")));
        ((Repo<Knjiga>)repos[3]).AddRange(CSVSerializer.DeserializeCollection<Knjiga>(FileWriter.ReadFromFile("knjige.csv") ?? throw new NullReferenceException("Path not found")));
        ((Repo<Kupovina>)repos[4]).AddRange(CSVSerializer.DeserializeCollection<Kupovina>(FileWriter.ReadFromFile("kupovine.csv") ?? throw new NullReferenceException("Path not found")));
        ((Repo<Posetilac>)repos[5]).AddRange(CSVSerializer.DeserializeCollection<Posetilac>(FileWriter.ReadFromFile("posetioci.csv") ?? throw new NullReferenceException("Path not found")));
    }

    void Link()
    {
        // TODO
    }

    void PrintService()
    {
        Console.WriteLine();
        Console.WriteLine("0. List n");
        Console.WriteLine("1. Get by key");
        Console.WriteLine("2. Insert");
        Console.WriteLine("3. Delete by key");
    }

    private void DoPosetilac()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                
                ListValues<Posetilac>();
                break;
            case 1:
                GetByKey<Posetilac>();
                break;
            case 2:
                Insert<Posetilac>();
                break;
            case 3:
                Remove<Posetilac>();
                break;
        }
    }

    private void DoKupovina()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                
                ListValues<Kupovina>();
                break;
            case 1:
                GetByKey<Kupovina>();
                break;
            case 2:
                Insert<Kupovina>();
                break;
            case 3:
                Remove<Kupovina>();
                break;
        }
    }

    private void DoKnjiga()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                
                ListValues<Knjiga>();
                break;
            case 1:
                GetByKey<Knjiga>();
                break;
            case 2:
                Insert<Knjiga>();
                break;
            case 3:
                Remove<Knjiga>();
                break;
        }
    }

    private void DoIzdavac()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                
                ListValues<Izdavac>();
                break;
            case 1:
                GetByKey<Izdavac>();
                break;
            case 2:
                Insert<Izdavac>();
                break;
            case 3:
                Remove<Izdavac>();
                break;
        }
    }

    private void DoAutor()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                
                ListValues<Autor>();
                break;
            case 1:
                GetByKey<Autor>();
                break;
            case 2:
                Insert<Autor>();
                break;
            case 3:
                Remove<Autor>();
                break;
        }
    }

    private void DoAdresa()
    {
        PrintService();
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 0:
                ListValues<Adresa>();
                break;
            case 1:
                GetByKey<Adresa>();
                break;
            case 2:
                Insert<Adresa>();
                break;
            case 3:
                Remove<Adresa>();
                break;
        }
    }

    void ListValues<T>() where T : class
    {
        Repo<T> repo = repos.FirstOrDefault(r => r.GetType().GetGenericArguments()[0] == typeof(T)) as Repo<T> 
            ?? throw new ArgumentException($"Repo for type {typeof(T)} doesnt exist");

        Console.Write("n = ");
        int n = Convert.ToInt32(Console.ReadLine());
        
        Console.WriteLine('[');
        foreach (var i in repo.GetEntries().Take(n))
        {
            Console.WriteLine(ModelSerializer.Serialize(i, 1) + ",\n");
        }
        Console.WriteLine(']');
    }

    void GetByKey<T>() where T : class
    {
        Repo<T> repo = repos.FirstOrDefault(r => r.GetType().GetGenericArguments()[0] == typeof(T)) as Repo<T> 
            ?? throw new ArgumentException($"Repo for type {typeof(T)} doesnt exist");
        
        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is not null);
        
        Console.WriteLine($"Insert {properties.Count()} key values");
        object[] keys = new object[properties.Count()];
        int a = 0;
        foreach (var p in properties)
        {
            Console.Write($"{p.Name} = ");
            string value = Console.ReadLine()!;
            keys[a++] = CSVSerializer.DeserializeProperty(value, p);
        }

        Console.WriteLine(ModelSerializer.Serialize(repo.Get(new ModelKey(keys))));
    }

    void Insert<T>() where T : class
    {
        Repo<T> repo = repos.FirstOrDefault(r => r.GetType().GetGenericArguments()[0] == typeof(T)) as Repo<T> 
            ?? throw new ArgumentException($"Repo for type {typeof(T)} doesnt exist");
        
        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<WahAttribute>() is null);
        T newElem = (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

        foreach (var p in properties)
        {
            Console.Write($"{p.Name} = ");
            string input = Console.ReadLine()!;
            p.SetValue(newElem, CSVSerializer.DeserializeValue(input, p.PropertyType));
        }

        repo.Add(newElem);
    }

    void Remove<T>() where T: class
    {
        Repo<T> repo = repos.FirstOrDefault(r => r.GetType().GetGenericArguments()[0] == typeof(T)) as Repo<T> 
            ?? throw new ArgumentException($"Repo for type {typeof(T)} doesnt exist");
        
        var properties = typeof(T).GetProperties().Where(p => p.GetCustomAttribute<KiAttribute>() is not null);
        
        Console.WriteLine($"Insert {properties.Count()} key values");
        object[] keys = new object[properties.Count()];
        int a = 0;
        foreach (var p in properties)
        {
            Console.Write($"{p.Name} = ");
            string value = Console.ReadLine()!;
            keys[a++] = CSVSerializer.DeserializeProperty(value, p);
        }

        repo.Remove(new ModelKey(keys));
    }
}

using System.Collections;
using oisp_console.Models;
using oisp_console.Tools;

List<int> _values = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

IEnumerable<int> RemoveRange(Func<int, bool> predicate)
{
    foreach (var val in _values.ToList())
    {
        if (predicate(val))
        {
            _values.Remove(val);
            yield return val;
        }
    }
}

Knjiga k = new();
Autor a = new();
Adresa add = new("janka", 17, "novi sad", "srbija");

k.Autori.Add(a);
k.Naziv = "Knjiga";

a.Knjige.Add(k);
a.Ime = "Autor";
a.BrojLicne = "982376498";
a.Adresa = add;

Console.WriteLine(ModelSerializer.Serialize(a));
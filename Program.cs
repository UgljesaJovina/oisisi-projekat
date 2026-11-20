using System.Collections;
using oisp_console.Models;
using oisp_console.Tools;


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
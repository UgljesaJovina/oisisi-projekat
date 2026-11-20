using oisp_console.Attributes;

namespace oisp_console.Models;

public class Adresa
{
    private string ulica;
    private string broj;
    private string grad;
    private string drzava;
    
    [Ki(0)] public string Ulica { get => ulica; set { if (value is not null) ulica = value; } }
    [Ki(1)] public string Broj { get => broj; set => broj = value; }
    [Ki(2)] public string Grad { get => grad; set { if (value is not null) grad = value; } }
    [Ki(3)] public string Drzava { get => drzava; set { if (value is not null) drzava = value; } }

    public Adresa(string ulica, string broj, string grad, string drzava)
    {
        Ulica = ulica;
        Broj = broj;
        Grad = grad;
        Drzava = drzava;
    }

    public Adresa()
    {
    }
}
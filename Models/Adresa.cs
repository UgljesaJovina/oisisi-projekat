using oisp_console.Attributes;

namespace oisp_console.Models;

public class Adresa
{
    private string? ulica;
    private int broj;
    private string? grad;
    private string? drzava;
    
    [Key] public string? Ulica { get => ulica; set => ulica = value; }
    [Key] public int Broj { get => broj; set => broj = value; }
    [Key] public string? Grad { get => grad; set => grad = value; }
    [Key] public string? Drzava { get => drzava; set => drzava = value; }

    public Adresa(string ulica, int broj, string grad, string drzava)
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
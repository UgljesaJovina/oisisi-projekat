using oisp_console.Attributes;

namespace oisp_console.Models;

public class Kupovina
{
    private Posetilac posetilac;
    private Knjiga knjiga;
    private DateTime datumKupovine;
    private float ocena;
    private string? komentar;

    [Ki(0)] public Posetilac Posetilac { get => posetilac; set { if (value is not null) posetilac = value; } }
    [Ki(1)] public Knjiga Knjiga { get => knjiga; set { if (value is not null) knjiga = value; } }
    [Ki(2)] public DateTime DatumKupovine { get => datumKupovine; set => datumKupovine = value;  }
    public float Ocena { get => ocena; set { if (value < 1) ocena = 1; else if (value > 5) ocena = 5; else ocena = value; } }
    public string? Komentar { get => komentar; set => komentar = value; }

    public Kupovina(Posetilac posetilac, Knjiga knjiga, DateTime datumKupovine, float ocena, string komentar)
    {
        Posetilac = posetilac;
        Knjiga = knjiga;
        DatumKupovine = datumKupovine;
        Ocena = ocena;
        Komentar = komentar;
    }

    public Kupovina()
    {
    }
}
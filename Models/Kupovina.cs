using oisp_console.Attributes;

namespace oisp_console.Models;

public class Kupovina
{
    private Posetilac posetilac;
    private Knjiga knjiga;
    private DateTime datumKupovine;
    private float ocena;
    private string? komentar;

    [Key] public Posetilac Posetilac { get => posetilac; set { if (value is not null) posetilac = value; } }
    [Key] public Knjiga Knjiga { get => knjiga; set { if (value is not null) knjiga = value; } }
    [Key] public DateTime DatumKupovine { get => datumKupovine; set => datumKupovine = value;  }
    public float Ocena { get => ocena; set { if (value >= 1 && value <= 5) ocena = value; } }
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
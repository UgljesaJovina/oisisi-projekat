using oisp_console.Attributes;

namespace oisp_console.Models;

public class Knjiga
{
    private string iSBN;
    private string naziv;
    private string zanr;
    private DateTime godinaIzdanja;
    private float cena;
    private uint brojStrana;
    private List<Autor> autori = [];
    private Izdavac izdavac;
    private List<Posetilac> kupci = [];
    private List<Posetilac> wishlisters = [];

    [Key] public string ISBN { get => iSBN; set { if (value is not null) iSBN = value; } }
    public string Naziv { get => naziv; set => naziv = value; }
    public string Zanr { get => zanr; set => zanr = value; }
    public DateTime GodinaIzdanja { get => godinaIzdanja; set => godinaIzdanja = value; }
    public float Cena { get => cena; set => cena = value; }
    public uint BrojStrana { get => brojStrana; set => brojStrana = value; }
    public List<Autor> Autori { get => autori; set => autori = value; }
    public Izdavac Izdavac { get => izdavac; set => izdavac = value; }
    public List<Posetilac> Kupci { get => kupci; set => kupci = value; }
    public List<Posetilac> Wishlisters { get => wishlisters; set => wishlisters = value; }

    public Knjiga(string iSBN, string naziv, string zanr, DateTime godinaIzdanja, float cena, uint brojStrana,
                  List<Autor> autori, Izdavac izdavac, List<Posetilac> kupci, List<Posetilac> wishlisters)
    {
        ISBN = iSBN;
        Naziv = naziv;
        Zanr = zanr;
        GodinaIzdanja = godinaIzdanja;
        Cena = cena;
        BrojStrana = brojStrana;
        Autori = autori;
        Izdavac = izdavac;
        Kupci = kupci;
        Wishlisters = wishlisters;
    }

    public Knjiga()
    {
    }
}
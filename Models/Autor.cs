using oisp_console.Attributes;

namespace oisp_console.Models;

public class Autor
{
    private string ime;
    private string prezime;
    private DateTime datumRodjenja;
    private Adresa? adresa;
    private string? brojTelefona;
    private string? emailAdresa;
    private string brojLicne;
    private int godineIskustva;
    private List<Knjiga> knjige = [];

    public Autor()
    {
    }

    public Autor(string ime, string prezime, DateTime datumRodjenja, Adresa adresa, string brojTelefona,
                 string emailAdresa, string brojLicne, int godineIskustva, List<Knjiga> knjige)
    {
        Ime = ime;
        Prezime = prezime;
        DatumRodjenja = datumRodjenja;
        Adresa = adresa;
        BrojTelefona = brojTelefona;
        EmailAdresa = emailAdresa;
        BrojLicne = brojLicne;
        GodineIskustva = godineIskustva;
        Knjige = knjige;
    }

    public string Ime { get => ime; set => ime = value; }
    public string Prezime { get => prezime; set => prezime = value; }
    public DateTime DatumRodjenja { get => datumRodjenja; set => datumRodjenja = value; }
    public Adresa? Adresa { get => adresa; set => adresa = value; }
    public string? BrojTelefona { get => brojTelefona; set => brojTelefona = value; }
    public string? EmailAdresa { get => emailAdresa; set => emailAdresa = value; }
    [Key] public string BrojLicne { get => brojLicne; set { if (value is not null) brojLicne = value; } }
    public int GodineIskustva { get => godineIskustva; set => godineIskustva = value; }
    public List<Knjiga> Knjige { get => knjige; set => knjige = value; }
}
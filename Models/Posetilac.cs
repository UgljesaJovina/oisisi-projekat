using oisp_console.Attributes;

namespace oisp_console.Models;

public class Posetilac
{
    private string brojClanskeKarte;
    private string ime;
    private string prezime;
    private DateTime datumRodjenja;
    private Adresa adresa;
    private string brojTelefona;
    private string emailAdresa;
    private int trenutnaGodinaClanstva;
    private StatusPosetioca status; // P - redovan, B - VIP
    private double prosecnaOcenaRecenzija;
    private List<Knjiga> kupljeneKnjige = [];
    private List<Knjiga> listaZelja = [];

    [Key] public string BrojClanskeKarte { get => brojClanskeKarte; set { if (value is not null) brojClanskeKarte = value; } }
    public string Ime { get => ime; set => ime = value; }
    public string Prezime { get => prezime; set => prezime = value; }
    public DateTime DatumRodjenja { get => datumRodjenja; set => datumRodjenja = value; }
    public Adresa Adresa { get => adresa; set => adresa = value; }
    public string BrojTelefona { get => brojTelefona; set => brojTelefona = value; }
    public string EmailAdresa { get => emailAdresa; set => emailAdresa = value; }
    public int TrenutnaGodinaClanstva { get => trenutnaGodinaClanstva; set => trenutnaGodinaClanstva = value; }
    public StatusPosetioca Status { get => status; set => status = value; }
    public double ProsecnaOcenaRecenzija { get => prosecnaOcenaRecenzija; set => prosecnaOcenaRecenzija = value; }
    public List<Knjiga> KupljeneKnjige { get => kupljeneKnjige; set => kupljeneKnjige = value; }
    public List<Knjiga> ListaZelja { get => listaZelja; set => listaZelja = value; }

    public Posetilac(string brojClanskeKarte, string ime, string prezime, DateTime datumRodjenja, Adresa adresa,
                     string brojTelefona, string emailAdresa, int trenutnaGodinaClanstva, StatusPosetioca status,
                     double prosecnaOcenaRecenzija, List<Knjiga> kupljeneKnjige, List<Knjiga> listaZelja)
    {
        BrojClanskeKarte = brojClanskeKarte;
        Ime = ime;
        Prezime = prezime;
        DatumRodjenja = datumRodjenja;
        Adresa = adresa;
        BrojTelefona = brojTelefona;
        EmailAdresa = emailAdresa;
        TrenutnaGodinaClanstva = trenutnaGodinaClanstva;
        Status = status;
        ProsecnaOcenaRecenzija = prosecnaOcenaRecenzija;
        KupljeneKnjige = kupljeneKnjige;
        ListaZelja = listaZelja;
    }

    public Posetilac()
    {
    }
}
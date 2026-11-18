namespace oisp_console.Models;

public class Izdavac
{
    private string sifra;
    private string naziv;
    private Autor sef;
    private List<Autor> autori;
    private List<Knjiga> knjige;

    public string Sifra { get => sifra; set => sifra = value; }
    public string Naziv { get => naziv; set => naziv = value; }
    public Autor Sef { get => sef; set => sef = value; }
    public List<Autor> Autori { get => autori; set => autori = value; }
    public List<Knjiga> Knjige { get => knjige; set => knjige = value; }

    public Izdavac(string sifra, string naziv, Autor sef, List<Autor> autori, List<Knjiga> knjige)
    {
        Sifra = sifra;
        Naziv = naziv;
        Sef = sef;
        Autori = autori;
        Knjige = knjige;
    }
}
namespace YMH219_NotepadApp;

public class Not
{
    public string Baslik { get; set; }
    public string Icerik { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime DuzenlemeTarihi { get; set; }

    public Not()
    {
        this.Baslik = "";
        this.Icerik = "";
    }

    public Not(string baslik, string icerik)
    {
        DateTime simdi = DateTime.Now;
        this.Baslik = baslik;
        this.Icerik = icerik;
        this.OlusturmaTarihi = simdi;
        this.DuzenlemeTarihi = simdi;
    }

    public override string ToString()
    {
        return Baslik;
    }
}

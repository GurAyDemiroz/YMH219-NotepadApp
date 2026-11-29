namespace YMH219_NotepadApp;

public class Not
{
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime DuzenlemeTarihi { get; set; }

    public Not()
    {
    }

    public Not(string baslik, string icerik)
    {
        this.Baslik = baslik;
        this.Icerik = icerik;
        this.OlusturmaTarihi = DateTime.Now;
        this.DuzenlemeTarihi = DateTime.Now;
    }

    public override string ToString()
    {
        return Baslik;
    }
}

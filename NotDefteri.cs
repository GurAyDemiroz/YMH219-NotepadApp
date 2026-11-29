namespace YMH219_NotepadApp;

public class NotDefteri
{
    public List<Not> Notlar { get; private set; }

    public NotDefteri()
    {
        this.Notlar = new List<Not>();
    }

    public void Ekle(Not not)
    {
        Notlar.Add(not);
    }

    public void Sil(Not not)
    {
        Notlar.Remove(not);
    }

    public void Guncelle(Not not, string baslik, string icerik)
    {
        not.Baslik = baslik;
        not.Icerik = icerik;
        not.DuzenlemeTarihi = DateTime.Now;
    }
}

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace YMH219_NotepadApp;

public class NotDefteri
{
    public List<Not> Notlar { get; private set; }
    string dosyaYolu;

    public NotDefteri(string dosyaYolu)
    {
        this.dosyaYolu = dosyaYolu;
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

    public void Kaydet()
    {
        JsonSerializerOptions ayarlar = new JsonSerializerOptions();
        ayarlar.WriteIndented = true;
        ayarlar.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
        string json = JsonSerializer.Serialize(Notlar, ayarlar);

        using (StreamWriter yazici = new StreamWriter(dosyaYolu))
        {
            yazici.Write(json);
        }
    }

    public bool Yukle()
    {
        if (!File.Exists(dosyaYolu))
        {
            return false;
        }

        string json;
        using (StreamReader okuyucu = new StreamReader(dosyaYolu))
        {
            json = okuyucu.ReadToEnd();
        }

        List<Not>? okunan = JsonSerializer.Deserialize<List<Not>>(json);
        if (okunan == null)
        {
            throw new JsonException("Dosyada not listesi bulunamadı.");
        }

        Notlar = okunan;
        return true;
    }

    public string BozukDosyayiYedekle()
    {
        string yedekYolu = dosyaYolu + ".bozuk";
        File.Copy(dosyaYolu, yedekYolu, true);
        return yedekYolu;
    }
}

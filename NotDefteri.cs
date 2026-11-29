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

    public Not YeniNotEkle(string baslik, string icerik)
    {
        Not yeniNot = new Not(baslik, icerik);
        Notlar.Add(yeniNot);
        return yeniNot;
    }

    public bool NotuSil(Not silinecek)
    {
        return Notlar.Remove(silinecek);
    }

    public void Guncelle(Not not, string baslik, string icerik)
    {
        not.Baslik = baslik;
        not.Icerik = icerik;
        not.DuzenlemeTarihi = DateTime.Now;
    }

    public List<Not> Ara(string kelime)
    {
        List<Not> sonuc = new List<Not>();
        kelime = kelime.ToLower();
        foreach (Not not in Notlar)
        {
            if (not.Baslik.ToLower().Contains(kelime) || not.Icerik.ToLower().Contains(kelime))
            {
                sonuc.Add(not);
            }
        }
        return sonuc;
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

        List<Not>? dosyadakiNotlar = JsonSerializer.Deserialize<List<Not>>(json);
        if (dosyadakiNotlar != null)
        {
            Notlar = dosyadakiNotlar;
            return true;
        }
        throw new JsonException("notlar.json içinde not listesi yok.");
    }

    public void TxtOlarakKaydet(Not not, string yol)
    {
        string tarihBicimi = "dd.MM.yyyy HH:mm";
        string[] basliklar = { not.Baslik, "Oluşturma: " + not.OlusturmaTarihi.ToString(tarihBicimi), "Düzenleme: " + not.DuzenlemeTarihi.ToString(tarihBicimi), "" };

        using (StreamWriter dosya = new StreamWriter(yol))
        {
            for (int i = 0; i < basliklar.Length; i++)
            {
                dosya.WriteLine(basliklar[i]);
            }
            string[] icerikSatirlari = not.Icerik.Split('\n');
            for (int i = 0; i < icerikSatirlari.Length; i++)
            {
                dosya.WriteLine(icerikSatirlari[i]);
            }
        }
    }

    public string BozukDosyayiYedekle()
    {
        string yedekYolu = dosyaYolu + ".bozuk";
        File.Copy(dosyaYolu, yedekYolu, true);
        return yedekYolu;
    }
}

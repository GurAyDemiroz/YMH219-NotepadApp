# YMH219 - Not Defteri Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Windows Forms ile yaptığım, notları bilgisayarda kalıcı olarak saklayan bir not defteri.

Notlar `notlar.json` dosyasına JSON olarak kaydediliyor, uygulama kapatılıp açılınca dosyadan geri yükleniyor. Seçilen bir not düz metin (.txt) dosyası olarak dışa aktarılabiliyor.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms (ListBox, TextBox, RichTextBox, MenuStrip, StatusStrip, SaveFileDialog)
- Serileştirme: `System.Text.Json` (`JsonSerializer`)
- Dosya işlemleri: `System.IO` (`StreamReader`, `StreamWriter`, `File`)
- Harici NuGet paketi kullanılmadı, `System.Text.Json` .NET'in içinde geliyor.

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-NotepadApp.git
   ```
2. `YMH219-NotepadApp.csproj` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli).
3. F5 ile çalıştırın. Komut satırından çalıştırmak için proje klasöründe `dotnet run` yazmanız yeterli.

Notlar programın çalıştığı klasördeki `notlar.json` dosyasına yazılıyor (Visual Studio'dan çalıştırınca `bin\Debug\net10.0-windows\notlar.json`). Dosya yoksa ilk kayıtta oluşturuluyor.

## Kullanım

- **Yeni Not**: editörü temizler. Başlık ve içerik yazıp **Kaydet**'e basınca not listeye eklenir.
- Listeden bir not seçince başlığı, içeriği ve tarihleri sağda görünür. Değiştirip **Kaydet** (ya da Ctrl+S) ile güncellenir.
- **Sil**: seçili notu onay aldıktan sonra siler.
- **TXT Dışa Aktar**: seçili notu başlık, tarihler ve içerikle birlikte bir .txt dosyasına yazar.
- **Ara**: yazdıkça başlığında ya da içeriğinde aranan kelime geçen notlar listelenir.
- **Dosya** menüsü: Kaydet (Ctrl+S), Dosyadan Yeniden Yükle, Seçili Notu TXT Olarak Aktar, Çıkış.

## Özellikler

- Not ekleme, listeleme, düzenleme ve silme
- Her notun oluşturma ve son düzenleme tarihi tutuluyor ve gösteriliyor. Hiçbir şey değiştirmeden kaydedince düzenleme tarihi değişmiyor.
- Notlar her ekleme, güncelleme ve silmeden sonra `notlar.json` dosyasına otomatik kaydediliyor, açılışta otomatik yükleniyor.
- TXT olarak dışa aktarma (SaveFileDialog + StreamWriter). Başlıkta dosya adında kullanılamayan bir karakter varsa `_` yapılıyor.
- Başlıkta ve içerikte arama (büyük/küçük harf fark etmiyor)
- Hata yönetimi:
  - Kayıt dosyası yoksa boş not defteri açılıyor ve durum çubuğunda yazıyor.
  - Dosya bozuksa (JSON okunamıyorsa) hata mesajı çıkıyor, bozuk dosyanın bir kopyası `notlar.json.bozuk` adıyla saklanıyor. Böylece içindeki veri kaybolmuyor.
  - Dosya yazılamazsa (izin yoksa vb.) hata mesajı gösteriliyor, uygulama kapanmıyor.
  - Başlık boşsa not kaydedilmiyor.
- Kaydedilmemiş değişiklik varken çıkarken ya da yeni not açarken onay soruluyor.
- Durum çubuğunda son yapılan işlem ve toplam not sayısı görünüyor.

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `Not` | Tek bir not: `Baslik`, `Icerik`, `OlusturmaTarihi`, `DuzenlemeTarihi` |
| `NotDefteri` | Notları `List<Not>` içinde tutar. `Ekle`, `Sil`, `Guncelle`, `Ara`, JSON için `Kaydet`/`Yukle`, `TxtOlarakKaydet` |
| `Form1` | Arayüz ve olaylar. Dosya hatalarını yakalayıp kullanıcıya mesajla gösterir. |

## notlar.json Örneği

```json
[
  {
    "Baslik": "Market listesi",
    "Icerik": "Süt, ekmek, peynir\nDomates, biber, çay",
    "OlusturmaTarihi": "2026-11-29T16:05:10.8084814+03:00",
    "DuzenlemeTarihi": "2026-11-29T16:07:43.1366512+03:00"
  }
]
```

Türkçe harfler `ş` gibi kaçış kodlarına çevrilmesin diye serileştirmede `JavaScriptEncoder.Create(UnicodeRanges.All)` kullandım.

## Ekran Görüntüleri

Ana ekran, seçili not ve tarihleri:

![Ana ekran](ekran-goruntuleri/ana-ekran.png)

Arama ("çay" kelimesi notun içeriğinde geçiyor):

![Arama](ekran-goruntuleri/arama.png)

Bozuk kayıt dosyası uyarısı:

![Bozuk dosya uyarısı](ekran-goruntuleri/bozuk-dosya-uyarisi.png)

TXT olarak dışa aktarılan not:

![TXT dışa aktarma](ekran-goruntuleri/txt-disa-aktarma.png)

Kaydedilen `notlar.json` dosyası:

![notlar.json](ekran-goruntuleri/notlar-json.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Kaydet'e basmadan listeden başka bir nota geçilirse yapılan değişiklik kaybolur. Çıkarken ve Yeni Not'ta soruluyor ama not değiştirirken sorulmuyor.
- `notlar.json` programın klasörüne yazılıyor. Program yazma izni olmayan bir klasöre (ör. Program Files) konursa notlar kaydedilemez, bu durumda hata mesajı çıkıyor.
- İçerik için RichTextBox kullandım ama kalın, renkli gibi biçimlendirmeler kaydedilmiyor; notlar düz metin olarak saklanıyor.
- Kategori ya da etiket desteği yok.
- Arama küçük harfe çevirerek yapılıyor ve Windows'un dil ayarını kullanıyor; Türkçe ayarda "I" harfi "ı" olarak aranıyor.
- Windows Forms kullandığı için sadece Windows'ta çalışıyor.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101

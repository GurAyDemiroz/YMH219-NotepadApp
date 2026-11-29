using System.Text.Json;

namespace YMH219_NotepadApp;

public partial class Form1 : Form
{
    NotDefteri defter = new NotDefteri(Path.Combine(Application.StartupPath, "notlar.json"));
    List<Not> gorunenNotlar = new List<Not>();
    Not? seciliNot = null;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        KayitliNotlariAc();
    }

    void KayitliNotlariAc()
    {
        try
        {
            if (defter.Yukle())
            {
                DurumYaz(defter.Notlar.Count + " not dosyadan yüklendi");
            }
            else
            {
                DurumYaz("Kayıt dosyası bulunamadı, boş not defteri açıldı");
            }
        }
        catch (JsonException)
        {
            string yedek = defter.BozukDosyayiYedekle();
            MessageBox.Show("Kayıt dosyası bozuk olduğu için okunamadı.\nBozuk dosyanın bir kopyası alındı:\n" + yedek,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumYaz("Kayıt dosyası bozuk, okunamadı");
        }
        catch (Exception hata)
        {
            MessageBox.Show("Kayıt dosyası okunamadı:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            DurumYaz("Kayıt dosyası okunamadı");
        }

        EditoruTemizle();
        ListeyiGuncelle();
    }

    void DosyayaKaydet()
    {
        try
        {
            defter.Kaydet();
        }
        catch (Exception hata)
        {
            MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void ListeyiGuncelle()
    {
        gorunenNotlar = defter.Ara(txtAra.Text.Trim());
        lstNotlar.Items.Clear();
        for (int i = 0; i < gorunenNotlar.Count; i++)
        {
            lstNotlar.Items.Add(gorunenNotlar[i]);
        }

        if (seciliNot != null)
        {
            lstNotlar.SelectedIndex = gorunenNotlar.IndexOf(seciliNot);
        }
    }

    void NotuGoster(Not not)
    {
        txtBaslik.Text = not.Baslik;
        rtbIcerik.Text = not.Icerik;
        TarihYaz(not);
    }

    void TarihYaz(Not not)
    {
        lblTarih.Text = "Oluşturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm") + "\n"
            + "Düzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
    }

    void EditoruTemizle()
    {
        seciliNot = null;
        lstNotlar.ClearSelected();
        txtBaslik.Clear();
        rtbIcerik.Clear();
        lblTarih.Text = "Yeni not (henüz kaydedilmedi)";
    }

    bool DegisiklikVar()
    {
        if (seciliNot == null)
        {
            return txtBaslik.Text.Trim() != "" || rtbIcerik.Text.Trim() != "";
        }
        return txtBaslik.Text.Trim() != seciliNot.Baslik || rtbIcerik.Text != seciliNot.Icerik;
    }

    void DurumYaz(string mesaj)
    {
        lblDurum.Text = mesaj + "   |   Toplam not: " + defter.Notlar.Count;
    }

    private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstNotlar.SelectedIndex == -1)
        {
            return;
        }

        Not not = gorunenNotlar[lstNotlar.SelectedIndex];
        if (not == seciliNot)
        {
            return;
        }

        seciliNot = not;
        NotuGoster(not);
    }

    private void txtAra_TextChanged(object sender, EventArgs e)
    {
        ListeyiGuncelle();
        if (txtAra.Text.Trim() == "")
        {
            DurumYaz("Arama temizlendi");
        }
        else
        {
            DurumYaz("Aramayla eşleşen not: " + gorunenNotlar.Count);
        }
    }

    private void btnYeni_Click(object sender, EventArgs e)
    {
        if (DegisiklikVar())
        {
            DialogResult cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydetmeden yeni not açılsın mı?", "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap == DialogResult.No)
            {
                return;
            }
        }

        EditoruTemizle();
        txtBaslik.Focus();
        DurumYaz("Yeni not yazılıyor");
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        string baslik = txtBaslik.Text.Trim();
        if (baslik == "")
        {
            MessageBox.Show("Başlık yazmadan not kaydedilemez.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return;
        }

        if (seciliNot == null)
        {
            seciliNot = defter.YeniNotEkle(baslik, rtbIcerik.Text);
            DurumYaz("Not eklendi: " + baslik);
        }
        else
        {
            if (!DegisiklikVar())
            {
                DurumYaz("Değişiklik yok, not zaten kayıtlı");
                return;
            }
            defter.Guncelle(seciliNot, baslik, rtbIcerik.Text);
            DurumYaz("Not güncellendi: " + baslik);
        }

        DosyayaKaydet();
        ListeyiGuncelle();
        TarihYaz(seciliNot);
    }

    private void btnSil_Click(object sender, EventArgs e)
    {
        if (seciliNot == null)
        {
            MessageBox.Show("Silinecek notu önce soldaki listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult cevap = MessageBox.Show("\"" + seciliNot.Baslik + "\" başlıklı not kalıcı olarak silinecek. Emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.No)
        {
            return;
        }

        string baslik = seciliNot.Baslik;
        defter.NotuSil(seciliNot);
        DosyayaKaydet();
        EditoruTemizle();
        ListeyiGuncelle();
        DurumYaz("Not silindi: " + baslik);
    }

    private void btnDisaAktar_Click(object sender, EventArgs e)
    {
        if (seciliNot == null)
        {
            MessageBox.Show("Dışa aktarılacak notu önce soldaki listeden seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        saveFileDialog1.FileName = DosyaAdiYap(seciliNot.Baslik) + ".txt";
        if (saveFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            defter.TxtOlarakKaydet(seciliNot, saveFileDialog1.FileName);
            DurumYaz("Not dışa aktarıldı: " + saveFileDialog1.FileName);
        }
        catch (Exception hata)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    string DosyaAdiYap(string baslik)
    {
        char[] yasakKarakterler = Path.GetInvalidFileNameChars();
        for (int i = 0; i < yasakKarakterler.Length; i++)
        {
            baslik = baslik.Replace(yasakKarakterler[i], '_');
        }
        return baslik;
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!DegisiklikVar())
        {
            return;
        }

        DialogResult cevap = MessageBox.Show("Kaydedilmemiş değişiklikler var. Kaydetmeden çıkılsın mı?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap == DialogResult.No)
        {
            e.Cancel = true;
        }
    }

    private void kaydetToolStripMenuItem_Click(object sender, EventArgs e)
    {
        btnKaydet.PerformClick();
    }

    private void yenidenYukleToolStripMenuItem_Click(object sender, EventArgs e)
    {
        KayitliNotlariAc();
    }

    private void disaAktarToolStripMenuItem_Click(object sender, EventArgs e)
    {
        btnDisaAktar.PerformClick();
    }

    private void cikisToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Close();
    }
}

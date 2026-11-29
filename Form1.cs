namespace YMH219_NotepadApp;

public partial class Form1 : Form
{
    NotDefteri defter = new NotDefteri();
    List<Not> gorunenNotlar = new List<Not>();
    Not? seciliNot = null;

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        ListeyiGuncelle();
        DurumYaz("Hazır");
    }

    void ListeyiGuncelle()
    {
        gorunenNotlar = defter.Notlar;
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

    private void btnYeni_Click(object sender, EventArgs e)
    {
        seciliNot = null;
        lstNotlar.ClearSelected();
        txtBaslik.Clear();
        rtbIcerik.Clear();
        txtBaslik.Focus();
        DurumYaz("Yeni not yazılıyor");
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        string baslik = txtBaslik.Text.Trim();
        if (baslik == "")
        {
            MessageBox.Show("Not başlığı boş olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBaslik.Focus();
            return;
        }

        if (seciliNot == null)
        {
            Not yeniNot = new Not(baslik, rtbIcerik.Text);
            defter.Ekle(yeniNot);
            seciliNot = yeniNot;
            ListeyiGuncelle();
            DurumYaz("Not eklendi: " + baslik);
        }
    }
}

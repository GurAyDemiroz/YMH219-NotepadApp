namespace YMH219_NotepadApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        menuStrip1 = new MenuStrip();
        dosyaToolStripMenuItem = new ToolStripMenuItem();
        kaydetToolStripMenuItem = new ToolStripMenuItem();
        yenidenYukleToolStripMenuItem = new ToolStripMenuItem();
        disaAktarToolStripMenuItem = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        cikisToolStripMenuItem = new ToolStripMenuItem();
        lblAra = new Label();
        txtAra = new TextBox();
        lstNotlar = new ListBox();
        btnYeni = new Button();
        btnSil = new Button();
        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblIcerik = new Label();
        rtbIcerik = new RichTextBox();
        lblTarih = new Label();
        btnKaydet = new Button();
        btnDisaAktar = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        saveFileDialog1 = new SaveFileDialog();
        menuStrip1.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip1
        //
        menuStrip1.Items.AddRange(new ToolStripItem[] { dosyaToolStripMenuItem });
        menuStrip1.BackColor = Color.FromArgb(239, 228, 205);
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(820, 24);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";
        //
        // dosyaToolStripMenuItem
        //
        dosyaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { kaydetToolStripMenuItem, yenidenYukleToolStripMenuItem, disaAktarToolStripMenuItem, toolStripSeparator1, cikisToolStripMenuItem });
        dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
        dosyaToolStripMenuItem.Size = new Size(51, 20);
        dosyaToolStripMenuItem.Text = "Dosya";
        //
        // kaydetToolStripMenuItem
        //
        kaydetToolStripMenuItem.Name = "kaydetToolStripMenuItem";
        kaydetToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
        kaydetToolStripMenuItem.Size = new Size(230, 22);
        kaydetToolStripMenuItem.Text = "Kaydet";
        kaydetToolStripMenuItem.Click += kaydetToolStripMenuItem_Click;
        //
        // yenidenYukleToolStripMenuItem
        //
        yenidenYukleToolStripMenuItem.Name = "yenidenYukleToolStripMenuItem";
        yenidenYukleToolStripMenuItem.Size = new Size(230, 22);
        yenidenYukleToolStripMenuItem.Text = "Dosyadan Yeniden Yükle";
        yenidenYukleToolStripMenuItem.Click += yenidenYukleToolStripMenuItem_Click;
        //
        // disaAktarToolStripMenuItem
        //
        disaAktarToolStripMenuItem.Name = "disaAktarToolStripMenuItem";
        disaAktarToolStripMenuItem.Size = new Size(230, 22);
        disaAktarToolStripMenuItem.Text = "Seçili Notu TXT Olarak Aktar";
        disaAktarToolStripMenuItem.Click += disaAktarToolStripMenuItem_Click;
        //
        // toolStripSeparator1
        //
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(227, 6);
        //
        // cikisToolStripMenuItem
        //
        cikisToolStripMenuItem.Name = "cikisToolStripMenuItem";
        cikisToolStripMenuItem.Size = new Size(230, 22);
        cikisToolStripMenuItem.Text = "Çıkış";
        cikisToolStripMenuItem.Click += cikisToolStripMenuItem_Click;
        //
        // lblAra
        //
        lblAra.AutoSize = true;
        lblAra.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblAra.ForeColor = Color.FromArgb(93, 64, 55);
        lblAra.Location = new Point(12, 36);
        lblAra.Name = "lblAra";
        lblAra.Size = new Size(28, 15);
        lblAra.TabIndex = 1;
        lblAra.Text = "Ara:";
        //
        // txtAra
        //
        txtAra.Location = new Point(46, 33);
        txtAra.Name = "txtAra";
        txtAra.Size = new Size(216, 23);
        txtAra.TabIndex = 2;
        txtAra.TextChanged += txtAra_TextChanged;
        //
        // lstNotlar
        //
        lstNotlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lstNotlar.BackColor = Color.FromArgb(255, 251, 240);
        lstNotlar.Font = new Font("Georgia", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
        lstNotlar.ForeColor = Color.FromArgb(93, 64, 55);
        lstNotlar.FormattingEnabled = true;
        lstNotlar.ItemHeight = 17;
        lstNotlar.Location = new Point(12, 64);
        lstNotlar.Name = "lstNotlar";
        lstNotlar.Size = new Size(250, 361);
        lstNotlar.TabIndex = 3;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
        //
        // btnYeni
        //
        btnYeni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnYeni.BackColor = Color.FromArgb(52, 101, 164);
        btnYeni.FlatAppearance.BorderSize = 0;
        btnYeni.FlatStyle = FlatStyle.Flat;
        btnYeni.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        btnYeni.ForeColor = Color.White;
        btnYeni.Cursor = Cursors.Hand;
        btnYeni.Location = new Point(12, 436);
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(120, 32);
        btnYeni.TabIndex = 4;
        btnYeni.Text = "Yeni Not";
        btnYeni.UseVisualStyleBackColor = false;
        btnYeni.Click += btnYeni_Click;
        //
        // btnSil
        //
        btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSil.BackColor = Color.FromArgb(192, 57, 43);
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.FlatStyle = FlatStyle.Flat;
        btnSil.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        btnSil.ForeColor = Color.White;
        btnSil.Cursor = Cursors.Hand;
        btnSil.Location = new Point(142, 436);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(120, 32);
        btnSil.TabIndex = 5;
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = false;
        btnSil.Click += btnSil_Click;
        //
        // lblBaslik
        //
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblBaslik.ForeColor = Color.FromArgb(93, 64, 55);
        lblBaslik.Location = new Point(280, 36);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(41, 15);
        lblBaslik.TabIndex = 6;
        lblBaslik.Text = "Başlık:";
        //
        // txtBaslik
        //
        txtBaslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtBaslik.Font = new Font("Georgia", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
        txtBaslik.ForeColor = Color.FromArgb(93, 64, 55);
        txtBaslik.Location = new Point(280, 56);
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Size = new Size(528, 27);
        txtBaslik.TabIndex = 7;
        //
        // lblIcerik
        //
        lblIcerik.AutoSize = true;
        lblIcerik.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblIcerik.ForeColor = Color.FromArgb(93, 64, 55);
        lblIcerik.Location = new Point(280, 90);
        lblIcerik.Name = "lblIcerik";
        lblIcerik.Size = new Size(43, 15);
        lblIcerik.TabIndex = 8;
        lblIcerik.Text = "İçerik:";
        //
        // rtbIcerik
        //
        rtbIcerik.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbIcerik.BackColor = Color.FromArgb(255, 249, 196);
        rtbIcerik.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 162);
        rtbIcerik.Location = new Point(280, 110);
        rtbIcerik.Name = "rtbIcerik";
        rtbIcerik.Size = new Size(528, 315);
        rtbIcerik.TabIndex = 9;
        rtbIcerik.Text = "";
        //
        // lblTarih
        //
        lblTarih.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTarih.AutoSize = true;
        lblTarih.ForeColor = Color.FromArgb(141, 110, 99);
        lblTarih.Location = new Point(280, 437);
        lblTarih.Name = "lblTarih";
        lblTarih.Size = new Size(12, 15);
        lblTarih.TabIndex = 10;
        lblTarih.Text = "-";
        //
        // btnKaydet
        //
        btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnKaydet.BackColor = Color.FromArgb(46, 125, 50);
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.FlatStyle = FlatStyle.Flat;
        btnKaydet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        btnKaydet.ForeColor = Color.White;
        btnKaydet.Cursor = Cursors.Hand;
        btnKaydet.Location = new Point(568, 436);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(115, 32);
        btnKaydet.TabIndex = 11;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = false;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnDisaAktar
        //
        btnDisaAktar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDisaAktar.BackColor = Color.FromArgb(121, 85, 72);
        btnDisaAktar.FlatAppearance.BorderSize = 0;
        btnDisaAktar.FlatStyle = FlatStyle.Flat;
        btnDisaAktar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        btnDisaAktar.ForeColor = Color.White;
        btnDisaAktar.Cursor = Cursors.Hand;
        btnDisaAktar.Location = new Point(693, 436);
        btnDisaAktar.Name = "btnDisaAktar";
        btnDisaAktar.Size = new Size(115, 32);
        btnDisaAktar.TabIndex = 12;
        btnDisaAktar.Text = "TXT Dışa Aktar";
        btnDisaAktar.UseVisualStyleBackColor = false;
        btnDisaAktar.Click += btnDisaAktar_Click;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.BackColor = Color.FromArgb(239, 228, 205);
        statusStrip1.Location = new Point(0, 478);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(820, 22);
        statusStrip1.TabIndex = 13;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(36, 17);
        lblDurum.Text = "Hazır";
        //
        // saveFileDialog1
        //
        saveFileDialog1.DefaultExt = "txt";
        saveFileDialog1.Filter = "Metin dosyası (*.txt)|*.txt";
        saveFileDialog1.Title = "Notu TXT Olarak Kaydet";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 246, 237);
        ClientSize = new Size(820, 500);
        Controls.Add(statusStrip1);
        Controls.Add(btnDisaAktar);
        Controls.Add(btnKaydet);
        Controls.Add(lblTarih);
        Controls.Add(rtbIcerik);
        Controls.Add(lblIcerik);
        Controls.Add(txtBaslik);
        Controls.Add(lblBaslik);
        Controls.Add(btnSil);
        Controls.Add(btnYeni);
        Controls.Add(lstNotlar);
        Controls.Add(txtAra);
        Controls.Add(lblAra);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        MinimumSize = new Size(700, 450);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem dosyaToolStripMenuItem;
    private ToolStripMenuItem kaydetToolStripMenuItem;
    private ToolStripMenuItem yenidenYukleToolStripMenuItem;
    private ToolStripMenuItem disaAktarToolStripMenuItem;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem cikisToolStripMenuItem;
    private Label lblAra;
    private TextBox txtAra;
    private ListBox lstNotlar;
    private Button btnYeni;
    private Button btnSil;
    private Label lblBaslik;
    private TextBox txtBaslik;
    private Label lblIcerik;
    private RichTextBox rtbIcerik;
    private Label lblTarih;
    private Button btnKaydet;
    private Button btnDisaAktar;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private SaveFileDialog saveFileDialog1;
}

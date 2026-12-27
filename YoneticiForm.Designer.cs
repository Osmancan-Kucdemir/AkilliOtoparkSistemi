namespace AkilliOtoparkSistemi;

partial class YoneticiForm
{
    private System.ComponentModel.IContainer components = null;

    // Sol Kenar Çubuğu (Sidebar)
    private Panel pnlSidebar = null!;
    private Panel pnlSidebarBrand = null!;
    private Panel pnlSidebarLogo = null!;
    private Label lblSidebarTitle = null!;
    private Label lblSidebarSubtitle = null!;
    private Panel pnlSidebarDivider = null!;
    private Label lblMenuBaslik = null!;
    private Button btnNavBlokPark = null!;
    private Button btnNavPaketler = null!;
    private Button btnNavBasvurular = null!;
    private Button btnNavGirisCikis = null!;
    private Button btnNavRaporlar = null!;

    // Üst Başlık
    private Panel pnlHeader = null!;
    private Panel pnlHeaderRight = null!;
    private Label lblAppTitle = null!;
    private Label lblAppSubtitle = null!;
    private Label lblYoneticiBilgi = null!;
    private Button btnOturumuKapat = null!;

    // Ana İçerik ve Sekmeler
    private Panel pnlBody = null!;
    private TabControl tabMain = null!;
    private TabPage tabBlokPark = null!;
    private TabPage tabPaketler = null!;
    private TabPage tabBasvurular = null!;
    private TabPage tabGirisCikis = null!;
    private TabPage tabRaporlar = null!;

    // 1. Sekme — Blok ve Park Yeri
    private SplitContainer splitBlokPark = null!;
    private Panel pnlBlokForm = null!;
    private Panel pnlBlokGrid = null!;
    private Label lblBlokFormBaslik = null!;
    private Label lblBlokSecimDurum = null!;
    private Label lblBlokAdi = null!;
    private TextBox txtBlokAdi = null!;
    private Label lblBlokKapasite = null!;
    private NumericUpDown nudBlokKapasite = null!;
    private Label lblBlokKonum = null!;
    private TextBox txtBlokKonum = null!;
    private Button btnBlokEkle = null!;
    private Button btnBlokGuncelle = null!;
    private Button btnBlokSil = null!;
    private Button btnBlokTemizle = null!;
    private Button btnBlokYenile = null!;
    private DataGridView dgvBloklar = null!;

    private Panel pnlParkForm = null!;
    private Panel pnlParkGrid = null!;
    private Label lblParkFormBaslik = null!;
    private Label lblYerNo = null!;
    private TextBox txtYerNo = null!;
    private Label lblKatNo = null!;
    private NumericUpDown nudKatNo = null!;
    private Label lblYerTipi = null!;
    private ComboBox cmbYerTipi = null!;
    private Label lblParkDurum = null!;
    private ComboBox cmbParkDurum = null!;
    private Button btnParkEkle = null!;
    private Button btnParkGuncelle = null!;
    private Button btnParkSil = null!;
    private Button btnParkTemizle = null!;
    private DataGridView dgvParkYerleri = null!;

    // 2. Sekme — Abonelik Paketleri
    private Panel pnlPaketForm = null!;
    private Panel pnlPaketGrid = null!;
    private Label lblPaketFormBaslik = null!;
    private Label lblPaketSecimDurum = null!;
    private Label lblPaketAdi = null!;
    private TextBox txtPaketAdi = null!;
    private Label lblSureTipi = null!;
    private ComboBox cmbSureTipi = null!;
    private Label lblSureAy = null!;
    private NumericUpDown nudSureAy = null!;
    private Label lblPaketUcret = null!;
    private NumericUpDown nudPaketUcret = null!;
    private CheckBox chkPaketAktif = null!;
    private Label lblPaketAciklama = null!;
    private TextBox txtPaketAciklama = null!;
    private Button btnPaketEkle = null!;
    private Button btnPaketGuncelle = null!;
    private Button btnPaketSil = null!;
    private Button btnPaketTemizle = null!;
    private Button btnPaketYenile = null!;
    private DataGridView dgvPaketler = null!;

    // 3. Sekme — Abonelik Başvuru Onayı
    private Panel pnlBasvuruIslem = null!;
    private Panel pnlBasvuruGrid = null!;
    private Label lblBasvuruBaslik = null!;
    private Label lblBasvuruNot = null!;
    private Label lblSeciliBasvuru = null!;
    private Button btnBasvuruOnayla = null!;
    private Label lblRedNedeni = null!;
    private TextBox txtRedNedeni = null!;
    private Button btnBasvuruReddet = null!;
    private Button btnBasvuruYenile = null!;
    private DataGridView dgvBasvurular = null!;

    // 4. Sekme — Anlık Araç Giriş-Çıkış
    private Panel pnlGirisForm = null!;
    private Panel pnlAktifAraclar = null!;
    private Panel pnlAktifAracBar = null!;
    private Label lblGirisPanelBaslik = null!;
    private RadioButton rbKayitliArac = null!;
    private RadioButton rbMisafirArac = null!;
    private Label lblKayitliArac = null!;
    private ComboBox cmbKayitliArac = null!;
    private Label lblMisafirPlaka = null!;
    private TextBox txtMisafirPlaka = null!;
    private Label lblUygunParkYeri = null!;
    private ComboBox cmbUygunParkYeri = null!;
    private Button btnAracGiris = null!;
    private Button btnGirisCikisYenile = null!;
    private Label lblAktifAracBaslik = null!;
    private Label lblAktifAracSayisi = null!;
    private Button btnAracCikis = null!;
    private DataGridView dgvAktifAraclar = null!;

    // 5. Sekme — Raporlar ve Bakım
    private Panel pnlRaporButonlar = null!;
    private Panel pnlRaporGrid = null!;
    private Label lblRaporPanelBaslik = null!;
    private Label lblRaporPanelAciklama = null!;
    private Button btnBlokDolulukRaporu = null!;
    private Button btnAbonelikDagilimRaporu = null!;
    private Button btnSuresiDolanGuncelle = null!;
    private Label lblRaporSonucBaslik = null!;
    private DataGridView dgvRapor = null!;

    // Canlı Salt Okunur SQL Günlüğü Paneli
    private Panel pnlSqlToggleBar = null!;
    private Button btnSqlToggle = null!;
    private Label lblSqlOzet = null!;
    private Splitter splSqlPanel = null!;
    private Panel pnlSqlContainer = null!;
    private Panel pnlSqlHeader = null!;
    private Panel pnlSqlLogHost = null!;
    private Label lblSqlPanelBaslik = null!;
    private Button btnSqlKopyala = null!;
    private Button btnSqlTemizle = null!;
    private RichTextBox rtbSqlLog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 250, 250);
        ClientSize = new Size(1344, 784);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        MinimumSize = new Size(1184, 688);
        Name = "YoneticiForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Akıllı Otopark ve Abonelik Yönetim Sistemi — Yönetici Paneli";

        // ============================================================
        // SOL KENAR ÇUBUĞU (NÖTR ZINC SIDEBAR — #F4F4F5 + 1px #E4E4E7)
        // ============================================================
        pnlSidebar = new Panel
        {
            Name = "pnlSidebar",
            Dock = DockStyle.Left,
            Width = 240,
            Padding = new Padding(0, 0, 1, 0),
            BackColor = Color.FromArgb(244, 244, 245)
        };
        pnlSidebar.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawLine(pen, p.Width - 1, 0, p.Width - 1, p.Height);
            }
        };

        pnlSidebarBrand = new Panel
        {
            Name = "pnlSidebarBrand",
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(244, 244, 245)
        };

        pnlSidebarLogo = new Panel
        {
            Name = "pnlSidebarLogo",
            Location = new Point(24, 13),
            Size = new Size(30, 30),
            BackColor = Color.Transparent
        };
        pnlSidebarLogo.Paint += PnlSidebarLogo_Paint;

        lblSidebarTitle = new Label
        {
            Name = "lblSidebarTitle",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(62, 11),
            Text = "Akıllı Otopark"
        };

        lblSidebarSubtitle = new Label
        {
            Name = "lblSidebarSubtitle",
            AutoSize = true,
            Font = new Font("Segoe UI", 8F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(62, 29),
            Text = "Yönetici Paneli"
        };

        pnlSidebarDivider = new Panel
        {
            Name = "pnlSidebarDivider",
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Color.FromArgb(228, 228, 231)
        };

        pnlSidebarBrand.Controls.Add(pnlSidebarLogo);
        pnlSidebarBrand.Controls.Add(lblSidebarTitle);
        pnlSidebarBrand.Controls.Add(lblSidebarSubtitle);
        pnlSidebarBrand.Controls.Add(pnlSidebarDivider);

        lblMenuBaslik = new Label
        {
            Name = "lblMenuBaslik",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(24, 72),
            Text = "YÖNETİM"
        };

        btnNavBlokPark = CreateSidebarButton("btnNavBlokPark", "Blok ve Park Yeri", new Point(16, 96));
        btnNavPaketler = CreateSidebarButton("btnNavPaketler", "Abonelik Paketleri", new Point(16, 136));
        btnNavBasvurular = CreateSidebarButton("btnNavBasvurular", "Başvuru Onayı", new Point(16, 176));
        btnNavGirisCikis = CreateSidebarButton("btnNavGirisCikis", "Araç Giriş-Çıkış", new Point(16, 216));
        btnNavRaporlar = CreateSidebarButton("btnNavRaporlar", "Raporlar ve Bakım", new Point(16, 256));

        btnNavBlokPark.Click += (_, _) => tabMain.SelectedTab = tabBlokPark;
        btnNavPaketler.Click += (_, _) => tabMain.SelectedTab = tabPaketler;
        btnNavBasvurular.Click += (_, _) => tabMain.SelectedTab = tabBasvurular;
        btnNavGirisCikis.Click += (_, _) => tabMain.SelectedTab = tabGirisCikis;
        btnNavRaporlar.Click += (_, _) => tabMain.SelectedTab = tabRaporlar;

        pnlSidebar.Controls.Add(btnNavRaporlar);
        pnlSidebar.Controls.Add(btnNavGirisCikis);
        pnlSidebar.Controls.Add(btnNavBasvurular);
        pnlSidebar.Controls.Add(btnNavPaketler);
        pnlSidebar.Controls.Add(btnNavBlokPark);
        pnlSidebar.Controls.Add(lblMenuBaslik);
        pnlSidebar.Controls.Add(pnlSidebarBrand);

        // ============================================================
        // ÜST BAŞLIK PANELİ (#FFFFFF + 1px #E4E4E7 ALT ÇİZGİ)
        // ============================================================
        pnlHeader = new Panel
        {
            Name = "pnlHeader",
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.White,
            Padding = new Padding(24, 6, 24, 6)
        };
        pnlHeader.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
            }
        };

        lblAppTitle = new Label
        {
            Name = "lblAppTitle",
            AutoSize = true,
            Font = new Font("Segoe UI", 13.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(24, 7),
            Text = "Blok ve Park Yeri Yönetimi"
        };

        lblAppSubtitle = new Label
        {
            Name = "lblAppSubtitle",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(24, 32),
            Text = "Otopark bloklarını, kapasitelerini ve park yeri durumlarını yönetin"
        };

        pnlHeaderRight = new Panel
        {
            Name = "pnlHeaderRight",
            Dock = DockStyle.Right,
            Width = 432,
            BackColor = Color.Transparent
        };

        lblYoneticiBilgi = new Label
        {
            Name = "lblYoneticiBilgi",
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(0, 4),
            Size = new Size(300, 36),
            TextAlign = ContentAlignment.MiddleRight,
            Text = "Yönetici"
        };

        btnOturumuKapat = CreateSecondaryButton("Oturumu Kapat", new Point(316, 7), new Size(112, 30));
        btnOturumuKapat.Name = "btnOturumuKapat";
        btnOturumuKapat.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        btnOturumuKapat.Click += BtnOturumuKapat_Click;

        pnlHeaderRight.Controls.Add(lblYoneticiBilgi);
        pnlHeaderRight.Controls.Add(btnOturumuKapat);

        pnlHeader.Controls.Add(pnlHeaderRight);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(lblAppSubtitle);

        // ============================================================
        // ANA İÇERİK PANELİ VE SEAMLESS TABCONTROL (#FAFAFA)
        // ============================================================
        pnlBody = new Panel
        {
            Name = "pnlBody",
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 16, 24, 16),
            BackColor = Color.FromArgb(250, 250, 250)
        };

        tabMain = new BorderlessTabControl
        {
            Name = "tabMain",
            Dock = DockStyle.Fill,
            Appearance = TabAppearance.FlatButtons,
            ItemSize = new Size(0, 1),
            SizeMode = TabSizeMode.Fixed,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // ============================================================
        // 1. SEKME: BLOK VE PARK YERİ YÖNETİMİ
        // ============================================================
        tabBlokPark = new TabPage("1. Blok ve Park Yeri")
        {
            Name = "tabBlokPark",
            AutoScroll = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        splitBlokPark = new SplitContainer();
        ((System.ComponentModel.ISupportInitialize)splitBlokPark).BeginInit();
        splitBlokPark.Name = "splitBlokPark";
        splitBlokPark.Dock = DockStyle.Fill;
        splitBlokPark.Orientation = Orientation.Vertical;
        splitBlokPark.Size = new Size(1056, 600);
        splitBlokPark.SplitterWidth = 16;
        splitBlokPark.BackColor = Color.FromArgb(250, 250, 250);
        splitBlokPark.Panel1MinSize = 424;
        splitBlokPark.Panel2MinSize = 424;
        splitBlokPark.Panel1.AutoScroll = true;
        splitBlokPark.Panel2.AutoScroll = true;
        splitBlokPark.SplitterDistance = 520;
        ((System.ComponentModel.ISupportInitialize)splitBlokPark).EndInit();

        // Sol: Blok Formu
        pnlBlokForm = CreateCardPanel(DockStyle.Top, 236);
        pnlBlokForm.Name = "pnlBlokForm";

        lblBlokFormBaslik = CreateSectionTitle("Blok Yönetimi", new Point(24, 16));
        lblBlokFormBaslik.Name = "lblBlokFormBaslik";

        lblBlokSecimDurum = new Label
        {
            Name = "lblBlokSecimDurum",
            AutoSize = true,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(152, 16),
            Padding = new Padding(8, 3, 8, 3),
            Text = "Yeni kayıt modu"
        };

        lblBlokAdi = CreateFieldLabel("Blok Adı *", new Point(24, 52));
        lblBlokAdi.Name = "lblBlokAdi";
        txtBlokAdi = CreateTextBox(new Point(24, 72), new Size(240, 36), 30, "Örn: A Blok");
        txtBlokAdi.Name = "txtBlokAdi";

        lblBlokKapasite = CreateFieldLabel("Kapasite *", new Point(280, 52));
        lblBlokKapasite.Name = "lblBlokKapasite";
        nudBlokKapasite = new NumericUpDown
        {
            Name = "nudBlokKapasite",
            Location = new Point(280, 76),
            Size = new Size(128, 32),
            Minimum = 1,
            Maximum = 10000,
            Value = 50,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        lblBlokKonum = CreateFieldLabel("Konum / Açıklama", new Point(24, 116));
        lblBlokKonum.Name = "lblBlokKonum";
        txtBlokKonum = CreateTextBox(new Point(24, 136), new Size(384, 36), 100, "Örn: Kuzey Girişi, Kapalı Alan");
        txtBlokKonum.Name = "txtBlokKonum";

        btnBlokEkle = CreatePrimaryButton("Ekle", new Point(24, 184), new Size(68, 34));
        btnBlokEkle.Name = "btnBlokEkle";

        btnBlokGuncelle = CreateSecondaryButton("Güncelle", new Point(100, 184), new Size(88, 34));
        btnBlokGuncelle.Name = "btnBlokGuncelle";

        btnBlokSil = CreateDangerButton("Sil", new Point(196, 184), new Size(60, 34));
        btnBlokSil.Name = "btnBlokSil";

        btnBlokTemizle = CreateSecondaryButton("Temizle", new Point(264, 184), new Size(80, 34));
        btnBlokTemizle.Name = "btnBlokTemizle";

        btnBlokYenile = CreateSecondaryButton("Yenile", new Point(352, 184), new Size(72, 34));
        btnBlokYenile.Name = "btnBlokYenile";

        btnBlokEkle.Click += BtnBlokEkle_Click;
        btnBlokGuncelle.Click += BtnBlokGuncelle_Click;
        btnBlokSil.Click += BtnBlokSil_Click;
        btnBlokTemizle.Click += BtnBlokTemizle_Click;
        btnBlokYenile.Click += BtnBlokYenile_Click;

        pnlBlokForm.Controls.AddRange(new Control[]
        {
            lblBlokFormBaslik, lblBlokSecimDurum,
            lblBlokAdi, txtBlokAdi,
            lblBlokKapasite, nudBlokKapasite,
            lblBlokKonum, txtBlokKonum,
            btnBlokEkle, btnBlokGuncelle, btnBlokSil, btnBlokTemizle, btnBlokYenile
        });

        pnlBlokGrid = CreateGridCardPanel();
        pnlBlokGrid.Name = "pnlBlokGrid";
        pnlBlokGrid.MinimumSize = new Size(0, 224);

        dgvBloklar = CreateStyledGrid();
        dgvBloklar.Name = "dgvBloklar";
        dgvBloklar.MinimumSize = new Size(0, 192);
        dgvBloklar.SelectionChanged += DgvBloklar_SelectionChanged;
        pnlBlokGrid.Controls.Add(dgvBloklar);

        var pnlBlokSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        splitBlokPark.Panel1.Controls.Add(pnlBlokGrid);
        splitBlokPark.Panel1.Controls.Add(pnlBlokSpacer);
        splitBlokPark.Panel1.Controls.Add(pnlBlokForm);

        // Sağ: Park Yeri Formu
        pnlParkForm = CreateCardPanel(DockStyle.Top, 236);
        pnlParkForm.Name = "pnlParkForm";

        lblParkFormBaslik = CreateSectionTitle("Park Yerleri — Blok Seçin", new Point(24, 16));
        lblParkFormBaslik.Name = "lblParkFormBaslik";

        lblYerNo = CreateFieldLabel("Yer No *", new Point(24, 52));
        lblYerNo.Name = "lblYerNo";
        txtYerNo = CreateTextBox(new Point(24, 72), new Size(184, 36), 15, "Örn: A-01");
        txtYerNo.Name = "txtYerNo";

        lblKatNo = CreateFieldLabel("Kat No *", new Point(224, 52));
        lblKatNo.Name = "lblKatNo";
        nudKatNo = new NumericUpDown
        {
            Name = "nudKatNo",
            Location = new Point(224, 76),
            Size = new Size(128, 32),
            Minimum = -10,
            Maximum = 30,
            Value = 0,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        lblYerTipi = CreateFieldLabel("Yer Tipi *", new Point(24, 116));
        lblYerTipi.Name = "lblYerTipi";
        cmbYerTipi = new ComboBox
        {
            Name = "cmbYerTipi",
            Location = new Point(24, 140),
            Size = new Size(184, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };
        cmbYerTipi.Items.AddRange(new object[] { "Standart", "Engelli", "Elektrikli" });
        cmbYerTipi.SelectedIndex = 0;

        lblParkDurum = CreateFieldLabel("Durum (Bos / Bakimda)", new Point(224, 116));
        lblParkDurum.Name = "lblParkDurum";
        cmbParkDurum = new ComboBox
        {
            Name = "cmbParkDurum",
            Location = new Point(224, 140),
            Size = new Size(168, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };
        cmbParkDurum.Items.AddRange(new object[] { "Bos", "Bakimda" });
        cmbParkDurum.SelectedIndex = 0;

        btnParkEkle = CreatePrimaryButton("Park Yeri Ekle", new Point(24, 184), new Size(116, 34));
        btnParkEkle.Name = "btnParkEkle";

        btnParkGuncelle = CreateSecondaryButton("Durum Güncelle", new Point(148, 184), new Size(128, 34));
        btnParkGuncelle.Name = "btnParkGuncelle";

        btnParkSil = CreateDangerButton("Sil", new Point(284, 184), new Size(60, 34));
        btnParkSil.Name = "btnParkSil";

        btnParkTemizle = CreateSecondaryButton("Temizle", new Point(352, 184), new Size(80, 34));
        btnParkTemizle.Name = "btnParkTemizle";

        btnParkEkle.Click += BtnParkEkle_Click;
        btnParkGuncelle.Click += BtnParkGuncelle_Click;
        btnParkSil.Click += BtnParkSil_Click;
        btnParkTemizle.Click += BtnParkTemizle_Click;

        pnlParkForm.Controls.AddRange(new Control[]
        {
            lblParkFormBaslik,
            lblYerNo, txtYerNo,
            lblKatNo, nudKatNo,
            lblYerTipi, cmbYerTipi,
            lblParkDurum, cmbParkDurum,
            btnParkEkle, btnParkGuncelle, btnParkSil, btnParkTemizle
        });

        pnlParkGrid = CreateGridCardPanel();
        pnlParkGrid.Name = "pnlParkGrid";
        pnlParkGrid.MinimumSize = new Size(0, 224);

        dgvParkYerleri = CreateStyledGrid();
        dgvParkYerleri.Name = "dgvParkYerleri";
        dgvParkYerleri.MinimumSize = new Size(0, 192);
        dgvParkYerleri.SelectionChanged += DgvParkYerleri_SelectionChanged;
        dgvParkYerleri.CellFormatting += DgvParkYerleri_CellFormatting;
        pnlParkGrid.Controls.Add(dgvParkYerleri);

        var pnlParkSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        splitBlokPark.Panel2.Controls.Add(pnlParkGrid);
        splitBlokPark.Panel2.Controls.Add(pnlParkSpacer);
        splitBlokPark.Panel2.Controls.Add(pnlParkForm);

        tabBlokPark.Controls.Add(splitBlokPark);

        // ============================================================
        // 2. SEKME: ABONELİK PAKETLERİ YÖNETİMİ
        // ============================================================
        tabPaketler = new TabPage("2. Abonelik Paketleri")
        {
            Name = "tabPaketler",
            AutoScroll = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlPaketForm = CreateCardPanel(DockStyle.Top, 236);
        pnlPaketForm.Name = "pnlPaketForm";

        lblPaketFormBaslik = CreateSectionTitle("Abonelik Paketi Yönetimi", new Point(24, 16));
        lblPaketFormBaslik.Name = "lblPaketFormBaslik";

        lblPaketSecimDurum = new Label
        {
            Name = "lblPaketSecimDurum",
            AutoSize = true,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(248, 16),
            Padding = new Padding(8, 3, 8, 3),
            Text = "Yeni paket ekleme modu"
        };

        lblPaketAdi = CreateFieldLabel("Paket Adı *", new Point(24, 52));
        lblPaketAdi.Name = "lblPaketAdi";
        txtPaketAdi = CreateTextBox(new Point(24, 72), new Size(256, 36), 50, "Örn: Aylık Standart Paket");
        txtPaketAdi.Name = "txtPaketAdi";

        lblSureTipi = CreateFieldLabel("Süre Tipi *", new Point(296, 52));
        lblSureTipi.Name = "lblSureTipi";
        cmbSureTipi = new ComboBox
        {
            Name = "cmbSureTipi",
            Location = new Point(296, 76),
            Size = new Size(128, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };
        cmbSureTipi.Items.AddRange(new object[] { "Aylik", "Yillik" });
        cmbSureTipi.SelectedIndex = 0;
        cmbSureTipi.SelectedIndexChanged += CmbSureTipi_SelectedIndexChanged;

        lblSureAy = CreateFieldLabel("Süre (Ay) *", new Point(440, 52));
        lblSureAy.Name = "lblSureAy";
        nudSureAy = new NumericUpDown
        {
            Name = "nudSureAy",
            Location = new Point(440, 76),
            Size = new Size(104, 32),
            Minimum = 1,
            Maximum = 120,
            Value = 1,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        lblPaketUcret = CreateFieldLabel("Ücret (₺) *", new Point(560, 52));
        lblPaketUcret.Name = "lblPaketUcret";
        nudPaketUcret = new NumericUpDown
        {
            Name = "nudPaketUcret",
            Location = new Point(560, 76),
            Size = new Size(144, 32),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 9999999.99m,
            Increment = 50,
            Value = 1000,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        chkPaketAktif = new CheckBox
        {
            Name = "chkPaketAktif",
            AutoSize = true,
            Checked = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(720, 80),
            Text = "Aktif Paket"
        };

        lblPaketAciklama = CreateFieldLabel("Açıklama", new Point(24, 116));
        lblPaketAciklama.Name = "lblPaketAciklama";
        txtPaketAciklama = CreateTextBox(new Point(24, 136), new Size(808, 36), 500, "Paket avantajları ve kapsam bilgisi...");
        txtPaketAciklama.Name = "txtPaketAciklama";

        btnPaketEkle = CreatePrimaryButton("Paket Ekle", new Point(24, 184), new Size(100, 34));
        btnPaketEkle.Name = "btnPaketEkle";

        btnPaketGuncelle = CreateSecondaryButton("Güncelle", new Point(132, 184), new Size(88, 34));
        btnPaketGuncelle.Name = "btnPaketGuncelle";

        btnPaketSil = CreateDangerButton("Sil", new Point(228, 184), new Size(60, 34));
        btnPaketSil.Name = "btnPaketSil";

        btnPaketTemizle = CreateSecondaryButton("Temizle", new Point(296, 184), new Size(80, 34));
        btnPaketTemizle.Name = "btnPaketTemizle";

        btnPaketYenile = CreateSecondaryButton("Yenile", new Point(384, 184), new Size(72, 34));
        btnPaketYenile.Name = "btnPaketYenile";

        btnPaketEkle.Click += BtnPaketEkle_Click;
        btnPaketGuncelle.Click += BtnPaketGuncelle_Click;
        btnPaketSil.Click += BtnPaketSil_Click;
        btnPaketTemizle.Click += BtnPaketTemizle_Click;
        btnPaketYenile.Click += BtnPaketYenile_Click;

        pnlPaketForm.Controls.AddRange(new Control[]
        {
            lblPaketFormBaslik, lblPaketSecimDurum,
            lblPaketAdi, txtPaketAdi,
            lblSureTipi, cmbSureTipi,
            lblSureAy, nudSureAy,
            lblPaketUcret, nudPaketUcret,
            chkPaketAktif,
            lblPaketAciklama, txtPaketAciklama,
            btnPaketEkle, btnPaketGuncelle, btnPaketSil, btnPaketTemizle, btnPaketYenile
        });

        pnlPaketGrid = CreateGridCardPanel();
        pnlPaketGrid.Name = "pnlPaketGrid";
        pnlPaketGrid.MinimumSize = new Size(0, 240);

        dgvPaketler = CreateStyledGrid();
        dgvPaketler.Name = "dgvPaketler";
        dgvPaketler.MinimumSize = new Size(0, 208);
        dgvPaketler.SelectionChanged += DgvPaketler_SelectionChanged;
        pnlPaketGrid.Controls.Add(dgvPaketler);

        var pnlPaketSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabPaketler.Controls.Add(pnlPaketGrid);
        tabPaketler.Controls.Add(pnlPaketSpacer);
        tabPaketler.Controls.Add(pnlPaketForm);

        // ============================================================
        // 3. SEKME: ABONELİK BAŞVURU ONAYI
        // ============================================================
        tabBasvurular = new TabPage("3. Başvuru Onayı")
        {
            Name = "tabBasvurular",
            AutoScroll = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlBasvuruIslem = CreateCardPanel(DockStyle.Top, 184);
        pnlBasvuruIslem.Name = "pnlBasvuruIslem";
        pnlBasvuruIslem.Width = 896;

        lblBasvuruBaslik = CreateSectionTitle("Bekleyen Abonelik Başvuruları", new Point(24, 16));
        lblBasvuruBaslik.Name = "lblBasvuruBaslik";

        lblBasvuruNot = new Label
        {
            Name = "lblBasvuruNot",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(24, 44),
            Text = "Onaylanan başvurular veritabanı trigger'ı (trg_basvuru_onay) tarafından otomatik olarak Abonelik oluşturur ve uygun park yerini Rezerve yapar."
        };

        lblSeciliBasvuru = new Label
        {
            Name = "lblSeciliBasvuru",
            AutoSize = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(24, 72),
            Padding = new Padding(12, 0, 12, 0),
            Size = new Size(848, 36),
            Text = "Seçili Başvuru: Listeden bir başvuru seçin",
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblSeciliBasvuru.Paint += (s, e) =>
        {
            if (s is Label lbl)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, lbl.Width - 1, lbl.Height - 1);
            }
        };

        btnBasvuruOnayla = CreatePrimaryButton("Başvuruyu Onayla", new Point(24, 124), new Size(144, 34));
        btnBasvuruOnayla.Name = "btnBasvuruOnayla";

        lblRedNedeni = CreateFieldLabel("Red Nedeni:", new Point(184, 133));
        lblRedNedeni.Name = "lblRedNedeni";

        txtRedNedeni = CreateTextBox(new Point(264, 123), new Size(360, 36), 300, "Reddetmek için açıklama girin...");
        txtRedNedeni.Name = "txtRedNedeni";

        btnBasvuruReddet = CreateDangerButton("Reddet", new Point(636, 124), new Size(80, 34));
        btnBasvuruReddet.Name = "btnBasvuruReddet";

        btnBasvuruYenile = CreateSecondaryButton("Listeyi Yenile", new Point(724, 124), new Size(116, 34));
        btnBasvuruYenile.Name = "btnBasvuruYenile";

        btnBasvuruOnayla.Click += BtnBasvuruOnayla_Click;
        btnBasvuruReddet.Click += BtnBasvuruReddet_Click;
        btnBasvuruYenile.Click += BtnBasvuruYenile_Click;

        pnlBasvuruIslem.Controls.AddRange(new Control[]
        {
            lblBasvuruBaslik, lblBasvuruNot, lblSeciliBasvuru,
            btnBasvuruOnayla, lblRedNedeni, txtRedNedeni, btnBasvuruReddet, btnBasvuruYenile
        });

        pnlBasvuruGrid = CreateGridCardPanel();
        pnlBasvuruGrid.Name = "pnlBasvuruGrid";
        pnlBasvuruGrid.MinimumSize = new Size(0, 240);

        dgvBasvurular = CreateStyledGrid();
        dgvBasvurular.Name = "dgvBasvurular";
        dgvBasvurular.MinimumSize = new Size(0, 208);
        dgvBasvurular.SelectionChanged += DgvBasvurular_SelectionChanged;
        dgvBasvurular.CellFormatting += DgvBasvurular_CellFormatting;
        pnlBasvuruGrid.Controls.Add(dgvBasvurular);

        var pnlBasvuruSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabBasvurular.Controls.Add(pnlBasvuruGrid);
        tabBasvurular.Controls.Add(pnlBasvuruSpacer);
        tabBasvurular.Controls.Add(pnlBasvuruIslem);

        // ============================================================
        // 4. SEKME: ANLIK ARAÇ GİRİŞ-ÇIKIŞ
        // ============================================================
        tabGirisCikis = new TabPage("4. Araç Giriş-Çıkış")
        {
            Name = "tabGirisCikis",
            AutoScroll = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlGirisForm = CreateCardPanel(DockStyle.Top, 188);
        pnlGirisForm.Name = "pnlGirisForm";

        lblGirisPanelBaslik = CreateSectionTitle("Araç Giriş İşlemi", new Point(24, 16));
        lblGirisPanelBaslik.Name = "lblGirisPanelBaslik";

        rbKayitliArac = new RadioButton
        {
            Name = "rbKayitliArac",
            AutoSize = true,
            Checked = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(192, 18),
            Text = "Kayıtlı Araç"
        };
        rbKayitliArac.CheckedChanged += AracTipiDegisti;

        rbMisafirArac = new RadioButton
        {
            Name = "rbMisafirArac",
            AutoSize = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(320, 18),
            Text = "Misafir Araç"
        };
        rbMisafirArac.CheckedChanged += AracTipiDegisti;

        lblKayitliArac = CreateFieldLabel("Kayıtlı Araç Seçimi", new Point(24, 52));
        lblKayitliArac.Name = "lblKayitliArac";
        cmbKayitliArac = new ComboBox
        {
            Name = "cmbKayitliArac",
            Location = new Point(24, 76),
            Size = new Size(432, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };
        cmbKayitliArac.SelectedIndexChanged += CmbKayitliArac_SelectedIndexChanged;

        lblMisafirPlaka = CreateFieldLabel("Misafir Plaka", new Point(472, 52));
        lblMisafirPlaka.Name = "lblMisafirPlaka";
        txtMisafirPlaka = CreateTextBox(new Point(472, 72), new Size(216, 36), 15, "Örn: 34ABC123");
        txtMisafirPlaka.Name = "txtMisafirPlaka";
        txtMisafirPlaka.CharacterCasing = CharacterCasing.Upper;
        txtMisafirPlaka.Enabled = false;

        lblUygunParkYeri = CreateFieldLabel("Uygun Park Yeri (Boş veya Seçili Aracın Aktif Abonelik Rezerve Yeri)", new Point(24, 116));
        lblUygunParkYeri.Name = "lblUygunParkYeri";
        cmbUygunParkYeri = new ComboBox
        {
            Name = "cmbUygunParkYeri",
            Location = new Point(24, 138),
            Size = new Size(536, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        btnAracGiris = CreatePrimaryButton("Araç Girişi Kaydet", new Point(576, 136), new Size(148, 34));
        btnAracGiris.Name = "btnAracGiris";

        btnGirisCikisYenile = CreateSecondaryButton("Yenile", new Point(732, 136), new Size(76, 34));
        btnGirisCikisYenile.Name = "btnGirisCikisYenile";

        btnAracGiris.Click += BtnAracGiris_Click;
        btnGirisCikisYenile.Click += BtnGirisCikisYenile_Click;

        pnlGirisForm.Controls.AddRange(new Control[]
        {
            lblGirisPanelBaslik, rbKayitliArac, rbMisafirArac,
            lblKayitliArac, cmbKayitliArac,
            lblMisafirPlaka, txtMisafirPlaka,
            lblUygunParkYeri, cmbUygunParkYeri,
            btnAracGiris, btnGirisCikisYenile
        });

        pnlAktifAraclar = CreateGridCardPanel();
        pnlAktifAraclar.Name = "pnlAktifAraclar";
        pnlAktifAraclar.MinimumSize = new Size(0, 272);

        pnlAktifAracBar = new Panel
        {
            Name = "pnlAktifAracBar",
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 8)
        };

        lblAktifAracBaslik = CreateSectionTitle("İçerideki Aktif Araçlar", new Point(0, 5));
        lblAktifAracBaslik.Name = "lblAktifAracBaslik";

        lblAktifAracSayisi = new Label
        {
            Name = "lblAktifAracSayisi",
            AutoSize = true,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(208, 6),
            Padding = new Padding(8, 3, 8, 3),
            Text = "(0 aktif araç)"
        };

        btnAracCikis = CreatePrimaryButton("Seçili Aracın Çıkışını Yap", new Point(0, 0), new Size(196, 34));
        btnAracCikis.Name = "btnAracCikis";
        btnAracCikis.Dock = DockStyle.Right;
        btnAracCikis.Click += BtnAracCikis_Click;

        pnlAktifAracBar.Controls.Add(lblAktifAracBaslik);
        pnlAktifAracBar.Controls.Add(lblAktifAracSayisi);
        pnlAktifAracBar.Controls.Add(btnAracCikis);

        dgvAktifAraclar = CreateStyledGrid();
        dgvAktifAraclar.Name = "dgvAktifAraclar";
        dgvAktifAraclar.MinimumSize = new Size(0, 208);

        pnlAktifAraclar.Controls.Add(dgvAktifAraclar);
        pnlAktifAraclar.Controls.Add(pnlAktifAracBar);

        var pnlGirisCikisSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabGirisCikis.Controls.Add(pnlAktifAraclar);
        tabGirisCikis.Controls.Add(pnlGirisCikisSpacer);
        tabGirisCikis.Controls.Add(pnlGirisForm);

        // ============================================================
        // 5. SEKME: RAPORLAR VE BAKIM
        // ============================================================
        tabRaporlar = new TabPage("5. Raporlar ve Bakım")
        {
            Name = "tabRaporlar",
            AutoScroll = true,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlRaporButonlar = CreateCardPanel(DockStyle.Top, 140);
        pnlRaporButonlar.Name = "pnlRaporButonlar";

        lblRaporPanelBaslik = CreateSectionTitle("Raporlar ve Bakım İşlemleri", new Point(24, 16));
        lblRaporPanelBaslik.Name = "lblRaporPanelBaslik";

        lblRaporPanelAciklama = new Label
        {
            Name = "lblRaporPanelAciklama",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(24, 44),
            Text = "PostgreSQL rapor fonksiyonlarını görüntüleyebilir veya süresi dolan abonelikleri bakım prosedürü ile güncelleyebilirsiniz."
        };

        btnBlokDolulukRaporu = CreatePrimaryButton("Blok Doluluk Raporu", new Point(24, 80), new Size(164, 34));
        btnBlokDolulukRaporu.Name = "btnBlokDolulukRaporu";

        btnAbonelikDagilimRaporu = CreateSecondaryButton("Abonelik Dağılım Raporu", new Point(196, 80), new Size(188, 34));
        btnAbonelikDagilimRaporu.Name = "btnAbonelikDagilimRaporu";

        btnSuresiDolanGuncelle = CreateSecondaryButton("Süresi Dolan Abonelikleri Güncelle", new Point(392, 80), new Size(244, 34));
        btnSuresiDolanGuncelle.Name = "btnSuresiDolanGuncelle";

        btnBlokDolulukRaporu.Click += BtnBlokDolulukRaporu_Click;
        btnAbonelikDagilimRaporu.Click += BtnAbonelikDagilimRaporu_Click;
        btnSuresiDolanGuncelle.Click += BtnSuresiDolanGuncelle_Click;

        pnlRaporButonlar.Controls.AddRange(new Control[]
        {
            lblRaporPanelBaslik, lblRaporPanelAciklama,
            btnBlokDolulukRaporu, btnAbonelikDagilimRaporu, btnSuresiDolanGuncelle
        });

        pnlRaporGrid = CreateGridCardPanel();
        pnlRaporGrid.Name = "pnlRaporGrid";
        pnlRaporGrid.MinimumSize = new Size(0, 256);

        lblRaporSonucBaslik = new Label
        {
            Name = "lblRaporSonucBaslik",
            Dock = DockStyle.Top,
            Height = 40,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Padding = new Padding(0, 0, 0, 8),
            Text = "Rapor görüntülemek için yukarıdaki butonlardan birini seçin.",
            TextAlign = ContentAlignment.MiddleLeft
        };

        dgvRapor = CreateStyledGrid();
        dgvRapor.Name = "dgvRapor";
        dgvRapor.MinimumSize = new Size(0, 200);
        dgvRapor.CellFormatting += DgvRapor_CellFormatting;

        pnlRaporGrid.Controls.Add(dgvRapor);
        pnlRaporGrid.Controls.Add(lblRaporSonucBaslik);

        var pnlRaporSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabRaporlar.Controls.Add(pnlRaporGrid);
        tabRaporlar.Controls.Add(pnlRaporSpacer);
        tabRaporlar.Controls.Add(pnlRaporButonlar);

        // Sekmeleri TabControl'e ekle
        tabMain.TabPages.Add(tabBlokPark);
        tabMain.TabPages.Add(tabPaketler);
        tabMain.TabPages.Add(tabBasvurular);
        tabMain.TabPages.Add(tabGirisCikis);
        tabMain.TabPages.Add(tabRaporlar);

        pnlBody.Controls.Add(tabMain);

        // ============================================================
        // ALT AÇILIR-KAPANIR SALT OKUNUR SQL GÜNLÜĞÜ PANELİ (NÖTR ZINC)
        // ============================================================
        splSqlPanel = new Splitter
        {
            Name = "splSqlPanel",
            Dock = DockStyle.Bottom,
            Height = 8,
            BackColor = Color.FromArgb(228, 228, 231),
            Cursor = Cursors.HSplit,
            MinSize = 104,
            MinExtra = 320,
            Visible = false
        };
        splSqlPanel.MouseEnter += (_, _) => splSqlPanel.BackColor = Color.FromArgb(212, 212, 216);
        splSqlPanel.MouseLeave += (_, _) => splSqlPanel.BackColor = Color.FromArgb(228, 228, 231);
        splSqlPanel.Paint += (s, e) =>
        {
            if (s is Splitter sp)
            {
                int gripWidth = 40;
                int x1 = (sp.Width - gripWidth) / 2;
                int y = sp.Height / 2;
                using var pen = new Pen(Color.FromArgb(113, 113, 122), 1.5F);
                e.Graphics.DrawLine(pen, x1, y, x1 + gripWidth, y);
            }
        };

        pnlSqlContainer = new Panel
        {
            Name = "pnlSqlContainer",
            Dock = DockStyle.Bottom,
            Height = 168,
            Visible = false,
            BackColor = Color.FromArgb(250, 250, 250)
        };

        pnlSqlHeader = new Panel
        {
            Name = "pnlSqlHeader",
            Dock = DockStyle.Top,
            Height = 40,
            BackColor = Color.FromArgb(244, 244, 245),
            Padding = new Padding(24, 6, 24, 6)
        };
        pnlSqlHeader.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
            }
        };

        lblSqlPanelBaslik = new Label
        {
            Name = "lblSqlPanelBaslik",
            Dock = DockStyle.Left,
            Width = 384,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Text = "Canlı SQL Günlüğü (Salt Okunur — Son 50 Sorgu)",
            TextAlign = ContentAlignment.MiddleLeft
        };

        btnSqlTemizle = CreateSecondaryButton("Temizle", new Point(0, 0), new Size(88, 28));
        btnSqlTemizle.Name = "btnSqlTemizle";
        btnSqlTemizle.Dock = DockStyle.Right;
        btnSqlTemizle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        btnSqlTemizle.Click += BtnSqlTemizle_Click;

        var pnlSqlBtnSpacer = new Panel
        {
            Dock = DockStyle.Right,
            Width = 8,
            BackColor = Color.Transparent
        };

        btnSqlKopyala = CreatePrimaryButton("Son Sorguyu Kopyala", new Point(0, 0), new Size(160, 28));
        btnSqlKopyala.Name = "btnSqlKopyala";
        btnSqlKopyala.Dock = DockStyle.Right;
        btnSqlKopyala.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        btnSqlKopyala.Click += BtnSqlKopyala_Click;

        pnlSqlHeader.Controls.Add(lblSqlPanelBaslik);
        pnlSqlHeader.Controls.Add(btnSqlKopyala);
        pnlSqlHeader.Controls.Add(pnlSqlBtnSpacer);
        pnlSqlHeader.Controls.Add(btnSqlTemizle);

        pnlSqlLogHost = new Panel
        {
            Name = "pnlSqlLogHost",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(24, 8, 24, 8)
        };

        rtbSqlLog = new RichTextBox
        {
            Name = "rtbSqlLog",
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.FromArgb(250, 250, 250),
            ForeColor = Color.FromArgb(24, 24, 27),
            Font = new Font("Consolas", 9.5F, FontStyle.Regular),
            BorderStyle = BorderStyle.None,
            ScrollBars = RichTextBoxScrollBars.Both,
            WordWrap = false,
            DetectUrls = false,
            TabStop = false
        };

        pnlSqlLogHost.Controls.Add(rtbSqlLog);

        pnlSqlContainer.Controls.Add(pnlSqlLogHost);
        pnlSqlContainer.Controls.Add(pnlSqlHeader);

        pnlSqlToggleBar = new Panel
        {
            Name = "pnlSqlToggleBar",
            Dock = DockStyle.Bottom,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(24, 6, 24, 6)
        };
        pnlSqlToggleBar.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
            }
        };

        btnSqlToggle = CreateSecondaryButton("▲  SQL Göster", new Point(24, 6), new Size(128, 28));
        btnSqlToggle.Name = "btnSqlToggle";
        btnSqlToggle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        btnSqlToggle.Click += BtnSqlToggle_Click;

        lblSqlOzet = new Label
        {
            Name = "lblSqlOzet",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(168, 12),
            Text = "0 sorgu kaydedildi"
        };

        pnlSqlToggleBar.Controls.Add(btnSqlToggle);
        pnlSqlToggleBar.Controls.Add(lblSqlOzet);

        // Dock ve z-order hiyerarşisi (dıştan içe):
        // pnlSidebar (tam sol) -> pnlHeader (üst) -> pnlSqlToggleBar (en alt) -> pnlSqlContainer -> splSqlPanel -> pnlBody (orta Fill)
        Controls.Add(pnlSidebar);
        Controls.Add(pnlHeader);
        Controls.Add(pnlSqlToggleBar);
        Controls.Add(pnlSqlContainer);
        Controls.Add(splSqlPanel);
        Controls.Add(pnlBody);

        pnlSidebar.SendToBack();
        pnlHeader.BringToFront();
        pnlSqlToggleBar.BringToFront();
        pnlSqlContainer.BringToFront();
        splSqlPanel.BringToFront();
        pnlBody.BringToFront();

        Load += YoneticiForm_Load;
        Shown += YoneticiForm_Shown;
        FormClosed += YoneticiForm_FormClosed;
        ResumeLayout(false);
    }

    private static Button CreateSidebarButton(string name, string text, Point location)
    {
        var button = new Button
        {
            Name = name,
            Text = text,
            BackColor = Color.FromArgb(244, 244, 245),
            ForeColor = Color.FromArgb(113, 113, 122),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Location = location,
            Size = new Size(207, 36),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 8, 0),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(228, 228, 231);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 212, 216);
        return button;
    }

    private static Panel CreateCardPanel(DockStyle dock, int height)
    {
        var panel = new Panel
        {
            Dock = dock,
            Height = height,
            BackColor = Color.White
        };
        panel.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        };
        return panel;
    }

    private static Panel CreateGridCardPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16)
        };
        panel.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        };
        return panel;
    }

    private static Label CreateSectionTitle(string text, Point location)
    {
        return new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = location,
            Text = text
        };
    }

    private static Label CreateFieldLabel(string text, Point location)
    {
        return new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = location,
            Text = text
        };
    }

    private static TextBox CreateTextBox(Point location, Size size, int maxLength, string placeholder)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White,
            Location = location,
            Size = size,
            MaxLength = maxLength,
            PlaceholderText = placeholder
        };
    }

    private static Button CreatePrimaryButton(string text, Point location, Size size)
    {
        var button = new Button
        {
            Text = text,
            BackColor = Color.FromArgb(24, 24, 27),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            Location = location,
            Size = size,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 39, 42);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(63, 63, 70);
        return button;
    }

    private static Button CreateSecondaryButton(string text, Point location, Size size)
    {
        var button = new Button
        {
            Text = text,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(24, 24, 27),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            Location = location,
            Size = size,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(212, 212, 216);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 244, 245);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(228, 228, 231);
        return button;
    }

    private static Button CreateDangerButton(string text, Point location, Size size)
    {
        var button = new Button
        {
            Text = text,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(220, 38, 38),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            Location = location,
            Size = size,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(254, 226, 226);
        return button;
    }

    private static DataGridView CreateStyledGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(228, 228, 231),
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 40,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 250),
            ForeColor = Color.FromArgb(113, 113, 122),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 8, 0),
            SelectionBackColor = Color.FromArgb(250, 250, 250),
            SelectionForeColor = Color.FromArgb(113, 113, 122)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(24, 24, 27),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            SelectionBackColor = Color.FromArgb(244, 244, 245),
            SelectionForeColor = Color.FromArgb(24, 24, 27),
            Padding = new Padding(8, 0, 8, 0)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(250, 250, 250),
            ForeColor = Color.FromArgb(24, 24, 27),
            SelectionBackColor = Color.FromArgb(244, 244, 245),
            SelectionForeColor = Color.FromArgb(24, 24, 27)
        };

        grid.RowTemplate.Height = 38;
        return grid;
    }

    private sealed class BorderlessTabControl : TabControl
    {
        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x1328 && !DesignMode)
            {
                m.Result = (IntPtr)1;
                return;
            }

            base.WndProc(ref m);
        }
    }

    #endregion
}

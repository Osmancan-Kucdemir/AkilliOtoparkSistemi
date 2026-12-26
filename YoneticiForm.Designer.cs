namespace AkilliOtoparkSistemi;

partial class YoneticiForm
{
    private System.ComponentModel.IContainer components = null;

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

        // Form temel ayarları
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1220, 760);
        MinimumSize = new Size(1080, 680);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Name = "YoneticiForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Akıllı Otopark ve Abonelik Yönetim Sistemi — Yönetici Paneli";

        // Üst Başlık Paneli
        pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(20, 10, 20, 10)
        };

        lblAppTitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 12),
            Text = "AKILLI OTOPARK  |  YÖNETİCİ PANELİ"
        };

        lblAppSubtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(22, 40),
            Text = "Blok, Park Yeri, Abonelik, Anlık Giriş-Çıkış ve Raporlama Yönetimi"
        };

        pnlHeaderRight = new Panel
        {
            Dock = DockStyle.Right,
            Width = 430,
            BackColor = Color.Transparent
        };

        lblYoneticiBilgi = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 232, 240),
            Location = new Point(0, 8),
            Size = new Size(275, 36),
            TextAlign = ContentAlignment.MiddleRight,
            Text = "Yönetici"
        };

        btnOturumuKapat = CreateActionButton("Oturumu Kapat", Color.FromArgb(220, 38, 38), new Point(288, 8), new Size(134, 34));
        btnOturumuKapat.Click += BtnOturumuKapat_Click;

        pnlHeaderRight.Controls.Add(lblYoneticiBilgi);
        pnlHeaderRight.Controls.Add(btnOturumuKapat);

        pnlHeader.Controls.Add(pnlHeaderRight);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(lblAppSubtitle);

        // Ana İçerik Paneli ve TabControl
        pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            BackColor = Color.FromArgb(241, 245, 249)
        };

        tabMain = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Padding = new Point(14, 6),
            SizeMode = TabSizeMode.Normal
        };
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // ============================================================
        // 1. SEKME: BLOK VE PARK YERİ YÖNETİMİ
        // ============================================================
        tabBlokPark = new TabPage("1. Blok ve Park Yeri")
        {
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        splitBlokPark = new SplitContainer();
        ((System.ComponentModel.ISupportInitialize)splitBlokPark).BeginInit();
        splitBlokPark.Dock = DockStyle.Fill;
        splitBlokPark.Orientation = Orientation.Vertical;
        splitBlokPark.Size = new Size(1160, 600);
        splitBlokPark.SplitterWidth = 10;
        splitBlokPark.BackColor = Color.FromArgb(241, 245, 249);
        splitBlokPark.Panel1MinSize = 250;
        splitBlokPark.Panel2MinSize = 250;
        splitBlokPark.Panel1.AutoScroll = true;
        splitBlokPark.Panel2.AutoScroll = true;
        splitBlokPark.SplitterDistance = 575;
        ((System.ComponentModel.ISupportInitialize)splitBlokPark).EndInit();

        // Sol: Blok Formu
        pnlBlokForm = CreateCardPanel(DockStyle.Top, 204);
        lblBlokFormBaslik = CreateSectionTitle("Blok Yönetimi", new Point(16, 12));
        lblBlokSecimDurum = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(155, 16),
            Text = "Yeni kayıt modu"
        };

        lblBlokAdi = CreateFieldLabel("Blok Adı *", new Point(16, 46));
        txtBlokAdi = CreateTextBox(new Point(16, 66), new Size(260, 28), 30, "Örn: A Blok");

        lblBlokKapasite = CreateFieldLabel("Kapasite *", new Point(290, 46));
        nudBlokKapasite = new NumericUpDown
        {
            Location = new Point(290, 66),
            Size = new Size(130, 28),
            Minimum = 1,
            Maximum = 10000,
            Value = 50,
            Font = new Font("Segoe UI", 9.5F)
        };

        lblBlokKonum = CreateFieldLabel("Konum / Açıklama", new Point(16, 100));
        txtBlokKonum = CreateTextBox(new Point(16, 120), new Size(404, 28), 100, "Örn: Kuzey Girişi, Kapalı Alan");

        btnBlokEkle = CreateActionButton("Ekle", Color.FromArgb(5, 150, 105), new Point(16, 158), new Size(80, 32));
        btnBlokGuncelle = CreateActionButton("Güncelle", Color.FromArgb(37, 99, 235), new Point(102, 158), new Size(92, 32));
        btnBlokSil = CreateActionButton("Sil", Color.FromArgb(220, 38, 38), new Point(200, 158), new Size(68, 32));
        btnBlokTemizle = CreateActionButton("Temizle", Color.FromArgb(100, 116, 139), new Point(274, 158), new Size(78, 32));
        btnBlokYenile = CreateActionButton("Yenile", Color.FromArgb(71, 85, 105), new Point(358, 158), new Size(74, 32));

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
        pnlBlokGrid.MinimumSize = new Size(0, 230);
        dgvBloklar = CreateStyledGrid();
        dgvBloklar.MinimumSize = new Size(0, 200);
        dgvBloklar.SelectionChanged += DgvBloklar_SelectionChanged;
        pnlBlokGrid.Controls.Add(dgvBloklar);

        var pnlBlokSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        splitBlokPark.Panel1.Controls.Add(pnlBlokGrid);
        splitBlokPark.Panel1.Controls.Add(pnlBlokSpacer);
        splitBlokPark.Panel1.Controls.Add(pnlBlokForm);

        // Sağ: Park Yeri Formu
        pnlParkForm = CreateCardPanel(DockStyle.Top, 204);
        lblParkFormBaslik = CreateSectionTitle("Park Yerleri — Blok Seçin", new Point(16, 12));

        lblYerNo = CreateFieldLabel("Yer No *", new Point(16, 46));
        txtYerNo = CreateTextBox(new Point(16, 66), new Size(195, 28), 15, "Örn: A-01");

        lblKatNo = CreateFieldLabel("Kat No *", new Point(225, 46));
        nudKatNo = new NumericUpDown
        {
            Location = new Point(225, 66),
            Size = new Size(135, 28),
            Minimum = -10,
            Maximum = 30,
            Value = 0,
            Font = new Font("Segoe UI", 9.5F)
        };

        lblYerTipi = CreateFieldLabel("Yer Tipi *", new Point(16, 100));
        cmbYerTipi = new ComboBox
        {
            Location = new Point(16, 120),
            Size = new Size(195, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        cmbYerTipi.Items.AddRange(new object[] { "Standart", "Engelli", "Elektrikli" });
        cmbYerTipi.SelectedIndex = 0;

        lblParkDurum = CreateFieldLabel("Durum (Bos / Bakimda)", new Point(225, 100));
        cmbParkDurum = new ComboBox
        {
            Location = new Point(225, 120),
            Size = new Size(170, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        cmbParkDurum.Items.AddRange(new object[] { "Bos", "Bakimda" });
        cmbParkDurum.SelectedIndex = 0;

        btnParkEkle = CreateActionButton("Park Yeri Ekle", Color.FromArgb(5, 150, 105), new Point(16, 158), new Size(116, 32));
        btnParkGuncelle = CreateActionButton("Durum Güncelle", Color.FromArgb(37, 99, 235), new Point(138, 158), new Size(124, 32));
        btnParkSil = CreateActionButton("Sil", Color.FromArgb(220, 38, 38), new Point(268, 158), new Size(68, 32));
        btnParkTemizle = CreateActionButton("Temizle", Color.FromArgb(100, 116, 139), new Point(342, 158), new Size(80, 32));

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
        pnlParkGrid.MinimumSize = new Size(0, 230);
        dgvParkYerleri = CreateStyledGrid();
        dgvParkYerleri.MinimumSize = new Size(0, 200);
        dgvParkYerleri.SelectionChanged += DgvParkYerleri_SelectionChanged;
        dgvParkYerleri.CellFormatting += DgvParkYerleri_CellFormatting;
        pnlParkGrid.Controls.Add(dgvParkYerleri);

        var pnlParkSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        splitBlokPark.Panel2.Controls.Add(pnlParkGrid);
        splitBlokPark.Panel2.Controls.Add(pnlParkSpacer);
        splitBlokPark.Panel2.Controls.Add(pnlParkForm);

        tabBlokPark.Controls.Add(splitBlokPark);

        // ============================================================
        // 2. SEKME: ABONELİK PAKETLERİ YÖNETİMİ
        // ============================================================
        tabPaketler = new TabPage("2. Abonelik Paketleri")
        {
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlPaketForm = CreateCardPanel(DockStyle.Top, 212);
        lblPaketFormBaslik = CreateSectionTitle("Abonelik Paketi Yönetimi", new Point(18, 12));
        lblPaketSecimDurum = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(250, 16),
            Text = "Yeni paket ekleme modu"
        };

        lblPaketAdi = CreateFieldLabel("Paket Adı *", new Point(18, 46));
        txtPaketAdi = CreateTextBox(new Point(18, 66), new Size(255, 28), 50, "Örn: Aylık Standart Paket");

        lblSureTipi = CreateFieldLabel("Süre Tipi *", new Point(288, 46));
        cmbSureTipi = new ComboBox
        {
            Location = new Point(288, 66),
            Size = new Size(140, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        cmbSureTipi.Items.AddRange(new object[] { "Aylik", "Yillik" });
        cmbSureTipi.SelectedIndex = 0;
        cmbSureTipi.SelectedIndexChanged += CmbSureTipi_SelectedIndexChanged;

        lblSureAy = CreateFieldLabel("Süre (Ay) *", new Point(444, 46));
        nudSureAy = new NumericUpDown
        {
            Location = new Point(444, 66),
            Size = new Size(108, 28),
            Minimum = 1,
            Maximum = 120,
            Value = 1,
            Font = new Font("Segoe UI", 9.5F)
        };

        lblPaketUcret = CreateFieldLabel("Ücret (₺) *", new Point(568, 46));
        nudPaketUcret = new NumericUpDown
        {
            Location = new Point(568, 66),
            Size = new Size(145, 28),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 9999999.99m,
            Increment = 50,
            Value = 1000,
            Font = new Font("Segoe UI", 9.5F)
        };

        chkPaketAktif = new CheckBox
        {
            AutoSize = true,
            Checked = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(734, 69),
            Text = "Aktif Paket"
        };

        lblPaketAciklama = CreateFieldLabel("Açıklama", new Point(18, 102));
        txtPaketAciklama = CreateTextBox(new Point(18, 122), new Size(810, 28), 500, "Paket avantajları ve kapsam bilgisi...");

        btnPaketEkle = CreateActionButton("Paket Ekle", Color.FromArgb(5, 150, 105), new Point(18, 164), new Size(110, 34));
        btnPaketGuncelle = CreateActionButton("Güncelle", Color.FromArgb(37, 99, 235), new Point(136, 164), new Size(104, 34));
        btnPaketSil = CreateActionButton("Sil", Color.FromArgb(220, 38, 38), new Point(248, 164), new Size(82, 34));
        btnPaketTemizle = CreateActionButton("Temizle", Color.FromArgb(100, 116, 139), new Point(338, 164), new Size(92, 34));
        btnPaketYenile = CreateActionButton("Yenile", Color.FromArgb(71, 85, 105), new Point(438, 164), new Size(92, 34));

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
        pnlPaketGrid.MinimumSize = new Size(0, 240);
        dgvPaketler = CreateStyledGrid();
        dgvPaketler.MinimumSize = new Size(0, 210);
        dgvPaketler.SelectionChanged += DgvPaketler_SelectionChanged;
        pnlPaketGrid.Controls.Add(dgvPaketler);

        var pnlPaketSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        tabPaketler.Controls.Add(pnlPaketGrid);
        tabPaketler.Controls.Add(pnlPaketSpacer);
        tabPaketler.Controls.Add(pnlPaketForm);

        // ============================================================
        // 3. SEKME: ABONELİK BAŞVURU ONAYI
        // ============================================================
        tabBasvurular = new TabPage("3. Başvuru Onayı")
        {
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlBasvuruIslem = CreateCardPanel(DockStyle.Top, 156);
        lblBasvuruBaslik = CreateSectionTitle("Bekleyen Abonelik Başvuruları", new Point(18, 12));
        lblBasvuruNot = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(18, 38),
            Text = "Onaylanan başvurular veritabanı trigger'ı (trg_basvuru_onay) tarafından otomatik olarak Abonelik oluşturur ve uygun park yerini Rezerve yapar."
        };

        lblSeciliBasvuru = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(18, 66),
            Text = "Seçili Başvuru: Listeden bir başvuru seçin"
        };

        btnBasvuruOnayla = CreateActionButton("Başvuruyu Onayla", Color.FromArgb(5, 150, 105), new Point(18, 102), new Size(156, 36));
        lblRedNedeni = CreateFieldLabel("Red Nedeni:", new Point(192, 110));
        txtRedNedeni = CreateTextBox(new Point(278, 106), new Size(410, 28), 300, "Reddetmek için açıklama girin...");
        btnBasvuruReddet = CreateActionButton("Reddet", Color.FromArgb(220, 38, 38), new Point(700, 102), new Size(110, 36));
        btnBasvuruYenile = CreateActionButton("Listeyi Yenile", Color.FromArgb(71, 85, 105), new Point(822, 102), new Size(124, 36));

        btnBasvuruOnayla.Click += BtnBasvuruOnayla_Click;
        btnBasvuruReddet.Click += BtnBasvuruReddet_Click;
        btnBasvuruYenile.Click += BtnBasvuruYenile_Click;

        pnlBasvuruIslem.Controls.AddRange(new Control[]
        {
            lblBasvuruBaslik, lblBasvuruNot, lblSeciliBasvuru,
            btnBasvuruOnayla, lblRedNedeni, txtRedNedeni, btnBasvuruReddet, btnBasvuruYenile
        });

        pnlBasvuruGrid = CreateGridCardPanel();
        pnlBasvuruGrid.MinimumSize = new Size(0, 240);
        dgvBasvurular = CreateStyledGrid();
        dgvBasvurular.MinimumSize = new Size(0, 210);
        dgvBasvurular.SelectionChanged += DgvBasvurular_SelectionChanged;
        pnlBasvuruGrid.Controls.Add(dgvBasvurular);

        var pnlBasvuruSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        tabBasvurular.Controls.Add(pnlBasvuruGrid);
        tabBasvurular.Controls.Add(pnlBasvuruSpacer);
        tabBasvurular.Controls.Add(pnlBasvuruIslem);

        // ============================================================
        // 4. SEKME: ANLIK ARAÇ GİRİŞ-ÇIKIŞ
        // ============================================================
        tabGirisCikis = new TabPage("4. Araç Giriş-Çıkış")
        {
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlGirisForm = CreateCardPanel(DockStyle.Top, 154);
        lblGirisPanelBaslik = CreateSectionTitle("Araç Giriş İşlemi", new Point(16, 10));

        rbKayitliArac = new RadioButton
        {
            AutoSize = true,
            Checked = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(185, 11),
            Text = "Kayıtlı Araç"
        };
        rbKayitliArac.CheckedChanged += AracTipiDegisti;

        rbMisafirArac = new RadioButton
        {
            AutoSize = true,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(305, 11),
            Text = "Misafir Araç"
        };
        rbMisafirArac.CheckedChanged += AracTipiDegisti;

        lblKayitliArac = CreateFieldLabel("Kayıtlı Araç Seçimi", new Point(16, 40));
        cmbKayitliArac = new ComboBox
        {
            Location = new Point(16, 58),
            Size = new Size(430, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        cmbKayitliArac.SelectedIndexChanged += CmbKayitliArac_SelectedIndexChanged;

        lblMisafirPlaka = CreateFieldLabel("Misafir Plaka", new Point(464, 40));
        txtMisafirPlaka = CreateTextBox(new Point(464, 58), new Size(210, 28), 15, "Örn: 34ABC123");
        txtMisafirPlaka.CharacterCasing = CharacterCasing.Upper;
        txtMisafirPlaka.Enabled = false;

        lblUygunParkYeri = CreateFieldLabel("Uygun Park Yeri (Boş veya Seçili Aracın Aktif Abonelik Rezerve Yeri)", new Point(16, 92));
        cmbUygunParkYeri = new ComboBox
        {
            Location = new Point(16, 110),
            Size = new Size(540, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };

        btnAracGiris = CreateActionButton("Araç Girişi Kaydet", Color.FromArgb(37, 99, 235), new Point(572, 108), new Size(166, 32));
        btnGirisCikisYenile = CreateActionButton("Yenile", Color.FromArgb(71, 85, 105), new Point(748, 108), new Size(98, 32));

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
        pnlAktifAraclar.MinimumSize = new Size(0, 276);

        pnlAktifAracBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 6)
        };

        lblAktifAracBaslik = CreateSectionTitle("İçerideki Aktif Araçlar", new Point(2, 8));
        lblAktifAracSayisi = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(208, 11),
            Text = "(0 araç)"
        };

        btnAracCikis = CreateActionButton("Seçili Aracın Çıkışını Yap", Color.FromArgb(15, 118, 110), new Point(0, 2), new Size(220, 32));
        btnAracCikis.Dock = DockStyle.Right;
        btnAracCikis.Click += BtnAracCikis_Click;

        pnlAktifAracBar.Controls.Add(lblAktifAracBaslik);
        pnlAktifAracBar.Controls.Add(lblAktifAracSayisi);
        pnlAktifAracBar.Controls.Add(btnAracCikis);

        dgvAktifAraclar = CreateStyledGrid();
        dgvAktifAraclar.MinimumSize = new Size(0, 210);

        pnlAktifAraclar.Controls.Add(dgvAktifAraclar);
        pnlAktifAraclar.Controls.Add(pnlAktifAracBar);

        var pnlGirisCikisSpacer = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent };
        tabGirisCikis.Controls.Add(pnlAktifAraclar);
        tabGirisCikis.Controls.Add(pnlGirisCikisSpacer);
        tabGirisCikis.Controls.Add(pnlGirisForm);

        // ============================================================
        // 5. SEKME: RAPORLAR VE BAKIM
        // ============================================================
        tabRaporlar = new TabPage("5. Raporlar ve Bakım")
        {
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlRaporButonlar = CreateCardPanel(DockStyle.Top, 126);
        lblRaporPanelBaslik = CreateSectionTitle("Raporlar ve Bakım İşlemleri", new Point(18, 12));
        lblRaporPanelAciklama = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(18, 38),
            Text = "PostgreSQL rapor fonksiyonlarını görüntüleyebilir veya süresi dolan abonelikleri bakım prosedürü ile güncelleyebilirsiniz."
        };

        btnBlokDolulukRaporu = CreateActionButton("Blok Doluluk Raporu", Color.FromArgb(37, 99, 235), new Point(18, 72), new Size(210, 38));
        btnAbonelikDagilimRaporu = CreateActionButton("Abonelik Dağılım Raporu", Color.FromArgb(79, 70, 229), new Point(242, 72), new Size(225, 38));
        btnSuresiDolanGuncelle = CreateActionButton("Süresi Dolan Abonelikleri Güncelle", Color.FromArgb(217, 119, 6), new Point(481, 72), new Size(275, 38));

        btnBlokDolulukRaporu.Click += BtnBlokDolulukRaporu_Click;
        btnAbonelikDagilimRaporu.Click += BtnAbonelikDagilimRaporu_Click;
        btnSuresiDolanGuncelle.Click += BtnSuresiDolanGuncelle_Click;

        pnlRaporButonlar.Controls.AddRange(new Control[]
        {
            lblRaporPanelBaslik, lblRaporPanelAciklama,
            btnBlokDolulukRaporu, btnAbonelikDagilimRaporu, btnSuresiDolanGuncelle
        });

        pnlRaporGrid = CreateGridCardPanel();
        pnlRaporGrid.MinimumSize = new Size(0, 260);
        lblRaporSonucBaslik = new Label
        {
            Dock = DockStyle.Top,
            Height = 36,
            Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Rapor görüntülemek için yukarıdaki butonlardan birini seçin.",
            TextAlign = ContentAlignment.MiddleLeft
        };
        dgvRapor = CreateStyledGrid();
        dgvRapor.MinimumSize = new Size(0, 200);

        pnlRaporGrid.Controls.Add(dgvRapor);
        pnlRaporGrid.Controls.Add(lblRaporSonucBaslik);

        var pnlRaporSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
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
        // ALT AÇILIR-KAPANIR SALT OKUNUR SQL GÜNLÜĞÜ PANELİ (AÇIK TEMA)
        // ============================================================
        splSqlPanel = new Splitter
        {
            Dock = DockStyle.Bottom,
            Height = 6,
            BackColor = Color.FromArgb(203, 213, 225),
            Cursor = Cursors.HSplit,
            MinSize = 100,
            MinExtra = 320,
            Visible = false
        };
        splSqlPanel.MouseEnter += (_, _) => splSqlPanel.BackColor = Color.FromArgb(148, 163, 184);
        splSqlPanel.MouseLeave += (_, _) => splSqlPanel.BackColor = Color.FromArgb(203, 213, 225);
        splSqlPanel.Paint += (s, e) =>
        {
            if (s is Splitter sp)
            {
                int gripWidth = 36;
                int x1 = (sp.Width - gripWidth) / 2;
                int y = sp.Height / 2;
                using var pen = new Pen(Color.FromArgb(100, 116, 139), 1.5F);
                e.Graphics.DrawLine(pen, x1, y, x1 + gripWidth, y);
            }
        };

        pnlSqlContainer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 160,
            Visible = false,
            BackColor = Color.FromArgb(248, 250, 252)
        };

        pnlSqlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 36,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(12, 5, 10, 5)
        };
        pnlSqlHeader.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1);
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
                e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
            }
        };

        lblSqlPanelBaslik = new Label
        {
            Dock = DockStyle.Left,
            Width = 360,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Canlı SQL Günlüğü (Salt Okunur — Son 50 Sorgu)",
            TextAlign = ContentAlignment.MiddleLeft
        };

        btnSqlTemizle = CreateActionButton("Temizle", Color.FromArgb(100, 116, 139), new Point(0, 0), new Size(84, 26));
        btnSqlTemizle.Dock = DockStyle.Right;
        btnSqlTemizle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnSqlTemizle.Click += BtnSqlTemizle_Click;

        var pnlSqlBtnSpacer = new Panel
        {
            Dock = DockStyle.Right,
            Width = 8,
            BackColor = Color.Transparent
        };

        btnSqlKopyala = CreateActionButton("Son Sorguyu Kopyala", Color.FromArgb(37, 99, 235), new Point(0, 0), new Size(154, 26));
        btnSqlKopyala.Dock = DockStyle.Right;
        btnSqlKopyala.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        btnSqlKopyala.Click += BtnSqlKopyala_Click;

        pnlSqlHeader.Controls.Add(lblSqlPanelBaslik);
        pnlSqlHeader.Controls.Add(btnSqlKopyala);
        pnlSqlHeader.Controls.Add(pnlSqlBtnSpacer);
        pnlSqlHeader.Controls.Add(btnSqlTemizle);

        pnlSqlLogHost = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(10, 8, 10, 8)
        };

        rtbSqlLog = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Consolas", 9.2F, FontStyle.Regular),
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
            Dock = DockStyle.Bottom,
            Height = 34,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(14, 4, 14, 4)
        };
        pnlSqlToggleBar.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(203, 213, 225), 1);
                e.Graphics.DrawLine(pen, 0, 0, p.Width, 0);
            }
        };

        btnSqlToggle = new Button
        {
            Text = "▲  SQL Göster",
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Location = new Point(14, 4),
            Size = new Size(124, 26),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        btnSqlToggle.FlatAppearance.BorderSize = 1;
        btnSqlToggle.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnSqlToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 232, 240);
        btnSqlToggle.Click += BtnSqlToggle_Click;

        lblSqlOzet = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = new Point(150, 9),
            Text = "0 sorgu kaydedildi"
        };

        pnlSqlToggleBar.Controls.Add(btnSqlToggle);
        pnlSqlToggleBar.Controls.Add(lblSqlOzet);

        // Dock ve z-order hiyerarşisini SendToBack / BringToFront ile kesinleştir:
        // Dıştan içe: pnlHeader (Top) -> pnlSqlToggleBar (en alt Bottom) -> pnlSqlContainer (Bottom) -> splSqlPanel (Bottom) -> pnlBody (Fill)
        Controls.Add(pnlHeader);
        Controls.Add(pnlSqlToggleBar);
        Controls.Add(pnlSqlContainer);
        Controls.Add(splSqlPanel);
        Controls.Add(pnlBody);

        pnlHeader.SendToBack();
        pnlSqlToggleBar.BringToFront();
        pnlSqlContainer.BringToFront();
        splSqlPanel.BringToFront();
        pnlBody.BringToFront();

        Load += YoneticiForm_Load;
        Shown += YoneticiForm_Shown;
        FormClosed += YoneticiForm_FormClosed;
        ResumeLayout(false);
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
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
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
            Padding = new Padding(12)
        };
        panel.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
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
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = location,
            Text = text
        };
    }

    private static Label CreateFieldLabel(string text, Point location)
    {
        return new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            Location = location,
            Text = text
        };
    }

    private static TextBox CreateTextBox(Point location, Size size, int maxLength, string placeholder)
    {
        return new TextBox
        {
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Location = location,
            Size = size,
            MaxLength = maxLength,
            PlaceholderText = placeholder
        };
    }

    private static Button CreateActionButton(string text, Color backColor, Point location, Size size)
    {
        var button = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            Location = location,
            Size = size,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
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
            GridColor = Color.FromArgb(226, 232, 240),
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeight = 36,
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
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI Semibold", 9.2F, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 8, 0),
            SelectionBackColor = Color.FromArgb(248, 250, 252),
            SelectionForeColor = Color.FromArgb(51, 65, 85)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 9.2F, FontStyle.Regular),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(8, 0, 8, 0)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(249, 250, 251),
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(15, 23, 42)
        };

        grid.RowTemplate.Height = 32;
        return grid;
    }

    #endregion
}

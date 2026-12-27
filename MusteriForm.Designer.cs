namespace AkilliOtoparkSistemi;

partial class MusteriForm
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
    private Button btnNavAraclarim = null!;
    private Button btnNavBasvuruYap = null!;
    private Button btnNavBasvuruAbonelik = null!;
    private Button btnNavGecmisDoluluk = null!;

    // Üst Başlık
    private Panel pnlHeader = null!;
    private Panel pnlHeaderRight = null!;
    private Label lblAppTitle = null!;
    private Label lblAppSubtitle = null!;
    private Label lblMusteriBilgi = null!;
    private Button btnCikisYap = null!;

    // Ana İçerik ve Sekmeler
    private Panel pnlBody = null!;
    private TabControl tabMain = null!;
    private TabPage tabAraclarim = null!;
    private TabPage tabBasvuruYap = null!;
    private TabPage tabBasvuruAbonelik = null!;
    private TabPage tabGecmisDoluluk = null!;

    // 1. Sekme — Araçlarım
    private Panel pnlAracForm = null!;
    private Panel pnlAracGrid = null!;
    private Label lblAracFormBaslik = null!;
    private Label lblAracSecimDurum = null!;
    private Label lblPlaka = null!;
    private TextBox txtPlaka = null!;
    private Label lblMarka = null!;
    private TextBox txtMarka = null!;
    private Label lblModel = null!;
    private TextBox txtModel = null!;
    private Label lblRenk = null!;
    private TextBox txtRenk = null!;
    private Label lblAracTipi = null!;
    private ComboBox cmbAracTipi = null!;
    private Button btnAracEkle = null!;
    private Button btnAracGuncelle = null!;
    private Button btnAracSil = null!;
    private Button btnAracTemizle = null!;
    private Button btnAracYenile = null!;
    private DataGridView dgvAraclar = null!;

    // 2. Sekme — Abonelik Başvurusu Yap
    private Panel pnlBasvuruForm = null!;
    private Panel pnlPaketListe = null!;
    private Label lblBasvuruFormBaslik = null!;
    private Label lblSeciliPaketBilgi = null!;
    private Label lblBasvuruArac = null!;
    private ComboBox cmbBasvuruArac = null!;
    private Label lblTercihBlok = null!;
    private ComboBox cmbTercihBlok = null!;
    private Button btnBasvuruGonder = null!;
    private Button btnPaketYenile = null!;
    private Label lblPaketListeBaslik = null!;
    private DataGridView dgvAktifPaketler = null!;

    // 3. Sekme — Başvurularım ve Aktif Aboneliklerim
    private TableLayoutPanel tlpBasvuruAbonelik = null!;
    private Panel pnlBasvurularim = null!;
    private Panel pnlBasvurularimBar = null!;
    private Label lblBasvurularimBaslik = null!;
    private Button btnBasvuruAbonelikYenile = null!;
    private DataGridView dgvBasvurularim = null!;

    private Panel pnlAboneliklerim = null!;
    private Label lblAboneliklerimBaslik = null!;
    private DataGridView dgvAboneliklerim = null!;

    // 4. Sekme — Giriş-Çıkış Geçmişim ve Anlık Doluluk
    private TableLayoutPanel tlpGecmisDoluluk = null!;
    private Panel pnlGecmis = null!;
    private Panel pnlGecmisBar = null!;
    private Label lblGecmisBaslik = null!;
    private Button btnGecmisYenile = null!;
    private DataGridView dgvGirisCikisGecmis = null!;

    private Panel pnlDoluluk = null!;
    private Label lblDolulukBaslik = null!;
    private DataGridView dgvAnlikDoluluk = null!;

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
        ClientSize = new Size(1280, 768);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        MinimumSize = new Size(1120, 680);
        Name = "MusteriForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Akıllı Otopark ve Abonelik Yönetim Sistemi — Müşteri Portalı";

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
            Text = "Müşteri Portalı"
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
            Text = "MENÜ"
        };

        btnNavAraclarim = CreateSidebarButton("btnNavAraclarim", "Araçlarım", new Point(16, 96));
        btnNavBasvuruYap = CreateSidebarButton("btnNavBasvuruYap", "Abonelik Başvurusu", new Point(16, 136));
        btnNavBasvuruAbonelik = CreateSidebarButton("btnNavBasvuruAbonelik", "Başvurular & Abonelik", new Point(16, 176));
        btnNavGecmisDoluluk = CreateSidebarButton("btnNavGecmisDoluluk", "Geçmiş & Doluluk", new Point(16, 216));

        btnNavAraclarim.Click += (_, _) => tabMain.SelectedTab = tabAraclarim;
        btnNavBasvuruYap.Click += (_, _) => tabMain.SelectedTab = tabBasvuruYap;
        btnNavBasvuruAbonelik.Click += (_, _) => tabMain.SelectedTab = tabBasvuruAbonelik;
        btnNavGecmisDoluluk.Click += (_, _) => tabMain.SelectedTab = tabGecmisDoluluk;

        pnlSidebar.Controls.Add(btnNavGecmisDoluluk);
        pnlSidebar.Controls.Add(btnNavBasvuruAbonelik);
        pnlSidebar.Controls.Add(btnNavBasvuruYap);
        pnlSidebar.Controls.Add(btnNavAraclarim);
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
            Text = "Araçlarım"
        };

        lblAppSubtitle = new Label
        {
            Name = "lblAppSubtitle",
            AutoSize = true,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(24, 32),
            Text = "Kayıtlı araçlarınızı ekleyin, güncelleyin ve yönetin"
        };

        pnlHeaderRight = new Panel
        {
            Name = "pnlHeaderRight",
            Dock = DockStyle.Right,
            Width = 412,
            BackColor = Color.Transparent
        };

        lblMusteriBilgi = new Label
        {
            Name = "lblMusteriBilgi",
            AutoSize = false,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(0, 4),
            Size = new Size(300, 36),
            TextAlign = ContentAlignment.MiddleRight,
            Text = "Müşteri"
        };

        btnCikisYap = CreateSecondaryButton("Çıkış Yap", new Point(316, 7), new Size(92, 30));
        btnCikisYap.Name = "btnCikisYap";
        btnCikisYap.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        btnCikisYap.Click += BtnCikisYap_Click;

        pnlHeaderRight.Controls.Add(lblMusteriBilgi);
        pnlHeaderRight.Controls.Add(btnCikisYap);

        pnlHeader.Controls.Add(pnlHeaderRight);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(lblAppSubtitle);

        // ============================================================
        // ANA İÇERİK VE SEAMLESS TABCONTROL (#FAFAFA)
        // ============================================================
        pnlBody = new Panel
        {
            Name = "pnlBody",
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 16, 24, 24),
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
        // 1. SEKME: ARAÇLARIM (CRUD)
        // ============================================================
        tabAraclarim = new TabPage("1. Araçlarım")
        {
            Name = "tabAraclarim",
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlAracForm = CreateCardPanel(DockStyle.Top, 196);
        pnlAracForm.Name = "pnlAracForm";

        lblAracFormBaslik = CreateSectionTitle("Araç Bilgileri", new Point(24, 16));
        lblAracFormBaslik.Name = "lblAracFormBaslik";

        lblAracSecimDurum = new Label
        {
            Name = "lblAracSecimDurum",
            AutoSize = true,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(113, 113, 122),
            Location = new Point(152, 16),
            Padding = new Padding(8, 3, 8, 3),
            Text = "Yeni araç ekleme modu"
        };

        lblPlaka = CreateFieldLabel("Plaka *", new Point(24, 52));
        lblPlaka.Name = "lblPlaka";
        txtPlaka = CreateTextBox(new Point(24, 72), new Size(144, 36), 15, "Örn: 34ABC123");
        txtPlaka.Name = "txtPlaka";
        txtPlaka.CharacterCasing = CharacterCasing.Upper;

        lblMarka = CreateFieldLabel("Marka", new Point(184, 52));
        lblMarka.Name = "lblMarka";
        txtMarka = CreateTextBox(new Point(184, 72), new Size(152, 36), 30, "Örn: Toyota");
        txtMarka.Name = "txtMarka";

        lblModel = CreateFieldLabel("Model", new Point(352, 52));
        lblModel.Name = "lblModel";
        txtModel = CreateTextBox(new Point(352, 72), new Size(152, 36), 30, "Örn: Corolla");
        txtModel.Name = "txtModel";

        lblRenk = CreateFieldLabel("Renk", new Point(520, 52));
        lblRenk.Name = "lblRenk";
        txtRenk = CreateTextBox(new Point(520, 72), new Size(120, 36), 20, "Örn: Beyaz");
        txtRenk.Name = "txtRenk";

        lblAracTipi = CreateFieldLabel("Araç Tipi *", new Point(656, 52));
        lblAracTipi.Name = "lblAracTipi";
        cmbAracTipi = new ComboBox
        {
            Name = "cmbAracTipi",
            Location = new Point(656, 76),
            Size = new Size(144, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };
        cmbAracTipi.Items.AddRange(new object[] { "Otomobil", "SUV", "Motosiklet", "Minibüs" });
        cmbAracTipi.SelectedIndex = 0;

        btnAracEkle = CreatePrimaryButton("Araç Ekle", new Point(24, 136), new Size(96, 34));
        btnAracEkle.Name = "btnAracEkle";

        btnAracGuncelle = CreateSecondaryButton("Güncelle", new Point(128, 136), new Size(88, 34));
        btnAracGuncelle.Name = "btnAracGuncelle";

        btnAracSil = CreateDangerButton("Sil", new Point(224, 136), new Size(60, 34));
        btnAracSil.Name = "btnAracSil";

        btnAracTemizle = CreateSecondaryButton("Temizle", new Point(292, 136), new Size(80, 34));
        btnAracTemizle.Name = "btnAracTemizle";

        btnAracYenile = CreateSecondaryButton("Yenile", new Point(380, 136), new Size(72, 34));
        btnAracYenile.Name = "btnAracYenile";

        btnAracEkle.Click += BtnAracEkle_Click;
        btnAracGuncelle.Click += BtnAracGuncelle_Click;
        btnAracSil.Click += BtnAracSil_Click;
        btnAracTemizle.Click += BtnAracTemizle_Click;
        btnAracYenile.Click += BtnAracYenile_Click;

        pnlAracForm.Controls.AddRange(new Control[]
        {
            lblAracFormBaslik, lblAracSecimDurum,
            lblPlaka, txtPlaka,
            lblMarka, txtMarka,
            lblModel, txtModel,
            lblRenk, txtRenk,
            lblAracTipi, cmbAracTipi,
            btnAracEkle, btnAracGuncelle, btnAracSil, btnAracTemizle, btnAracYenile
        });

        pnlAracGrid = CreateGridCardPanel();
        pnlAracGrid.Name = "pnlAracGrid";

        dgvAraclar = CreateStyledGrid();
        dgvAraclar.Name = "dgvAraclar";
        dgvAraclar.SelectionChanged += DgvAraclar_SelectionChanged;
        pnlAracGrid.Controls.Add(dgvAraclar);

        var pnlAracSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabAraclarim.Controls.Add(pnlAracGrid);
        tabAraclarim.Controls.Add(pnlAracSpacer);
        tabAraclarim.Controls.Add(pnlAracForm);

        // ============================================================
        // 2. SEKME: ABONELİK BAŞVURUSU YAP
        // ============================================================
        tabBasvuruYap = new TabPage("2. Abonelik Başvurusu Yap")
        {
            Name = "tabBasvuruYap",
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        pnlBasvuruForm = CreateCardPanel(DockStyle.Top, 192);
        pnlBasvuruForm.Name = "pnlBasvuruForm";
        pnlBasvuruForm.Width = 832;

        lblBasvuruFormBaslik = CreateSectionTitle("Yeni Abonelik Başvurusu", new Point(24, 16));
        lblBasvuruFormBaslik.Name = "lblBasvuruFormBaslik";

        lblSeciliPaketBilgi = new Label
        {
            Name = "lblSeciliPaketBilgi",
            AutoSize = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.FromArgb(244, 244, 245),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Location = new Point(24, 48),
            Padding = new Padding(12, 0, 12, 0),
            Size = new Size(784, 36),
            Text = "Seçili Paket: Aşağıdaki listeden bir abonelik paketi seçin.",
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblSeciliPaketBilgi.Paint += (s, e) =>
        {
            if (s is Label lbl)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, lbl.Width - 1, lbl.Height - 1);
            }
        };

        lblBasvuruArac = CreateFieldLabel("Başvuru Yapılacak Araç *", new Point(24, 100));
        lblBasvuruArac.Name = "lblBasvuruArac";
        cmbBasvuruArac = new ComboBox
        {
            Name = "cmbBasvuruArac",
            Location = new Point(24, 124),
            Size = new Size(264, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        lblTercihBlok = CreateFieldLabel("Tercih Edilen Blok (İsteğe Bağlı)", new Point(304, 100));
        lblTercihBlok.Name = "lblTercihBlok";
        cmbTercihBlok = new ComboBox
        {
            Name = "cmbTercihBlok",
            Location = new Point(304, 124),
            Size = new Size(232, 32),
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White
        };

        btnBasvuruGonder = CreatePrimaryButton("Başvuru Gönder", new Point(552, 122), new Size(136, 34));
        btnBasvuruGonder.Name = "btnBasvuruGonder";

        btnPaketYenile = CreateSecondaryButton("Yenile", new Point(696, 122), new Size(76, 34));
        btnPaketYenile.Name = "btnPaketYenile";

        btnBasvuruGonder.Click += BtnBasvuruGonder_Click;
        btnPaketYenile.Click += BtnPaketYenile_Click;

        pnlBasvuruForm.Controls.AddRange(new Control[]
        {
            lblBasvuruFormBaslik, lblSeciliPaketBilgi,
            lblBasvuruArac, cmbBasvuruArac,
            lblTercihBlok, cmbTercihBlok,
            btnBasvuruGonder, btnPaketYenile
        });

        pnlPaketListe = CreateGridCardPanel();
        pnlPaketListe.Name = "pnlPaketListe";

        lblPaketListeBaslik = new Label
        {
            Name = "lblPaketListeBaslik",
            Dock = DockStyle.Top,
            Height = 40,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Padding = new Padding(0, 0, 0, 8),
            Text = "Aktif Abonelik Paketleri (Başvurmak için bir paket seçin)",
            TextAlign = ContentAlignment.MiddleLeft
        };

        dgvAktifPaketler = CreateStyledGrid();
        dgvAktifPaketler.Name = "dgvAktifPaketler";
        dgvAktifPaketler.SelectionChanged += DgvAktifPaketler_SelectionChanged;

        pnlPaketListe.Controls.Add(dgvAktifPaketler);
        pnlPaketListe.Controls.Add(lblPaketListeBaslik);

        var pnlBasvuruSpacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        tabBasvuruYap.Controls.Add(pnlPaketListe);
        tabBasvuruYap.Controls.Add(pnlBasvuruSpacer);
        tabBasvuruYap.Controls.Add(pnlBasvuruForm);

        // ============================================================
        // 3. SEKME: BAŞVURULARIM VE AKTİF ABONELİKLERİM
        // ============================================================
        tabBasvuruAbonelik = new TabPage("3. Başvurularım ve Aboneliklerim")
        {
            Name = "tabBasvuruAbonelik",
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        tlpBasvuruAbonelik = new TableLayoutPanel
        {
            Name = "tlpBasvuruAbonelik",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        tlpBasvuruAbonelik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBasvuruAbonelik.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpBasvuruAbonelik.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        // Üst: Başvurularım
        pnlBasvurularim = CreateGridCardPanel();
        pnlBasvurularim.Name = "pnlBasvurularim";
        pnlBasvurularim.Margin = new Padding(0, 0, 0, 8);

        pnlBasvurularimBar = new Panel
        {
            Name = "pnlBasvurularimBar",
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 8)
        };

        lblBasvurularimBaslik = CreateSectionTitle("Abonelik Başvurularım", new Point(0, 5));
        lblBasvurularimBaslik.Name = "lblBasvurularimBaslik";

        btnBasvuruAbonelikYenile = CreateSecondaryButton("Listeleri Yenile", new Point(0, 0), new Size(124, 34));
        btnBasvuruAbonelikYenile.Name = "btnBasvuruAbonelikYenile";
        btnBasvuruAbonelikYenile.Dock = DockStyle.Right;
        btnBasvuruAbonelikYenile.Click += BtnBasvuruAbonelikYenile_Click;

        pnlBasvurularimBar.Controls.Add(lblBasvurularimBaslik);
        pnlBasvurularimBar.Controls.Add(btnBasvuruAbonelikYenile);

        dgvBasvurularim = CreateStyledGrid();
        dgvBasvurularim.Name = "dgvBasvurularim";
        dgvBasvurularim.CellFormatting += DgvBasvurularim_CellFormatting;

        pnlBasvurularim.Controls.Add(dgvBasvurularim);
        pnlBasvurularim.Controls.Add(pnlBasvurularimBar);

        // Alt: Aktif ve Geçmiş Aboneliklerim
        pnlAboneliklerim = CreateGridCardPanel();
        pnlAboneliklerim.Name = "pnlAboneliklerim";
        pnlAboneliklerim.Margin = new Padding(0, 8, 0, 0);

        lblAboneliklerimBaslik = new Label
        {
            Name = "lblAboneliklerimBaslik",
            Dock = DockStyle.Top,
            Height = 40,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Padding = new Padding(0, 0, 0, 8),
            Text = "Onaylanan ve Aktif Aboneliklerim",
            TextAlign = ContentAlignment.MiddleLeft
        };

        dgvAboneliklerim = CreateStyledGrid();
        dgvAboneliklerim.Name = "dgvAboneliklerim";
        dgvAboneliklerim.CellFormatting += DgvAboneliklerim_CellFormatting;

        pnlAboneliklerim.Controls.Add(dgvAboneliklerim);
        pnlAboneliklerim.Controls.Add(lblAboneliklerimBaslik);

        tlpBasvuruAbonelik.Controls.Add(pnlBasvurularim, 0, 0);
        tlpBasvuruAbonelik.Controls.Add(pnlAboneliklerim, 0, 1);
        tabBasvuruAbonelik.Controls.Add(tlpBasvuruAbonelik);

        // ============================================================
        // 4. SEKME: GİRİŞ-ÇIKIŞ GEÇMİŞİM VE ANLIK DOLULUK
        // ============================================================
        tabGecmisDoluluk = new TabPage("4. Giriş-Çıkış Geçmişim ve Doluluk")
        {
            Name = "tabGecmisDoluluk",
            BackColor = Color.FromArgb(250, 250, 250),
            Padding = new Padding(0),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular)
        };

        tlpGecmisDoluluk = new TableLayoutPanel
        {
            Name = "tlpGecmisDoluluk",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        tlpGecmisDoluluk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGecmisDoluluk.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        tlpGecmisDoluluk.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));

        // Üst: Giriş-Çıkış Geçmişi
        pnlGecmis = CreateGridCardPanel();
        pnlGecmis.Name = "pnlGecmis";
        pnlGecmis.Margin = new Padding(0, 0, 0, 8);

        pnlGecmisBar = new Panel
        {
            Name = "pnlGecmisBar",
            Dock = DockStyle.Top,
            Height = 42,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 8)
        };

        lblGecmisBaslik = CreateSectionTitle("Araçlarımın Otopark Giriş-Çıkış Geçmişi", new Point(0, 5));
        lblGecmisBaslik.Name = "lblGecmisBaslik";

        btnGecmisYenile = CreateSecondaryButton("Verileri Yenile", new Point(0, 0), new Size(120, 34));
        btnGecmisYenile.Name = "btnGecmisYenile";
        btnGecmisYenile.Dock = DockStyle.Right;
        btnGecmisYenile.Click += BtnGecmisYenile_Click;

        pnlGecmisBar.Controls.Add(lblGecmisBaslik);
        pnlGecmisBar.Controls.Add(btnGecmisYenile);

        dgvGirisCikisGecmis = CreateStyledGrid();
        dgvGirisCikisGecmis.Name = "dgvGirisCikisGecmis";

        pnlGecmis.Controls.Add(dgvGirisCikisGecmis);
        pnlGecmis.Controls.Add(pnlGecmisBar);

        // Alt: Anlık Blok Doluluk Durumu (Salt Okunur)
        pnlDoluluk = CreateGridCardPanel();
        pnlDoluluk.Name = "pnlDoluluk";
        pnlDoluluk.Margin = new Padding(0, 8, 0, 0);

        lblDolulukBaslik = new Label
        {
            Name = "lblDolulukBaslik",
            Dock = DockStyle.Top,
            Height = 40,
            Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            Padding = new Padding(0, 0, 0, 8),
            Text = "Anlık Otopark Blok Doluluk Durumu (Salt Okunur)",
            TextAlign = ContentAlignment.MiddleLeft
        };

        dgvAnlikDoluluk = CreateStyledGrid();
        dgvAnlikDoluluk.Name = "dgvAnlikDoluluk";
        dgvAnlikDoluluk.CellFormatting += DgvAnlikDoluluk_CellFormatting;

        pnlDoluluk.Controls.Add(dgvAnlikDoluluk);
        pnlDoluluk.Controls.Add(lblDolulukBaslik);

        tlpGecmisDoluluk.Controls.Add(pnlGecmis, 0, 0);
        tlpGecmisDoluluk.Controls.Add(pnlDoluluk, 0, 1);
        tabGecmisDoluluk.Controls.Add(tlpGecmisDoluluk);

        // Sekmeleri TabControl'e ekle
        tabMain.TabPages.Add(tabAraclarim);
        tabMain.TabPages.Add(tabBasvuruYap);
        tabMain.TabPages.Add(tabBasvuruAbonelik);
        tabMain.TabPages.Add(tabGecmisDoluluk);

        pnlBody.Controls.Add(tabMain);

        // Dock önceliği: Sidebar tam sol, Header üst sağ, Body kalan alan
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
        Controls.Add(pnlSidebar);

        Load += MusteriForm_Load;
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
            UseMnemonic = false,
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

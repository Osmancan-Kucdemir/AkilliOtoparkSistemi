namespace AkilliOtoparkSistemi;

partial class MusteriForm
{
    private System.ComponentModel.IContainer components = null;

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
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1180, 740);
        MinimumSize = new Size(1020, 660);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        Name = "MusteriForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Akıllı Otopark ve Abonelik Yönetim Sistemi — Müşteri Portalı";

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
            Text = "AKILLI OTOPARK  |  MÜŞTERİ PORTALI"
        };

        lblAppSubtitle = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular),
            ForeColor = Color.FromArgb(148, 163, 184),
            Location = new Point(22, 40),
            Text = "Araç Yönetimi, Abonelik Başvuruları, Aktif Abonelikler ve Giriş-Çıkış Geçmişi"
        };

        pnlHeaderRight = new Panel
        {
            Dock = DockStyle.Right,
            Width = 430,
            BackColor = Color.Transparent
        };

        lblMusteriBilgi = new Label
        {
            AutoSize = false,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 232, 240),
            Location = new Point(0, 8),
            Size = new Size(285, 36),
            TextAlign = ContentAlignment.MiddleRight,
            Text = "Müşteri"
        };

        btnCikisYap = CreateActionButton("Çıkış Yap", Color.FromArgb(220, 38, 38), new Point(298, 8), new Size(124, 34));
        btnCikisYap.Click += BtnCikisYap_Click;

        pnlHeaderRight.Controls.Add(lblMusteriBilgi);
        pnlHeaderRight.Controls.Add(btnCikisYap);

        pnlHeader.Controls.Add(pnlHeaderRight);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(lblAppSubtitle);

        // Ana İçerik ve TabControl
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
            Padding = new Point(14, 6)
        };
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // ============================================================
        // 1. SEKME: ARAÇLARIM (CRUD)
        // ============================================================
        tabAraclarim = new TabPage("1. Araçlarım")
        {
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlAracForm = CreateCardPanel(DockStyle.Top, 198);
        lblAracFormBaslik = CreateSectionTitle("Araç Bilgileri", new Point(18, 12));
        lblAracSecimDurum = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Italic),
            ForeColor = Color.FromArgb(100, 116, 139),
            Location = new Point(160, 16),
            Text = "Yeni araç ekleme modu"
        };

        lblPlaka = CreateFieldLabel("Plaka *", new Point(18, 46));
        txtPlaka = CreateTextBox(new Point(18, 66), new Size(175, 28), 15, "Örn: 34ABC123");
        txtPlaka.CharacterCasing = CharacterCasing.Upper;

        lblMarka = CreateFieldLabel("Marka", new Point(208, 46));
        txtMarka = CreateTextBox(new Point(208, 66), new Size(190, 28), 30, "Örn: Toyota");

        lblModel = CreateFieldLabel("Model", new Point(412, 46));
        txtModel = CreateTextBox(new Point(412, 66), new Size(190, 28), 30, "Örn: Corolla");

        lblRenk = CreateFieldLabel("Renk", new Point(616, 46));
        txtRenk = CreateTextBox(new Point(616, 66), new Size(145, 28), 20, "Örn: Beyaz");

        lblAracTipi = CreateFieldLabel("Araç Tipi *", new Point(775, 46));
        cmbAracTipi = new ComboBox
        {
            Location = new Point(775, 66),
            Size = new Size(165, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };
        cmbAracTipi.Items.AddRange(new object[] { "Otomobil", "SUV", "Motosiklet", "Minibüs" });
        cmbAracTipi.SelectedIndex = 0;

        btnAracEkle = CreateActionButton("Araç Ekle", Color.FromArgb(5, 150, 105), new Point(18, 128), new Size(116, 36));
        btnAracGuncelle = CreateActionButton("Güncelle", Color.FromArgb(37, 99, 235), new Point(142, 128), new Size(106, 36));
        btnAracSil = CreateActionButton("Sil", Color.FromArgb(220, 38, 38), new Point(256, 128), new Size(86, 36));
        btnAracTemizle = CreateActionButton("Temizle", Color.FromArgb(100, 116, 139), new Point(350, 128), new Size(96, 36));
        btnAracYenile = CreateActionButton("Yenile", Color.FromArgb(71, 85, 105), new Point(454, 128), new Size(96, 36));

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
        dgvAraclar = CreateStyledGrid();
        dgvAraclar.SelectionChanged += DgvAraclar_SelectionChanged;
        pnlAracGrid.Controls.Add(dgvAraclar);

        var pnlAracSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        tabAraclarim.Controls.Add(pnlAracGrid);
        tabAraclarim.Controls.Add(pnlAracSpacer);
        tabAraclarim.Controls.Add(pnlAracForm);

        // ============================================================
        // 2. SEKME: ABONELİK BAŞVURUSU YAP
        // ============================================================
        tabBasvuruYap = new TabPage("2. Abonelik Başvurusu Yap")
        {
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        pnlBasvuruForm = CreateCardPanel(DockStyle.Top, 174);
        lblBasvuruFormBaslik = CreateSectionTitle("Yeni Abonelik Başvurusu", new Point(18, 12));
        lblSeciliPaketBilgi = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(37, 99, 235),
            Location = new Point(18, 40),
            Text = "Seçili Paket: Aşağıdaki listeden bir abonelik paketi seçin."
        };

        lblBasvuruArac = CreateFieldLabel("Başvuru Yapılacak Araç *", new Point(18, 74));
        cmbBasvuruArac = new ComboBox
        {
            Location = new Point(18, 96),
            Size = new Size(340, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };

        lblTercihBlok = CreateFieldLabel("Tercih Edilen Blok (İsteğe Bağlı)", new Point(376, 74));
        cmbTercihBlok = new ComboBox
        {
            Location = new Point(376, 96),
            Size = new Size(270, 28),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F)
        };

        btnBasvuruGonder = CreateActionButton("Başvuru Gönder", Color.FromArgb(37, 99, 235), new Point(664, 92), new Size(166, 36));
        btnPaketYenile = CreateActionButton("Yenile", Color.FromArgb(71, 85, 105), new Point(840, 92), new Size(96, 36));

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
        lblPaketListeBaslik = new Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Aktif Abonelik Paketleri (Başvurmak için bir paket seçin)",
            TextAlign = ContentAlignment.MiddleLeft
        };
        dgvAktifPaketler = CreateStyledGrid();
        dgvAktifPaketler.SelectionChanged += DgvAktifPaketler_SelectionChanged;

        pnlPaketListe.Controls.Add(dgvAktifPaketler);
        pnlPaketListe.Controls.Add(lblPaketListeBaslik);

        var pnlBasvuruSpacer = new Panel { Dock = DockStyle.Top, Height = 10, BackColor = Color.Transparent };
        tabBasvuruYap.Controls.Add(pnlPaketListe);
        tabBasvuruYap.Controls.Add(pnlBasvuruSpacer);
        tabBasvuruYap.Controls.Add(pnlBasvuruForm);

        // ============================================================
        // 3. SEKME: BAŞVURULARIM VE AKTİF ABONELİKLERİM
        // ============================================================
        tabBasvuruAbonelik = new TabPage("3. Başvurularım ve Aboneliklerim")
        {
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        tlpBasvuruAbonelik = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        tlpBasvuruAbonelik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBasvuruAbonelik.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        tlpBasvuruAbonelik.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

        // Üst: Başvurularım
        pnlBasvurularim = CreateGridCardPanel();
        pnlBasvurularim.Margin = new Padding(0, 0, 0, 8);

        pnlBasvurularimBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 6)
        };
        lblBasvurularimBaslik = CreateSectionTitle("Abonelik Başvurularım", new Point(2, 6));
        btnBasvuruAbonelikYenile = CreateActionButton("Listeleri Yenile", Color.FromArgb(71, 85, 105), new Point(0, 2), new Size(134, 32));
        btnBasvuruAbonelikYenile.Dock = DockStyle.Right;
        btnBasvuruAbonelikYenile.Click += BtnBasvuruAbonelikYenile_Click;

        pnlBasvurularimBar.Controls.Add(lblBasvurularimBaslik);
        pnlBasvurularimBar.Controls.Add(btnBasvuruAbonelikYenile);

        dgvBasvurularim = CreateStyledGrid();
        dgvBasvurularim.CellFormatting += DgvBasvurularim_CellFormatting;

        pnlBasvurularim.Controls.Add(dgvBasvurularim);
        pnlBasvurularim.Controls.Add(pnlBasvurularimBar);

        // Alt: Aktif ve Geçmiş Aboneliklerim
        pnlAboneliklerim = CreateGridCardPanel();
        pnlAboneliklerim.Margin = new Padding(0, 4, 0, 0);

        lblAboneliklerimBaslik = new Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Onaylanan ve Aktif Aboneliklerim",
            TextAlign = ContentAlignment.MiddleLeft
        };
        dgvAboneliklerim = CreateStyledGrid();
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
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(10),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
        };

        tlpGecmisDoluluk = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        tlpGecmisDoluluk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGecmisDoluluk.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tlpGecmisDoluluk.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

        // Üst: Giriş-Çıkış Geçmişi
        pnlGecmis = CreateGridCardPanel();
        pnlGecmis.Margin = new Padding(0, 0, 0, 8);

        pnlGecmisBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, 6)
        };
        lblGecmisBaslik = CreateSectionTitle("Araçlarımın Otopark Giriş-Çıkış Geçmişi", new Point(2, 6));
        btnGecmisYenile = CreateActionButton("Verileri Yenile", Color.FromArgb(37, 99, 235), new Point(0, 2), new Size(134, 32));
        btnGecmisYenile.Dock = DockStyle.Right;
        btnGecmisYenile.Click += BtnGecmisYenile_Click;

        pnlGecmisBar.Controls.Add(lblGecmisBaslik);
        pnlGecmisBar.Controls.Add(btnGecmisYenile);

        dgvGirisCikisGecmis = CreateStyledGrid();

        pnlGecmis.Controls.Add(dgvGirisCikisGecmis);
        pnlGecmis.Controls.Add(pnlGecmisBar);

        // Alt: Anlık Blok Doluluk Durumu (Salt Okunur)
        pnlDoluluk = CreateGridCardPanel();
        pnlDoluluk.Margin = new Padding(0, 4, 0, 0);

        lblDolulukBaslik = new Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Text = "Anlık Otopark Blok Doluluk Durumu (Salt Okunur)",
            TextAlign = ContentAlignment.MiddleLeft
        };
        dgvAnlikDoluluk = CreateStyledGrid();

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

        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);

        Load += MusteriForm_Load;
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

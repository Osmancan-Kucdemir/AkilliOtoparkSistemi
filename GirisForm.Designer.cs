namespace AkilliOtoparkSistemi;

partial class GirisForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlBrand = null!;
    private Panel pnlLogoBadge = null!;
    private Label lblBrandTitle = null!;
    private Label lblBrandSubtitle = null!;
    private Panel pnlBrandDivider = null!;
    private Label lblFeature1 = null!;
    private Label lblFeature2 = null!;
    private Label lblFeature3 = null!;
    private Button btnDbTest = null!;
    private Label lblDbStatus = null!;

    private Panel pnlMain = null!;
    private Panel pnlCard = null!;
    private Panel pnlTabs = null!;
    private Button btnTabMusteri = null!;
    private Button btnTabYonetici = null!;
    private Button btnTabKayit = null!;
    private Panel pnlTabIndicator = null!;

    // Giriş Paneli
    private Panel pnlGiris = null!;
    private Label lblRolBadge = null!;
    private Label lblGirisBaslik = null!;
    private Label lblGirisAciklama = null!;
    private Label lblGirisEposta = null!;
    private TextBox txtGirisEposta = null!;
    private Label lblGirisSifre = null!;
    private TextBox txtGirisSifre = null!;
    private CheckBox chkGirisSifreGoster = null!;
    private Label lblGirisMesaj = null!;
    private Button btnGirisYap = null!;
    private LinkLabel lnkYeniKayit = null!;

    // Kayıt Paneli
    private Panel pnlKayit = null!;
    private Label lblKayitBaslik = null!;
    private Label lblKayitAciklama = null!;
    private Label lblKayitAd = null!;
    private TextBox txtKayitAd = null!;
    private Label lblKayitSoyad = null!;
    private TextBox txtKayitSoyad = null!;
    private Label lblKayitEposta = null!;
    private TextBox txtKayitEposta = null!;
    private Label lblKayitTelefon = null!;
    private TextBox txtKayitTelefon = null!;
    private Label lblKayitSifre = null!;
    private TextBox txtKayitSifre = null!;
    private Label lblKayitSifreTekrar = null!;
    private TextBox txtKayitSifreTekrar = null!;
    private CheckBox chkKayitSifreGoster = null!;
    private Label lblKayitMesaj = null!;
    private Button btnKayitOl = null!;
    private LinkLabel lnkGiriseDon = null!;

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
        pnlBrand = new Panel();
        pnlLogoBadge = new Panel();
        lblBrandTitle = new Label();
        lblBrandSubtitle = new Label();
        pnlBrandDivider = new Panel();
        lblFeature1 = new Label();
        lblFeature2 = new Label();
        lblFeature3 = new Label();
        btnDbTest = new Button();
        lblDbStatus = new Label();

        pnlMain = new Panel();
        pnlCard = new Panel();
        pnlTabs = new Panel();
        btnTabMusteri = new Button();
        btnTabYonetici = new Button();
        btnTabKayit = new Button();
        pnlTabIndicator = new Panel();

        pnlGiris = new Panel();
        lblRolBadge = new Label();
        lblGirisBaslik = new Label();
        lblGirisAciklama = new Label();
        lblGirisEposta = new Label();
        txtGirisEposta = new TextBox();
        lblGirisSifre = new Label();
        txtGirisSifre = new TextBox();
        chkGirisSifreGoster = new CheckBox();
        lblGirisMesaj = new Label();
        btnGirisYap = new Button();
        lnkYeniKayit = new LinkLabel();

        pnlKayit = new Panel();
        lblKayitBaslik = new Label();
        lblKayitAciklama = new Label();
        lblKayitAd = new Label();
        txtKayitAd = new TextBox();
        lblKayitSoyad = new Label();
        txtKayitSoyad = new TextBox();
        lblKayitEposta = new Label();
        txtKayitEposta = new TextBox();
        lblKayitTelefon = new Label();
        txtKayitTelefon = new TextBox();
        lblKayitSifre = new Label();
        txtKayitSifre = new TextBox();
        lblKayitSifreTekrar = new Label();
        txtKayitSifreTekrar = new TextBox();
        chkKayitSifreGoster = new CheckBox();
        lblKayitMesaj = new Label();
        btnKayitOl = new Button();
        lnkGiriseDon = new LinkLabel();

        pnlBrand.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlCard.SuspendLayout();
        pnlTabs.SuspendLayout();
        pnlGiris.SuspendLayout();
        pnlKayit.SuspendLayout();
        SuspendLayout();

        //
        // pnlBrand (Sol Marka / Karşılama Alanı — Nötr Zinc #F4F4F5 + 1px #E4E4E7)
        //
        pnlBrand.BackColor = Color.FromArgb(244, 244, 245);
        pnlBrand.Dock = DockStyle.Left;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Padding = new Padding(32);
        pnlBrand.Size = new Size(352, 640);
        pnlBrand.TabIndex = 1;
        pnlBrand.Paint += (s, e) =>
        {
            if (s is Panel p)
            {
                using var pen = new Pen(Color.FromArgb(228, 228, 231), 1);
                e.Graphics.DrawLine(pen, p.Width - 1, 0, p.Width - 1, p.Height);
            }
        };

        pnlLogoBadge.BackColor = Color.Transparent;
        pnlLogoBadge.Location = new Point(32, 40);
        pnlLogoBadge.Name = "pnlLogoBadge";
        pnlLogoBadge.Size = new Size(48, 48);
        pnlLogoBadge.TabIndex = 0;
        pnlLogoBadge.Paint += PnlLogoBadge_Paint;

        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.FromArgb(24, 24, 27);
        lblBrandTitle.Location = new Point(32, 104);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.TabIndex = 1;
        lblBrandTitle.Text = "Akıllı Otopark";

        lblBrandSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        lblBrandSubtitle.ForeColor = Color.FromArgb(113, 113, 122);
        lblBrandSubtitle.Location = new Point(32, 144);
        lblBrandSubtitle.Name = "lblBrandSubtitle";
        lblBrandSubtitle.Size = new Size(288, 40);
        lblBrandSubtitle.TabIndex = 2;
        lblBrandSubtitle.Text = "Otopark ve Abonelik Yönetim Sistemi";

        pnlBrandDivider.BackColor = Color.FromArgb(228, 228, 231);
        pnlBrandDivider.Location = new Point(32, 200);
        pnlBrandDivider.Name = "pnlBrandDivider";
        pnlBrandDivider.Size = new Size(288, 1);
        pnlBrandDivider.TabIndex = 3;

        lblFeature1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature1.ForeColor = Color.FromArgb(24, 24, 27);
        lblFeature1.Location = new Point(32, 224);
        lblFeature1.Name = "lblFeature1";
        lblFeature1.Size = new Size(288, 40);
        lblFeature1.TabIndex = 4;
        lblFeature1.Text = "•  Otomatik park yeri durumu ve ücret takibi";

        lblFeature2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature2.ForeColor = Color.FromArgb(24, 24, 27);
        lblFeature2.Location = new Point(32, 272);
        lblFeature2.Name = "lblFeature2";
        lblFeature2.Size = new Size(288, 40);
        lblFeature2.TabIndex = 5;
        lblFeature2.Text = "•  Blok bazlı kapasite ve abonelik yönetimi";

        lblFeature3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature3.ForeColor = Color.FromArgb(24, 24, 27);
        lblFeature3.Location = new Point(32, 320);
        lblFeature3.Name = "lblFeature3";
        lblFeature3.Size = new Size(288, 40);
        lblFeature3.TabIndex = 6;
        lblFeature3.Text = "•  Müşteri ve yönetici rolleri için güvenli giriş";

        btnDbTest.BackColor = Color.White;
        btnDbTest.Cursor = Cursors.Hand;
        btnDbTest.FlatAppearance.BorderColor = Color.FromArgb(212, 212, 216);
        btnDbTest.FlatAppearance.BorderSize = 1;
        btnDbTest.FlatAppearance.MouseDownBackColor = Color.FromArgb(228, 228, 231);
        btnDbTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 244, 245);
        btnDbTest.FlatStyle = FlatStyle.Flat;
        btnDbTest.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular);
        btnDbTest.ForeColor = Color.FromArgb(24, 24, 27);
        btnDbTest.Location = new Point(32, 524);
        btnDbTest.Name = "btnDbTest";
        btnDbTest.Size = new Size(288, 34);
        btnDbTest.TabIndex = 7;
        btnDbTest.Text = "Veritabanı Bağlantısını Test Et";
        btnDbTest.UseVisualStyleBackColor = false;
        btnDbTest.Click += BtnDbTest_Click;

        lblDbStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblDbStatus.ForeColor = Color.FromArgb(113, 113, 122);
        lblDbStatus.Location = new Point(32, 568);
        lblDbStatus.Name = "lblDbStatus";
        lblDbStatus.Size = new Size(288, 48);
        lblDbStatus.TabIndex = 8;
        lblDbStatus.Text = "Hedef: localhost:5432 / otopark_db";

        pnlBrand.Controls.Add(pnlLogoBadge);
        pnlBrand.Controls.Add(lblBrandTitle);
        pnlBrand.Controls.Add(lblBrandSubtitle);
        pnlBrand.Controls.Add(pnlBrandDivider);
        pnlBrand.Controls.Add(lblFeature1);
        pnlBrand.Controls.Add(lblFeature2);
        pnlBrand.Controls.Add(lblFeature3);
        pnlBrand.Controls.Add(btnDbTest);
        pnlBrand.Controls.Add(lblDbStatus);

        //
        // pnlMain (Sağ Çalışma Alanı — #FAFAFA)
        //
        pnlMain.BackColor = Color.FromArgb(250, 250, 250);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(352, 0);
        pnlMain.Name = "pnlMain";
        pnlMain.Padding = new Padding(32, 24, 32, 24);
        pnlMain.Size = new Size(576, 640);
        pnlMain.TabIndex = 0;

        //
        // pnlCard (Temiz Beyaz Giriş / Kayıt Kartı — 1px #E4E4E7)
        //
        pnlCard.BackColor = Color.White;
        pnlCard.Location = new Point(32, 24);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(512, 592);
        pnlCard.TabIndex = 0;
        pnlCard.Paint += PnlCard_Paint;

        //
        // pnlTabs
        //
        pnlTabs.BackColor = Color.FromArgb(244, 244, 245);
        pnlTabs.Location = new Point(1, 1);
        pnlTabs.Name = "pnlTabs";
        pnlTabs.Size = new Size(510, 42);
        pnlTabs.TabIndex = 0;

        btnTabMusteri.BackColor = Color.White;
        btnTabMusteri.Cursor = Cursors.Hand;
        btnTabMusteri.FlatAppearance.BorderSize = 0;
        btnTabMusteri.FlatAppearance.MouseDownBackColor = Color.White;
        btnTabMusteri.FlatAppearance.MouseOverBackColor = Color.White;
        btnTabMusteri.FlatStyle = FlatStyle.Flat;
        btnTabMusteri.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular);
        btnTabMusteri.ForeColor = Color.FromArgb(24, 24, 27);
        btnTabMusteri.Location = new Point(0, 0);
        btnTabMusteri.Name = "btnTabMusteri";
        btnTabMusteri.Size = new Size(170, 40);
        btnTabMusteri.TabIndex = 0;
        btnTabMusteri.Text = "Müşteri Girişi";
        btnTabMusteri.UseVisualStyleBackColor = false;
        btnTabMusteri.Click += BtnTabMusteri_Click;

        btnTabYonetici.BackColor = Color.FromArgb(244, 244, 245);
        btnTabYonetici.Cursor = Cursors.Hand;
        btnTabYonetici.FlatAppearance.BorderSize = 0;
        btnTabYonetici.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 212, 216);
        btnTabYonetici.FlatAppearance.MouseOverBackColor = Color.FromArgb(228, 228, 231);
        btnTabYonetici.FlatStyle = FlatStyle.Flat;
        btnTabYonetici.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnTabYonetici.ForeColor = Color.FromArgb(113, 113, 122);
        btnTabYonetici.Location = new Point(170, 0);
        btnTabYonetici.Name = "btnTabYonetici";
        btnTabYonetici.Size = new Size(170, 40);
        btnTabYonetici.TabIndex = 1;
        btnTabYonetici.Text = "Yönetici Girişi";
        btnTabYonetici.UseVisualStyleBackColor = false;
        btnTabYonetici.Click += BtnTabYonetici_Click;

        btnTabKayit.BackColor = Color.FromArgb(244, 244, 245);
        btnTabKayit.Cursor = Cursors.Hand;
        btnTabKayit.FlatAppearance.BorderSize = 0;
        btnTabKayit.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 212, 216);
        btnTabKayit.FlatAppearance.MouseOverBackColor = Color.FromArgb(228, 228, 231);
        btnTabKayit.FlatStyle = FlatStyle.Flat;
        btnTabKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnTabKayit.ForeColor = Color.FromArgb(113, 113, 122);
        btnTabKayit.Location = new Point(340, 0);
        btnTabKayit.Name = "btnTabKayit";
        btnTabKayit.Size = new Size(170, 40);
        btnTabKayit.TabIndex = 2;
        btnTabKayit.Text = "Yeni Müşteri";
        btnTabKayit.UseVisualStyleBackColor = false;
        btnTabKayit.Click += BtnTabKayit_Click;

        pnlTabIndicator.BackColor = Color.FromArgb(24, 24, 27);
        pnlTabIndicator.Location = new Point(0, 40);
        pnlTabIndicator.Name = "pnlTabIndicator";
        pnlTabIndicator.Size = new Size(170, 2);
        pnlTabIndicator.TabIndex = 3;

        pnlTabs.Controls.Add(btnTabMusteri);
        pnlTabs.Controls.Add(btnTabYonetici);
        pnlTabs.Controls.Add(btnTabKayit);
        pnlTabs.Controls.Add(pnlTabIndicator);

        //
        // pnlGiris (Müşteri ve Yönetici Giriş Ekranı — 8px Grid)
        //
        pnlGiris.BackColor = Color.White;
        pnlGiris.Location = new Point(32, 64);
        pnlGiris.Name = "pnlGiris";
        pnlGiris.Size = new Size(448, 512);
        pnlGiris.TabIndex = 1;

        lblRolBadge.AutoSize = true;
        lblRolBadge.BackColor = Color.FromArgb(244, 244, 245);
        lblRolBadge.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Regular);
        lblRolBadge.ForeColor = Color.FromArgb(113, 113, 122);
        lblRolBadge.Location = new Point(0, 8);
        lblRolBadge.Name = "lblRolBadge";
        lblRolBadge.Padding = new Padding(8, 3, 8, 3);
        lblRolBadge.TabIndex = 0;
        lblRolBadge.Text = "MÜŞTERİ PORTALI";

        lblGirisBaslik.AutoSize = true;
        lblGirisBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblGirisBaslik.ForeColor = Color.FromArgb(24, 24, 27);
        lblGirisBaslik.Location = new Point(0, 40);
        lblGirisBaslik.Name = "lblGirisBaslik";
        lblGirisBaslik.TabIndex = 1;
        lblGirisBaslik.Text = "Müşteri Girişi";

        lblGirisAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblGirisAciklama.ForeColor = Color.FromArgb(113, 113, 122);
        lblGirisAciklama.Location = new Point(0, 80);
        lblGirisAciklama.Name = "lblGirisAciklama";
        lblGirisAciklama.Size = new Size(448, 48);
        lblGirisAciklama.TabIndex = 2;
        lblGirisAciklama.Text = "Araçlarınızı ve abonelik başvurularınızı takip etmek için hesabınıza giriş yapın.";

        lblGirisEposta.AutoSize = true;
        lblGirisEposta.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblGirisEposta.ForeColor = Color.FromArgb(113, 113, 122);
        lblGirisEposta.Location = new Point(0, 136);
        lblGirisEposta.Name = "lblGirisEposta";
        lblGirisEposta.TabIndex = 3;
        lblGirisEposta.Text = "E-posta Adresi";

        txtGirisEposta.BorderStyle = BorderStyle.FixedSingle;
        txtGirisEposta.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtGirisEposta.ForeColor = Color.FromArgb(24, 24, 27);
        txtGirisEposta.Location = new Point(0, 160);
        txtGirisEposta.MaxLength = 100;
        txtGirisEposta.Name = "txtGirisEposta";
        txtGirisEposta.PlaceholderText = "ornek@eposta.com";
        txtGirisEposta.Size = new Size(448, 40);
        txtGirisEposta.TabIndex = 4;

        lblGirisSifre.AutoSize = true;
        lblGirisSifre.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblGirisSifre.ForeColor = Color.FromArgb(113, 113, 122);
        lblGirisSifre.Location = new Point(0, 216);
        lblGirisSifre.Name = "lblGirisSifre";
        lblGirisSifre.TabIndex = 5;
        lblGirisSifre.Text = "Şifre";

        txtGirisSifre.BorderStyle = BorderStyle.FixedSingle;
        txtGirisSifre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtGirisSifre.ForeColor = Color.FromArgb(24, 24, 27);
        txtGirisSifre.Location = new Point(0, 240);
        txtGirisSifre.MaxLength = 100;
        txtGirisSifre.Name = "txtGirisSifre";
        txtGirisSifre.PlaceholderText = "Şifrenizi girin";
        txtGirisSifre.Size = new Size(448, 40);
        txtGirisSifre.TabIndex = 6;
        txtGirisSifre.UseSystemPasswordChar = true;

        chkGirisSifreGoster.AutoSize = true;
        chkGirisSifreGoster.Cursor = Cursors.Hand;
        chkGirisSifreGoster.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        chkGirisSifreGoster.ForeColor = Color.FromArgb(113, 113, 122);
        chkGirisSifreGoster.Location = new Point(0, 288);
        chkGirisSifreGoster.Name = "chkGirisSifreGoster";
        chkGirisSifreGoster.TabIndex = 7;
        chkGirisSifreGoster.Text = "Şifreyi göster";
        chkGirisSifreGoster.CheckedChanged += ChkGirisSifreGoster_CheckedChanged;

        lblGirisMesaj.BackColor = Color.White;
        lblGirisMesaj.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblGirisMesaj.ForeColor = Color.FromArgb(185, 28, 28);
        lblGirisMesaj.Location = new Point(0, 320);
        lblGirisMesaj.Name = "lblGirisMesaj";
        lblGirisMesaj.Padding = new Padding(8);
        lblGirisMesaj.Size = new Size(448, 48);
        lblGirisMesaj.TabIndex = 8;
        lblGirisMesaj.Text = string.Empty;
        lblGirisMesaj.TextAlign = ContentAlignment.MiddleLeft;
        lblGirisMesaj.Visible = false;

        btnGirisYap.BackColor = Color.FromArgb(24, 24, 27);
        btnGirisYap.Cursor = Cursors.Hand;
        btnGirisYap.FlatAppearance.BorderSize = 0;
        btnGirisYap.FlatAppearance.MouseDownBackColor = Color.FromArgb(63, 63, 70);
        btnGirisYap.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 39, 42);
        btnGirisYap.FlatStyle = FlatStyle.Flat;
        btnGirisYap.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular);
        btnGirisYap.ForeColor = Color.White;
        btnGirisYap.Location = new Point(0, 384);
        btnGirisYap.Name = "btnGirisYap";
        btnGirisYap.Size = new Size(448, 34);
        btnGirisYap.TabIndex = 9;
        btnGirisYap.Text = "Müşteri Olarak Giriş Yap";
        btnGirisYap.UseVisualStyleBackColor = false;
        btnGirisYap.Click += BtnGirisYap_Click;

        lnkYeniKayit.ActiveLinkColor = Color.FromArgb(113, 113, 122);
        lnkYeniKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lnkYeniKayit.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkYeniKayit.LinkColor = Color.FromArgb(24, 24, 27);
        lnkYeniKayit.Location = new Point(0, 448);
        lnkYeniKayit.Name = "lnkYeniKayit";
        lnkYeniKayit.Size = new Size(448, 24);
        lnkYeniKayit.TabIndex = 10;
        lnkYeniKayit.Text = "Hesabınız yok mu? Yeni müşteri kaydı oluşturun";
        lnkYeniKayit.TextAlign = ContentAlignment.MiddleCenter;
        lnkYeniKayit.VisitedLinkColor = Color.FromArgb(24, 24, 27);
        lnkYeniKayit.LinkClicked += LnkYeniKayit_LinkClicked;

        pnlGiris.Controls.Add(lblRolBadge);
        pnlGiris.Controls.Add(lblGirisBaslik);
        pnlGiris.Controls.Add(lblGirisAciklama);
        pnlGiris.Controls.Add(lblGirisEposta);
        pnlGiris.Controls.Add(txtGirisEposta);
        pnlGiris.Controls.Add(lblGirisSifre);
        pnlGiris.Controls.Add(txtGirisSifre);
        pnlGiris.Controls.Add(chkGirisSifreGoster);
        pnlGiris.Controls.Add(lblGirisMesaj);
        pnlGiris.Controls.Add(btnGirisYap);
        pnlGiris.Controls.Add(lnkYeniKayit);

        //
        // pnlKayit (Yeni Müşteri Kaydı Ekranı — 8px Grid)
        //
        pnlKayit.BackColor = Color.White;
        pnlKayit.Location = new Point(32, 64);
        pnlKayit.Name = "pnlKayit";
        pnlKayit.Size = new Size(448, 512);
        pnlKayit.TabIndex = 2;
        pnlKayit.Visible = false;

        lblKayitBaslik.AutoSize = true;
        lblKayitBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblKayitBaslik.ForeColor = Color.FromArgb(24, 24, 27);
        lblKayitBaslik.Location = new Point(0, 0);
        lblKayitBaslik.Name = "lblKayitBaslik";
        lblKayitBaslik.TabIndex = 0;
        lblKayitBaslik.Text = "Yeni Müşteri Kaydı";

        lblKayitAciklama.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblKayitAciklama.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitAciklama.Location = new Point(0, 32);
        lblKayitAciklama.Name = "lblKayitAciklama";
        lblKayitAciklama.Size = new Size(448, 24);
        lblKayitAciklama.TabIndex = 1;
        lblKayitAciklama.Text = "Bilgilerinizi doldurarak hızlıca müşteri hesabı oluşturun.";

        lblKayitAd.AutoSize = true;
        lblKayitAd.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitAd.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitAd.Location = new Point(0, 64);
        lblKayitAd.Name = "lblKayitAd";
        lblKayitAd.TabIndex = 2;
        lblKayitAd.Text = "Ad *";

        txtKayitAd.BorderStyle = BorderStyle.FixedSingle;
        txtKayitAd.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitAd.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitAd.Location = new Point(0, 88);
        txtKayitAd.MaxLength = 50;
        txtKayitAd.Name = "txtKayitAd";
        txtKayitAd.PlaceholderText = "Adınız";
        txtKayitAd.Size = new Size(216, 36);
        txtKayitAd.TabIndex = 3;

        lblKayitSoyad.AutoSize = true;
        lblKayitSoyad.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitSoyad.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitSoyad.Location = new Point(232, 64);
        lblKayitSoyad.Name = "lblKayitSoyad";
        lblKayitSoyad.TabIndex = 4;
        lblKayitSoyad.Text = "Soyad *";

        txtKayitSoyad.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSoyad.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSoyad.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitSoyad.Location = new Point(232, 88);
        txtKayitSoyad.MaxLength = 50;
        txtKayitSoyad.Name = "txtKayitSoyad";
        txtKayitSoyad.PlaceholderText = "Soyadınız";
        txtKayitSoyad.Size = new Size(216, 36);
        txtKayitSoyad.TabIndex = 5;

        lblKayitEposta.AutoSize = true;
        lblKayitEposta.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitEposta.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitEposta.Location = new Point(0, 136);
        lblKayitEposta.Name = "lblKayitEposta";
        lblKayitEposta.TabIndex = 6;
        lblKayitEposta.Text = "E-posta Adresi *";

        txtKayitEposta.BorderStyle = BorderStyle.FixedSingle;
        txtKayitEposta.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitEposta.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitEposta.Location = new Point(0, 160);
        txtKayitEposta.MaxLength = 100;
        txtKayitEposta.Name = "txtKayitEposta";
        txtKayitEposta.PlaceholderText = "ornek@eposta.com";
        txtKayitEposta.Size = new Size(448, 36);
        txtKayitEposta.TabIndex = 7;

        lblKayitTelefon.AutoSize = true;
        lblKayitTelefon.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitTelefon.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitTelefon.Location = new Point(0, 208);
        lblKayitTelefon.Name = "lblKayitTelefon";
        lblKayitTelefon.TabIndex = 8;
        lblKayitTelefon.Text = "Telefon (İsteğe bağlı)";

        txtKayitTelefon.BorderStyle = BorderStyle.FixedSingle;
        txtKayitTelefon.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitTelefon.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitTelefon.Location = new Point(0, 232);
        txtKayitTelefon.MaxLength = 15;
        txtKayitTelefon.Name = "txtKayitTelefon";
        txtKayitTelefon.PlaceholderText = "05XXXXXXXXX";
        txtKayitTelefon.Size = new Size(448, 36);
        txtKayitTelefon.TabIndex = 9;

        lblKayitSifre.AutoSize = true;
        lblKayitSifre.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitSifre.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitSifre.Location = new Point(0, 280);
        lblKayitSifre.Name = "lblKayitSifre";
        lblKayitSifre.TabIndex = 10;
        lblKayitSifre.Text = "Şifre *";

        txtKayitSifre.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSifre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSifre.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitSifre.Location = new Point(0, 304);
        txtKayitSifre.MaxLength = 100;
        txtKayitSifre.Name = "txtKayitSifre";
        txtKayitSifre.PlaceholderText = "En az 6 karakter";
        txtKayitSifre.Size = new Size(216, 36);
        txtKayitSifre.TabIndex = 11;
        txtKayitSifre.UseSystemPasswordChar = true;

        lblKayitSifreTekrar.AutoSize = true;
        lblKayitSifreTekrar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        lblKayitSifreTekrar.ForeColor = Color.FromArgb(113, 113, 122);
        lblKayitSifreTekrar.Location = new Point(232, 280);
        lblKayitSifreTekrar.Name = "lblKayitSifreTekrar";
        lblKayitSifreTekrar.TabIndex = 12;
        lblKayitSifreTekrar.Text = "Şifre Tekrar *";

        txtKayitSifreTekrar.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSifreTekrar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSifreTekrar.ForeColor = Color.FromArgb(24, 24, 27);
        txtKayitSifreTekrar.Location = new Point(232, 304);
        txtKayitSifreTekrar.MaxLength = 100;
        txtKayitSifreTekrar.Name = "txtKayitSifreTekrar";
        txtKayitSifreTekrar.PlaceholderText = "Şifreyi tekrarlayın";
        txtKayitSifreTekrar.Size = new Size(216, 36);
        txtKayitSifreTekrar.TabIndex = 13;
        txtKayitSifreTekrar.UseSystemPasswordChar = true;

        chkKayitSifreGoster.AutoSize = true;
        chkKayitSifreGoster.Cursor = Cursors.Hand;
        chkKayitSifreGoster.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        chkKayitSifreGoster.ForeColor = Color.FromArgb(113, 113, 122);
        chkKayitSifreGoster.Location = new Point(0, 352);
        chkKayitSifreGoster.Name = "chkKayitSifreGoster";
        chkKayitSifreGoster.TabIndex = 14;
        chkKayitSifreGoster.Text = "Şifreleri göster";
        chkKayitSifreGoster.CheckedChanged += ChkKayitSifreGoster_CheckedChanged;

        lblKayitMesaj.BackColor = Color.White;
        lblKayitMesaj.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblKayitMesaj.ForeColor = Color.FromArgb(185, 28, 28);
        lblKayitMesaj.Location = new Point(0, 384);
        lblKayitMesaj.Name = "lblKayitMesaj";
        lblKayitMesaj.Padding = new Padding(8);
        lblKayitMesaj.Size = new Size(448, 40);
        lblKayitMesaj.TabIndex = 15;
        lblKayitMesaj.Text = string.Empty;
        lblKayitMesaj.TextAlign = ContentAlignment.MiddleLeft;
        lblKayitMesaj.Visible = false;

        btnKayitOl.BackColor = Color.FromArgb(24, 24, 27);
        btnKayitOl.Cursor = Cursors.Hand;
        btnKayitOl.FlatAppearance.BorderSize = 0;
        btnKayitOl.FlatAppearance.MouseDownBackColor = Color.FromArgb(63, 63, 70);
        btnKayitOl.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 39, 42);
        btnKayitOl.FlatStyle = FlatStyle.Flat;
        btnKayitOl.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Regular);
        btnKayitOl.ForeColor = Color.White;
        btnKayitOl.Location = new Point(0, 432);
        btnKayitOl.Name = "btnKayitOl";
        btnKayitOl.Size = new Size(448, 34);
        btnKayitOl.TabIndex = 16;
        btnKayitOl.Text = "Müşteri Kaydını Tamamla";
        btnKayitOl.UseVisualStyleBackColor = false;
        btnKayitOl.Click += BtnKayitOl_Click;

        lnkGiriseDon.ActiveLinkColor = Color.FromArgb(113, 113, 122);
        lnkGiriseDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lnkGiriseDon.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkGiriseDon.LinkColor = Color.FromArgb(24, 24, 27);
        lnkGiriseDon.Location = new Point(0, 480);
        lnkGiriseDon.Name = "lnkGiriseDon";
        lnkGiriseDon.Size = new Size(448, 24);
        lnkGiriseDon.TabIndex = 17;
        lnkGiriseDon.Text = "Zaten hesabınız var mı? Müşteri girişine dön";
        lnkGiriseDon.TextAlign = ContentAlignment.MiddleCenter;
        lnkGiriseDon.VisitedLinkColor = Color.FromArgb(24, 24, 27);
        lnkGiriseDon.LinkClicked += LnkGiriseDon_LinkClicked;

        pnlKayit.Controls.Add(lblKayitBaslik);
        pnlKayit.Controls.Add(lblKayitAciklama);
        pnlKayit.Controls.Add(lblKayitAd);
        pnlKayit.Controls.Add(txtKayitAd);
        pnlKayit.Controls.Add(lblKayitSoyad);
        pnlKayit.Controls.Add(txtKayitSoyad);
        pnlKayit.Controls.Add(lblKayitEposta);
        pnlKayit.Controls.Add(txtKayitEposta);
        pnlKayit.Controls.Add(lblKayitTelefon);
        pnlKayit.Controls.Add(txtKayitTelefon);
        pnlKayit.Controls.Add(lblKayitSifre);
        pnlKayit.Controls.Add(txtKayitSifre);
        pnlKayit.Controls.Add(lblKayitSifreTekrar);
        pnlKayit.Controls.Add(txtKayitSifreTekrar);
        pnlKayit.Controls.Add(chkKayitSifreGoster);
        pnlKayit.Controls.Add(lblKayitMesaj);
        pnlKayit.Controls.Add(btnKayitOl);
        pnlKayit.Controls.Add(lnkGiriseDon);

        pnlCard.Controls.Add(pnlTabs);
        pnlCard.Controls.Add(pnlGiris);
        pnlCard.Controls.Add(pnlKayit);

        pnlMain.Controls.Add(pnlCard);

        //
        // GirisForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 250, 250);
        ClientSize = new Size(928, 640);
        Controls.Add(pnlMain);
        Controls.Add(pnlBrand);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "GirisForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Akıllı Otopark ve Abonelik Yönetim Sistemi — Giriş";

        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlCard.ResumeLayout(false);
        pnlTabs.ResumeLayout(false);
        pnlGiris.ResumeLayout(false);
        pnlGiris.PerformLayout();
        pnlKayit.ResumeLayout(false);
        pnlKayit.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}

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
        // pnlBrand (Sol Tanıtım Alanı)
        //
        pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
        pnlBrand.Dock = DockStyle.Left;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Size = new Size(350, 620);

        pnlLogoBadge.BackColor = Color.Transparent;
        pnlLogoBadge.Location = new Point(36, 44);
        pnlLogoBadge.Name = "pnlLogoBadge";
        pnlLogoBadge.Size = new Size(56, 56);
        pnlLogoBadge.Paint += PnlLogoBadge_Paint;

        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(34, 118);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Text = "AKILLI OTOPARK";

        lblBrandSubtitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        lblBrandSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
        lblBrandSubtitle.Location = new Point(36, 160);
        lblBrandSubtitle.Name = "lblBrandSubtitle";
        lblBrandSubtitle.Size = new Size(278, 46);
        lblBrandSubtitle.Text = "Otopark ve Abonelik Yönetim Sistemi";

        pnlBrandDivider.BackColor = Color.FromArgb(51, 65, 85);
        pnlBrandDivider.Location = new Point(36, 224);
        pnlBrandDivider.Name = "pnlBrandDivider";
        pnlBrandDivider.Size = new Size(278, 1);

        lblFeature1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature1.ForeColor = Color.FromArgb(203, 213, 225);
        lblFeature1.Location = new Point(36, 250);
        lblFeature1.Name = "lblFeature1";
        lblFeature1.Size = new Size(280, 38);
        lblFeature1.Text = "●  Otomatik park yeri durumu ve ücret takibi";

        lblFeature2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature2.ForeColor = Color.FromArgb(203, 213, 225);
        lblFeature2.Location = new Point(36, 296);
        lblFeature2.Name = "lblFeature2";
        lblFeature2.Size = new Size(280, 38);
        lblFeature2.Text = "●  Blok bazlı kapasite ve abonelik yönetimi";

        lblFeature3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblFeature3.ForeColor = Color.FromArgb(203, 213, 225);
        lblFeature3.Location = new Point(36, 342);
        lblFeature3.Name = "lblFeature3";
        lblFeature3.Size = new Size(280, 38);
        lblFeature3.Text = "●  Müşteri ve yönetici rolleri için güvenli giriş";

        btnDbTest.BackColor = Color.FromArgb(30, 41, 59);
        btnDbTest.Cursor = Cursors.Hand;
        btnDbTest.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
        btnDbTest.FlatAppearance.BorderSize = 1;
        btnDbTest.FlatStyle = FlatStyle.Flat;
        btnDbTest.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        btnDbTest.ForeColor = Color.FromArgb(226, 232, 240);
        btnDbTest.Location = new Point(36, 514);
        btnDbTest.Name = "btnDbTest";
        btnDbTest.Size = new Size(278, 36);
        btnDbTest.Text = "Veritabanı Bağlantısını Test Et";
        btnDbTest.UseVisualStyleBackColor = false;
        btnDbTest.Click += BtnDbTest_Click;

        lblDbStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        lblDbStatus.ForeColor = Color.FromArgb(148, 163, 184);
        lblDbStatus.Location = new Point(36, 558);
        lblDbStatus.Name = "lblDbStatus";
        lblDbStatus.Size = new Size(278, 42);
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
        // pnlMain (Sağ Çalışma Alanı)
        //
        pnlMain.BackColor = Color.FromArgb(241, 245, 249);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(350, 0);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(570, 620);

        //
        // pnlCard
        //
        pnlCard.BackColor = Color.White;
        pnlCard.Location = new Point(35, 30);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(500, 560);
        pnlCard.Paint += PnlCard_Paint;

        //
        // pnlTabs
        //
        pnlTabs.BackColor = Color.FromArgb(248, 250, 252);
        pnlTabs.Location = new Point(1, 1);
        pnlTabs.Name = "pnlTabs";
        pnlTabs.Size = new Size(498, 52);

        btnTabMusteri.BackColor = Color.White;
        btnTabMusteri.Cursor = Cursors.Hand;
        btnTabMusteri.FlatAppearance.BorderSize = 0;
        btnTabMusteri.FlatStyle = FlatStyle.Flat;
        btnTabMusteri.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        btnTabMusteri.ForeColor = Color.FromArgb(37, 99, 235);
        btnTabMusteri.Location = new Point(0, 0);
        btnTabMusteri.Name = "btnTabMusteri";
        btnTabMusteri.Size = new Size(166, 49);
        btnTabMusteri.Text = "Müşteri Girişi";
        btnTabMusteri.UseVisualStyleBackColor = false;
        btnTabMusteri.Click += BtnTabMusteri_Click;

        btnTabYonetici.BackColor = Color.FromArgb(248, 250, 252);
        btnTabYonetici.Cursor = Cursors.Hand;
        btnTabYonetici.FlatAppearance.BorderSize = 0;
        btnTabYonetici.FlatStyle = FlatStyle.Flat;
        btnTabYonetici.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnTabYonetici.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabYonetici.Location = new Point(166, 0);
        btnTabYonetici.Name = "btnTabYonetici";
        btnTabYonetici.Size = new Size(166, 49);
        btnTabYonetici.Text = "Yönetici Girişi";
        btnTabYonetici.UseVisualStyleBackColor = false;
        btnTabYonetici.Click += BtnTabYonetici_Click;

        btnTabKayit.BackColor = Color.FromArgb(248, 250, 252);
        btnTabKayit.Cursor = Cursors.Hand;
        btnTabKayit.FlatAppearance.BorderSize = 0;
        btnTabKayit.FlatStyle = FlatStyle.Flat;
        btnTabKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnTabKayit.ForeColor = Color.FromArgb(100, 116, 139);
        btnTabKayit.Location = new Point(332, 0);
        btnTabKayit.Name = "btnTabKayit";
        btnTabKayit.Size = new Size(166, 49);
        btnTabKayit.Text = "Yeni Müşteri";
        btnTabKayit.UseVisualStyleBackColor = false;
        btnTabKayit.Click += BtnTabKayit_Click;

        pnlTabIndicator.BackColor = Color.FromArgb(37, 99, 235);
        pnlTabIndicator.Location = new Point(0, 49);
        pnlTabIndicator.Name = "pnlTabIndicator";
        pnlTabIndicator.Size = new Size(166, 3);

        pnlTabs.Controls.Add(btnTabMusteri);
        pnlTabs.Controls.Add(btnTabYonetici);
        pnlTabs.Controls.Add(btnTabKayit);
        pnlTabs.Controls.Add(pnlTabIndicator);

        //
        // pnlGiris (Müşteri ve Yönetici Giriş Ekranı)
        //
        pnlGiris.BackColor = Color.White;
        pnlGiris.Location = new Point(32, 74);
        pnlGiris.Name = "pnlGiris";
        pnlGiris.Size = new Size(436, 464);

        lblRolBadge.AutoSize = true;
        lblRolBadge.BackColor = Color.FromArgb(219, 234, 254);
        lblRolBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        lblRolBadge.ForeColor = Color.FromArgb(29, 78, 216);
        lblRolBadge.Location = new Point(0, 8);
        lblRolBadge.Name = "lblRolBadge";
        lblRolBadge.Padding = new Padding(8, 4, 8, 4);
        lblRolBadge.Text = "MÜŞTERİ PORTALI";

        lblGirisBaslik.AutoSize = true;
        lblGirisBaslik.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblGirisBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblGirisBaslik.Location = new Point(-2, 42);
        lblGirisBaslik.Name = "lblGirisBaslik";
        lblGirisBaslik.Text = "Müşteri Girişi";

        lblGirisAciklama.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblGirisAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblGirisAciklama.Location = new Point(0, 78);
        lblGirisAciklama.Name = "lblGirisAciklama";
        lblGirisAciklama.Size = new Size(436, 40);
        lblGirisAciklama.Text = "Araçlarınızı ve abonelik başvurularınızı takip etmek için hesabınıza giriş yapın.";

        lblGirisEposta.AutoSize = true;
        lblGirisEposta.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblGirisEposta.ForeColor = Color.FromArgb(51, 65, 85);
        lblGirisEposta.Location = new Point(0, 132);
        lblGirisEposta.Name = "lblGirisEposta";
        lblGirisEposta.Text = "E-posta Adresi";

        txtGirisEposta.BorderStyle = BorderStyle.FixedSingle;
        txtGirisEposta.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtGirisEposta.Location = new Point(0, 158);
        txtGirisEposta.MaxLength = 100;
        txtGirisEposta.Name = "txtGirisEposta";
        txtGirisEposta.PlaceholderText = "ornek@eposta.com";
        txtGirisEposta.Size = new Size(436, 30);

        lblGirisSifre.AutoSize = true;
        lblGirisSifre.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblGirisSifre.ForeColor = Color.FromArgb(51, 65, 85);
        lblGirisSifre.Location = new Point(0, 206);
        lblGirisSifre.Name = "lblGirisSifre";
        lblGirisSifre.Text = "Şifre";

        txtGirisSifre.BorderStyle = BorderStyle.FixedSingle;
        txtGirisSifre.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        txtGirisSifre.Location = new Point(0, 232);
        txtGirisSifre.MaxLength = 100;
        txtGirisSifre.Name = "txtGirisSifre";
        txtGirisSifre.PlaceholderText = "Şifrenizi girin";
        txtGirisSifre.Size = new Size(436, 30);
        txtGirisSifre.UseSystemPasswordChar = true;

        chkGirisSifreGoster.AutoSize = true;
        chkGirisSifreGoster.Cursor = Cursors.Hand;
        chkGirisSifreGoster.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        chkGirisSifreGoster.ForeColor = Color.FromArgb(71, 85, 105);
        chkGirisSifreGoster.Location = new Point(0, 272);
        chkGirisSifreGoster.Name = "chkGirisSifreGoster";
        chkGirisSifreGoster.Text = "Şifreyi göster";
        chkGirisSifreGoster.CheckedChanged += ChkGirisSifreGoster_CheckedChanged;

        lblGirisMesaj.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblGirisMesaj.ForeColor = Color.FromArgb(220, 38, 38);
        lblGirisMesaj.Location = new Point(0, 304);
        lblGirisMesaj.Name = "lblGirisMesaj";
        lblGirisMesaj.Size = new Size(436, 44);
        lblGirisMesaj.Text = string.Empty;

        btnGirisYap.BackColor = Color.FromArgb(37, 99, 235);
        btnGirisYap.Cursor = Cursors.Hand;
        btnGirisYap.FlatAppearance.BorderSize = 0;
        btnGirisYap.FlatStyle = FlatStyle.Flat;
        btnGirisYap.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnGirisYap.ForeColor = Color.White;
        btnGirisYap.Location = new Point(0, 358);
        btnGirisYap.Name = "btnGirisYap";
        btnGirisYap.Size = new Size(436, 44);
        btnGirisYap.Text = "Müşteri Olarak Giriş Yap";
        btnGirisYap.UseVisualStyleBackColor = false;
        btnGirisYap.Click += BtnGirisYap_Click;

        lnkYeniKayit.ActiveLinkColor = Color.FromArgb(29, 78, 216);
        lnkYeniKayit.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lnkYeniKayit.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkYeniKayit.LinkColor = Color.FromArgb(37, 99, 235);
        lnkYeniKayit.Location = new Point(0, 418);
        lnkYeniKayit.Name = "lnkYeniKayit";
        lnkYeniKayit.Size = new Size(436, 26);
        lnkYeniKayit.Text = "Hesabınız yok mu? Yeni müşteri kaydı oluşturun";
        lnkYeniKayit.TextAlign = ContentAlignment.MiddleCenter;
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
        // pnlKayit (Yeni Müşteri Kaydı Ekranı)
        //
        pnlKayit.BackColor = Color.White;
        pnlKayit.Location = new Point(32, 68);
        pnlKayit.Name = "pnlKayit";
        pnlKayit.Size = new Size(436, 474);
        pnlKayit.Visible = false;

        lblKayitBaslik.AutoSize = true;
        lblKayitBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblKayitBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblKayitBaslik.Location = new Point(-2, 4);
        lblKayitBaslik.Name = "lblKayitBaslik";
        lblKayitBaslik.Text = "Yeni Müşteri Kaydı";

        lblKayitAciklama.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblKayitAciklama.ForeColor = Color.FromArgb(100, 116, 139);
        lblKayitAciklama.Location = new Point(0, 36);
        lblKayitAciklama.Name = "lblKayitAciklama";
        lblKayitAciklama.Size = new Size(436, 24);
        lblKayitAciklama.Text = "Bilgilerinizi doldurarak hızlıca müşteri hesabı oluşturun.";

        lblKayitAd.AutoSize = true;
        lblKayitAd.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitAd.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitAd.Location = new Point(0, 72);
        lblKayitAd.Name = "lblKayitAd";
        lblKayitAd.Text = "Ad *";

        txtKayitAd.BorderStyle = BorderStyle.FixedSingle;
        txtKayitAd.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitAd.Location = new Point(0, 94);
        txtKayitAd.MaxLength = 50;
        txtKayitAd.Name = "txtKayitAd";
        txtKayitAd.PlaceholderText = "Adınız";
        txtKayitAd.Size = new Size(210, 29);

        lblKayitSoyad.AutoSize = true;
        lblKayitSoyad.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitSoyad.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitSoyad.Location = new Point(226, 72);
        lblKayitSoyad.Name = "lblKayitSoyad";
        lblKayitSoyad.Text = "Soyad *";

        txtKayitSoyad.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSoyad.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSoyad.Location = new Point(226, 94);
        txtKayitSoyad.MaxLength = 50;
        txtKayitSoyad.Name = "txtKayitSoyad";
        txtKayitSoyad.PlaceholderText = "Soyadınız";
        txtKayitSoyad.Size = new Size(210, 29);

        lblKayitEposta.AutoSize = true;
        lblKayitEposta.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitEposta.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitEposta.Location = new Point(0, 134);
        lblKayitEposta.Name = "lblKayitEposta";
        lblKayitEposta.Text = "E-posta Adresi *";

        txtKayitEposta.BorderStyle = BorderStyle.FixedSingle;
        txtKayitEposta.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitEposta.Location = new Point(0, 156);
        txtKayitEposta.MaxLength = 100;
        txtKayitEposta.Name = "txtKayitEposta";
        txtKayitEposta.PlaceholderText = "ornek@eposta.com";
        txtKayitEposta.Size = new Size(436, 29);

        lblKayitTelefon.AutoSize = true;
        lblKayitTelefon.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitTelefon.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitTelefon.Location = new Point(0, 196);
        lblKayitTelefon.Name = "lblKayitTelefon";
        lblKayitTelefon.Text = "Telefon (İsteğe bağlı)";

        txtKayitTelefon.BorderStyle = BorderStyle.FixedSingle;
        txtKayitTelefon.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitTelefon.Location = new Point(0, 218);
        txtKayitTelefon.MaxLength = 15;
        txtKayitTelefon.Name = "txtKayitTelefon";
        txtKayitTelefon.PlaceholderText = "05XXXXXXXXX";
        txtKayitTelefon.Size = new Size(436, 29);

        lblKayitSifre.AutoSize = true;
        lblKayitSifre.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitSifre.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitSifre.Location = new Point(0, 258);
        lblKayitSifre.Name = "lblKayitSifre";
        lblKayitSifre.Text = "Şifre *";

        txtKayitSifre.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSifre.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSifre.Location = new Point(0, 280);
        txtKayitSifre.MaxLength = 100;
        txtKayitSifre.Name = "txtKayitSifre";
        txtKayitSifre.PlaceholderText = "En az 6 karakter";
        txtKayitSifre.Size = new Size(210, 29);
        txtKayitSifre.UseSystemPasswordChar = true;

        lblKayitSifreTekrar.AutoSize = true;
        lblKayitSifreTekrar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        lblKayitSifreTekrar.ForeColor = Color.FromArgb(51, 65, 85);
        lblKayitSifreTekrar.Location = new Point(226, 258);
        lblKayitSifreTekrar.Name = "lblKayitSifreTekrar";
        lblKayitSifreTekrar.Text = "Şifre Tekrar *";

        txtKayitSifreTekrar.BorderStyle = BorderStyle.FixedSingle;
        txtKayitSifreTekrar.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        txtKayitSifreTekrar.Location = new Point(226, 280);
        txtKayitSifreTekrar.MaxLength = 100;
        txtKayitSifreTekrar.Name = "txtKayitSifreTekrar";
        txtKayitSifreTekrar.PlaceholderText = "Şifreyi tekrarlayın";
        txtKayitSifreTekrar.Size = new Size(210, 29);
        txtKayitSifreTekrar.UseSystemPasswordChar = true;

        chkKayitSifreGoster.AutoSize = true;
        chkKayitSifreGoster.Cursor = Cursors.Hand;
        chkKayitSifreGoster.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        chkKayitSifreGoster.ForeColor = Color.FromArgb(71, 85, 105);
        chkKayitSifreGoster.Location = new Point(0, 316);
        chkKayitSifreGoster.Name = "chkKayitSifreGoster";
        chkKayitSifreGoster.Text = "Şifreleri göster";
        chkKayitSifreGoster.CheckedChanged += ChkKayitSifreGoster_CheckedChanged;

        lblKayitMesaj.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblKayitMesaj.ForeColor = Color.FromArgb(220, 38, 38);
        lblKayitMesaj.Location = new Point(0, 344);
        lblKayitMesaj.Name = "lblKayitMesaj";
        lblKayitMesaj.Size = new Size(436, 40);
        lblKayitMesaj.Text = string.Empty;

        btnKayitOl.BackColor = Color.FromArgb(5, 150, 105);
        btnKayitOl.Cursor = Cursors.Hand;
        btnKayitOl.FlatAppearance.BorderSize = 0;
        btnKayitOl.FlatStyle = FlatStyle.Flat;
        btnKayitOl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnKayitOl.ForeColor = Color.White;
        btnKayitOl.Location = new Point(0, 392);
        btnKayitOl.Name = "btnKayitOl";
        btnKayitOl.Size = new Size(436, 42);
        btnKayitOl.Text = "Müşteri Kaydını Tamamla";
        btnKayitOl.UseVisualStyleBackColor = false;
        btnKayitOl.Click += BtnKayitOl_Click;

        lnkGiriseDon.ActiveLinkColor = Color.FromArgb(29, 78, 216);
        lnkGiriseDon.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lnkGiriseDon.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkGiriseDon.LinkColor = Color.FromArgb(37, 99, 235);
        lnkGiriseDon.Location = new Point(0, 444);
        lnkGiriseDon.Name = "lnkGiriseDon";
        lnkGiriseDon.Size = new Size(436, 24);
        lnkGiriseDon.Text = "Zaten hesabınız var mı? Müşteri girişine dön";
        lnkGiriseDon.TextAlign = ContentAlignment.MiddleCenter;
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
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(920, 620);
        Controls.Add(pnlMain);
        Controls.Add(pnlBrand);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular);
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

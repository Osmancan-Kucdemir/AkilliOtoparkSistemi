using System.Data;
using System.Drawing.Drawing2D;
using System.Net.Mail;
using Npgsql;

namespace AkilliOtoparkSistemi;

public partial class GirisForm : Form
{
    private enum AktifSekme
    {
        MusteriGirisi,
        YoneticiGirisi,
        YeniKayit
    }

    private static readonly Color ColorMusteriAccent = Color.FromArgb(37, 99, 235);
    private static readonly Color ColorYoneticiAccent = Color.FromArgb(15, 118, 110);
    private static readonly Color ColorKayitAccent = Color.FromArgb(5, 150, 105);
    private static readonly Color ColorTabInactiveBg = Color.FromArgb(248, 250, 252);
    private static readonly Color ColorTabInactiveFg = Color.FromArgb(100, 116, 139);
    private static readonly Color ColorError = Color.FromArgb(220, 38, 38);
    private static readonly Color ColorSuccess = Color.FromArgb(5, 150, 105);

    private AktifSekme _aktifSekme = AktifSekme.MusteriGirisi;

    public GirisForm()
    {
        InitializeComponent();
        SekmeDegistir(AktifSekme.MusteriGirisi);
    }

    private void SekmeDegistir(AktifSekme yeniSekme)
    {
        _aktifSekme = yeniSekme;
        lblGirisMesaj.Text = string.Empty;
        lblKayitMesaj.Text = string.Empty;

        ResetTabButton(btnTabMusteri);
        ResetTabButton(btnTabYonetici);
        ResetTabButton(btnTabKayit);

        switch (yeniSekme)
        {
            case AktifSekme.MusteriGirisi:
                SetActiveTabButton(btnTabMusteri, ColorMusteriAccent, 0);
                pnlKayit.Visible = false;
                pnlGiris.Visible = true;

                lblRolBadge.Text = "MÜŞTERİ PORTALI";
                lblRolBadge.BackColor = Color.FromArgb(219, 234, 254);
                lblRolBadge.ForeColor = Color.FromArgb(29, 78, 216);

                lblGirisBaslik.Text = "Müşteri Girişi";
                lblGirisAciklama.Text = "Araçlarınızı ve abonelik başvurularınızı takip etmek için hesabınıza giriş yapın.";
                btnGirisYap.Text = "Müşteri Olarak Giriş Yap";
                btnGirisYap.BackColor = ColorMusteriAccent;
                lnkYeniKayit.Visible = true;

                AcceptButton = btnGirisYap;
                txtGirisEposta.Focus();
                break;

            case AktifSekme.YoneticiGirisi:
                SetActiveTabButton(btnTabYonetici, ColorYoneticiAccent, btnTabMusteri.Width);
                pnlKayit.Visible = false;
                pnlGiris.Visible = true;

                lblRolBadge.Text = "YÖNETİCİ PANELİ";
                lblRolBadge.BackColor = Color.FromArgb(204, 251, 241);
                lblRolBadge.ForeColor = Color.FromArgb(15, 118, 110);

                lblGirisBaslik.Text = "Otopark Yöneticisi Girişi";
                lblGirisAciklama.Text = "Araç giriş-çıkış, blok yönetimi, abonelik onayları ve raporlar için giriş yapın.";
                btnGirisYap.Text = "Yönetici Olarak Giriş Yap";
                btnGirisYap.BackColor = ColorYoneticiAccent;
                lnkYeniKayit.Visible = false;

                AcceptButton = btnGirisYap;
                txtGirisEposta.Focus();
                break;

            case AktifSekme.YeniKayit:
                SetActiveTabButton(btnTabKayit, ColorKayitAccent, btnTabMusteri.Width + btnTabYonetici.Width);
                pnlGiris.Visible = false;
                pnlKayit.Visible = true;

                AcceptButton = btnKayitOl;
                txtKayitAd.Focus();
                break;
        }
    }

    private static void ResetTabButton(Button btn)
    {
        btn.BackColor = ColorTabInactiveBg;
        btn.ForeColor = ColorTabInactiveFg;
        btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
    }

    private void SetActiveTabButton(Button btn, Color accentColor, int indicatorLeft)
    {
        btn.BackColor = Color.White;
        btn.ForeColor = accentColor;
        btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        pnlTabIndicator.BackColor = accentColor;
        pnlTabIndicator.Location = new Point(indicatorLeft, pnlTabs.Height - pnlTabIndicator.Height);
        pnlTabIndicator.Width = btn.Width;
    }

    private void BtnTabMusteri_Click(object? sender, EventArgs e) => SekmeDegistir(AktifSekme.MusteriGirisi);

    private void BtnTabYonetici_Click(object? sender, EventArgs e) => SekmeDegistir(AktifSekme.YoneticiGirisi);

    private void BtnTabKayit_Click(object? sender, EventArgs e) => SekmeDegistir(AktifSekme.YeniKayit);

    private void LnkYeniKayit_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => SekmeDegistir(AktifSekme.YeniKayit);

    private void LnkGiriseDon_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => SekmeDegistir(AktifSekme.MusteriGirisi);

    private void ChkGirisSifreGoster_CheckedChanged(object? sender, EventArgs e)
    {
        txtGirisSifre.UseSystemPasswordChar = !chkGirisSifreGoster.Checked;
    }

    private void ChkKayitSifreGoster_CheckedChanged(object? sender, EventArgs e)
    {
        bool gizle = !chkKayitSifreGoster.Checked;
        txtKayitSifre.UseSystemPasswordChar = gizle;
        txtKayitSifreTekrar.UseSystemPasswordChar = gizle;
    }

    private void BtnGirisYap_Click(object? sender, EventArgs e)
    {
        string eposta = txtGirisEposta.Text.Trim().ToLowerInvariant();
        string sifre = txtGirisSifre.Text;

        if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(sifre))
        {
            GirisMesajGoster("Lütfen e-posta adresinizi ve şifrenizi girin.", hataMi: true);
            return;
        }

        if (!EpostaGecerliMi(eposta))
        {
            GirisMesajGoster("Lütfen geçerli bir e-posta adresi girin.", hataMi: true);
            return;
        }

        bool yoneticiGirisi = _aktifSekme == AktifSekme.YoneticiGirisi;

        try
        {
            Cursor = Cursors.WaitCursor;
            btnGirisYap.Enabled = false;

            OturumKullanici? kullanici = yoneticiGirisi
                ? YoneticiDogrula(eposta, sifre)
                : MusteriDogrula(eposta, sifre);

            if (kullanici is null)
            {
                GirisMesajGoster("E-posta adresi veya şifre hatalı.", hataMi: true);
                return;
            }

            txtGirisSifre.Clear();
            lblGirisMesaj.Text = string.Empty;

            bool cikisYapildi;

            if (kullanici.Rol == KullaniciRol.OtoparkYoneticisi)
            {
                using var yoneticiForm = new YoneticiForm(kullanici);
                Hide();
                yoneticiForm.ShowDialog();
                cikisYapildi = yoneticiForm.CikisYapildi;
            }
            else
            {
                using var musteriForm = new MusteriForm(kullanici);
                Hide();
                musteriForm.ShowDialog();
                cikisYapildi = musteriForm.CikisYapildi;
            }

            if (cikisYapildi)
            {
                Show();
                Activate();
                txtGirisSifre.Focus();
            }
            else
            {
                Close();
            }
        }
        catch (NpgsqlException ex)
        {
            if (!Visible)
            {
                Show();
                Activate();
            }

            GirisMesajGoster($"Veritabanı bağlantı/sorgu hatası: {KisaHataMetni(ex.Message)}", hataMi: true);
        }
        catch (Exception ex)
        {
            if (!Visible)
            {
                Show();
                Activate();
            }

            GirisMesajGoster($"Beklenmeyen bir hata oluştu: {KisaHataMetni(ex.Message)}", hataMi: true);
            MessageBox.Show(
                $"Panel açılırken beklenmeyen bir hata oluştu:\n\n{ex.Message}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnGirisYap.Enabled = true;
        }
    }

    private static OturumKullanici? MusteriDogrula(string eposta, string sifre)
    {
        const string sql = """
            SELECT musteri_id, ad, soyad, eposta, telefon, sifre_hash, kayit_tarihi
            FROM Musteri
            WHERE LOWER(eposta) = LOWER(@eposta)
            LIMIT 1;
            """;

        DataTable sonuc = DbHelper.ExecuteQuery(sql, DbHelper.Param("@eposta", eposta));
        if (sonuc.Rows.Count == 0)
        {
            return null;
        }

        DataRow row = sonuc.Rows[0];
        string storedHash = Convert.ToString(row["sifre_hash"]) ?? string.Empty;

        if (!DbHelper.VerifyPassword(sifre, storedHash))
        {
            return null;
        }

        int kullaniciId = Convert.ToInt32(row["musteri_id"]);
        if (DbHelper.SifreYenilenmeliMi(storedHash))
        {
            SifreKarmasiniYenile("UPDATE Musteri SET sifre_hash = @sifre_hash WHERE musteri_id = @id;", kullaniciId, sifre);
        }

        return new OturumKullanici
        {
            KullaniciId = kullaniciId,
            Ad = Convert.ToString(row["ad"]) ?? string.Empty,
            Soyad = Convert.ToString(row["soyad"]) ?? string.Empty,
            Eposta = Convert.ToString(row["eposta"]) ?? string.Empty,
            Telefon = row["telefon"] == DBNull.Value ? null : Convert.ToString(row["telefon"]),
            KayitTarihi = row["kayit_tarihi"] == DBNull.Value ? null : Convert.ToDateTime(row["kayit_tarihi"]),
            Rol = KullaniciRol.Musteri
        };
    }

    private static OturumKullanici? YoneticiDogrula(string eposta, string sifre)
    {
        const string sql = """
            SELECT yonetici_id, ad, soyad, eposta, telefon, sifre_hash
            FROM OtoparkYoneticisi
            WHERE LOWER(eposta) = LOWER(@eposta)
            LIMIT 1;
            """;

        DataTable sonuc = DbHelper.ExecuteQuery(sql, DbHelper.Param("@eposta", eposta));
        if (sonuc.Rows.Count == 0)
        {
            return null;
        }

        DataRow row = sonuc.Rows[0];
        string storedHash = Convert.ToString(row["sifre_hash"]) ?? string.Empty;

        if (!DbHelper.VerifyPassword(sifre, storedHash))
        {
            return null;
        }

        int kullaniciId = Convert.ToInt32(row["yonetici_id"]);
        if (DbHelper.SifreYenilenmeliMi(storedHash))
        {
            SifreKarmasiniYenile("UPDATE OtoparkYoneticisi SET sifre_hash = @sifre_hash WHERE yonetici_id = @id;", kullaniciId, sifre);
        }

        return new OturumKullanici
        {
            KullaniciId = kullaniciId,
            Ad = Convert.ToString(row["ad"]) ?? string.Empty,
            Soyad = Convert.ToString(row["soyad"]) ?? string.Empty,
            Eposta = Convert.ToString(row["eposta"]) ?? string.Empty,
            Telefon = row["telefon"] == DBNull.Value ? null : Convert.ToString(row["telefon"]),
            KayitTarihi = null,
            Rol = KullaniciRol.OtoparkYoneticisi
        };
    }

    /// <summary>
    /// Eski biçimdeki şifre karmasını yenisiyle değiştirir. Başarısız olursa giriş engellenmez, sonraki girişte denenir.
    /// </summary>
    private static void SifreKarmasiniYenile(string sql, int kullaniciId, string sifre)
    {
        try
        {
            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@sifre_hash", DbHelper.HashPassword(sifre)),
                DbHelper.Param("@id", kullaniciId));
        }
        catch (NpgsqlException)
        {
        }
    }

    private void BtnKayitOl_Click(object? sender, EventArgs e)
    {
        string ad = txtKayitAd.Text.Trim();
        string soyad = txtKayitSoyad.Text.Trim();
        string eposta = txtKayitEposta.Text.Trim().ToLowerInvariant();
        string telefon = txtKayitTelefon.Text.Trim();
        string sifre = txtKayitSifre.Text;
        string sifreTekrar = txtKayitSifreTekrar.Text;

        if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
        {
            KayitMesajGoster("Ad ve soyad alanları zorunludur.", hataMi: true);
            return;
        }

        if (string.IsNullOrWhiteSpace(eposta) || !EpostaGecerliMi(eposta))
        {
            KayitMesajGoster("Lütfen geçerli bir e-posta adresi girin.", hataMi: true);
            return;
        }

        if (telefon.Length > 15)
        {
            KayitMesajGoster("Telefon numarası en fazla 15 karakter olabilir.", hataMi: true);
            return;
        }

        if (sifre.Length < 6)
        {
            KayitMesajGoster("Şifre en az 6 karakter olmalıdır.", hataMi: true);
            return;
        }

        if (!string.Equals(sifre, sifreTekrar, StringComparison.Ordinal))
        {
            KayitMesajGoster("Girilen şifreler birbiriyle eşleşmiyor.", hataMi: true);
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            btnKayitOl.Enabled = false;

            const string sql = """
                INSERT INTO Musteri (ad, soyad, eposta, telefon, sifre_hash)
                VALUES (@ad, @soyad, @eposta, @telefon, @sifre_hash)
                RETURNING musteri_id;
                """;

            string sifreHash = DbHelper.HashPassword(sifre);
            object? telefonDegeri = string.IsNullOrWhiteSpace(telefon) ? null : telefon;

            object? yeniId = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@ad", ad),
                DbHelper.Param("@soyad", soyad),
                DbHelper.Param("@eposta", eposta),
                DbHelper.Param("@telefon", telefonDegeri),
                DbHelper.Param("@sifre_hash", sifreHash));

            KayitFormunuTemizle();

            SekmeDegistir(AktifSekme.MusteriGirisi);
            txtGirisEposta.Text = eposta;
            txtGirisSifre.Clear();
            txtGirisSifre.Focus();

            GirisMesajGoster($"Kayıt başarılı (Müşteri #{yeniId}). Şimdi giriş yapabilirsiniz.", hataMi: false);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            KayitMesajGoster("Bu e-posta adresi ile kayıtlı bir müşteri zaten mevcut.", hataMi: true);
        }
        catch (NpgsqlException ex)
        {
            KayitMesajGoster($"Veritabanı bağlantı/kayıt hatası: {KisaHataMetni(ex.Message)}", hataMi: true);
        }
        catch (Exception ex)
        {
            KayitMesajGoster($"Beklenmeyen bir hata oluştu: {KisaHataMetni(ex.Message)}", hataMi: true);
        }
        finally
        {
            Cursor = Cursors.Default;
            btnKayitOl.Enabled = true;
        }
    }

    private void BtnDbTest_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            btnDbTest.Enabled = false;

            if (DbHelper.TestConnection(out string? hata))
            {
                lblDbStatus.ForeColor = Color.FromArgb(52, 211, 153);
                lblDbStatus.Text = "Bağlantı başarılı: otopark_db aktif.";
            }
            else
            {
                lblDbStatus.ForeColor = Color.FromArgb(248, 113, 113);
                lblDbStatus.Text = $"Bağlantı başarısız: {KisaHataMetni(hata ?? "PostgreSQL erişilemiyor.")}";
            }
        }
        finally
        {
            Cursor = Cursors.Default;
            btnDbTest.Enabled = true;
        }
    }

    private void KayitFormunuTemizle()
    {
        txtKayitAd.Clear();
        txtKayitSoyad.Clear();
        txtKayitEposta.Clear();
        txtKayitTelefon.Clear();
        txtKayitSifre.Clear();
        txtKayitSifreTekrar.Clear();
        chkKayitSifreGoster.Checked = false;
    }

    private void GirisMesajGoster(string mesaj, bool hataMi)
    {
        lblGirisMesaj.ForeColor = hataMi ? ColorError : ColorSuccess;
        lblGirisMesaj.Text = mesaj;
    }

    private void KayitMesajGoster(string mesaj, bool hataMi)
    {
        lblKayitMesaj.ForeColor = hataMi ? ColorError : ColorSuccess;
        lblKayitMesaj.Text = mesaj;
    }

    private static bool EpostaGecerliMi(string eposta)
    {
        try
        {
            var addr = new MailAddress(eposta);
            return string.Equals(addr.Address, eposta, StringComparison.OrdinalIgnoreCase) &&
                   eposta.Contains('.');
        }
        catch
        {
            return false;
        }
    }

    private static string KisaHataMetni(string mesaj)
    {
        string tekSatir = mesaj.Replace('\r', ' ').Replace('\n', ' ').Trim();
        return tekSatir.Length > 120 ? tekSatir[..120] + "..." : tekSatir;
    }

    private void PnlLogoBadge_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, pnlLogoBadge.Width - 1, pnlLogoBadge.Height - 1);
        using var path = CreateRoundedRectPath(rect, 14);
        using var brush = new LinearGradientBrush(
            rect,
            Color.FromArgb(14, 165, 233),
            Color.FromArgb(37, 99, 235),
            LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillPath(brush, path);

        using var font = new Font("Segoe UI", 24F, FontStyle.Bold);
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        e.Graphics.DrawString("P", font, Brushes.White, rect, sf);
    }

    private void PnlCard_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
        e.Graphics.DrawRectangle(pen, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
    }

    private static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

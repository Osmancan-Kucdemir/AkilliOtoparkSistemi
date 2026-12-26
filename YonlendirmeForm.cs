namespace AkilliOtoparkSistemi;

/// <summary>
/// Giriş başarılı olduğunda kullanıcı bilgilerini ve rolünü gösteren
/// geçici yönlendirme ekranı (sonraki aşamada yönetici/müşteri panellerine bağlanacaktır).
/// </summary>
public sealed class YonlendirmeForm : Form
{
    private readonly OturumKullanici _kullanici;

    public bool CikisYapildi { get; private set; }

    public YonlendirmeForm(OturumKullanici kullanici)
    {
        _kullanici = kullanici;
        InitializeUi();
    }

    private void InitializeUi()
    {
        bool yoneticiMi = _kullanici.Rol == KullaniciRol.OtoparkYoneticisi;
        Color accentColor = yoneticiMi ? Color.FromArgb(15, 118, 110) : Color.FromArgb(37, 99, 235);
        Color badgeBg = yoneticiMi ? Color.FromArgb(204, 251, 241) : Color.FromArgb(219, 234, 254);

        Text = $"Akıllı Otopark — {_kullanici.RolAdi} Paneli (Geçici Ekran)";
        ClientSize = new Size(560, 420);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);

        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(28, 18, 28, 16)
        };

        var lblHeaderTitle = new Label
        {
            Text = $"Hoş Geldiniz, {_kullanici.AdSoyad}",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(28, 18)
        };

        var lblHeaderSub = new Label
        {
            Text = "Giriş doğrulandı. İlgili yönetim modülleri bir sonraki aşamada eklenecektir.",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(28, 52)
        };

        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Controls.Add(lblHeaderSub);

        var pnlCard = new Panel
        {
            Location = new Point(28, 120),
            Size = new Size(504, 224),
            BackColor = Color.White
        };
        pnlCard.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
        };

        var lblRolBadge = new Label
        {
            Text = $"  {_kullanici.RolAdi.ToUpperInvariant()}  ",
            BackColor = badgeBg,
            ForeColor = accentColor,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            AutoSize = true,
            Padding = new Padding(6, 4, 6, 4),
            Location = new Point(22, 20)
        };

        int rowY = 64;
        AddInfoRow(pnlCard, "Kullanıcı ID:", $"#{_kullanici.KullaniciId}", rowY);
        rowY += 32;
        AddInfoRow(pnlCard, "Ad Soyad:", _kullanici.AdSoyad, rowY);
        rowY += 32;
        AddInfoRow(pnlCard, "E-posta:", _kullanici.Eposta, rowY);
        rowY += 32;
        AddInfoRow(pnlCard, "Telefon:", string.IsNullOrWhiteSpace(_kullanici.Telefon) ? "Belirtilmemiş" : _kullanici.Telefon, rowY);

        if (_kullanici.KayitTarihi.HasValue)
        {
            rowY += 32;
            AddInfoRow(pnlCard, "Kayıt Tarihi:", _kullanici.KayitTarihi.Value.ToString("dd.MM.yyyy HH:mm"), rowY);
        }

        pnlCard.Controls.Add(lblRolBadge);

        var btnCikis = new Button
        {
            Text = "Oturumu Kapat ve Giriş Ekranına Dön",
            Size = new Size(280, 42),
            Location = new Point(252, 360),
            BackColor = accentColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Click += (_, _) =>
        {
            CikisYapildi = true;
            Close();
        };

        Controls.Add(pnlHeader);
        Controls.Add(pnlCard);
        Controls.Add(btnCikis);
    }

    private static void AddInfoRow(Control parent, string label, string value, int y)
    {
        var lblKey = new Label
        {
            Text = label,
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Location = new Point(24, y),
            Size = new Size(125, 24)
        };

        var lblValue = new Label
        {
            Text = value,
            ForeColor = Color.FromArgb(15, 23, 42),
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Location = new Point(155, y),
            Size = new Size(325, 24)
        };

        parent.Controls.Add(lblKey);
        parent.Controls.Add(lblValue);
    }
}

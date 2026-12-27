using System.Data;
using System.Drawing.Drawing2D;
using System.Reflection;
using NpgsqlTypes;

namespace AkilliOtoparkSistemi;

public partial class MusteriForm : Form
{
    private static readonly Font BoldStatusFont = new("Segoe UI Semibold", 9.5F, FontStyle.Regular);
    private static readonly Font SidebarActiveFont = new("Segoe UI Semibold", 10F, FontStyle.Regular);
    private static readonly Font SidebarInactiveFont = new("Segoe UI", 10F, FontStyle.Regular);

    // Nötr Zinc Monokrom Palet (Stripe / Linear)
    private static readonly Color ColorSidebarBg = Color.FromArgb(244, 244, 245);           // #F4F4F5
    private static readonly Color ColorSidebarActiveBg = Color.FromArgb(228, 228, 231);     // #E4E4E7
    private static readonly Color ColorSidebarTextActive = Color.FromArgb(24, 24, 27);      // #18181B
    private static readonly Color ColorSidebarTextInactive = Color.FromArgb(113, 113, 122); // #71717A
    private static readonly Color ColorPrimary = Color.FromArgb(24, 24, 27);                // #18181B
    private static readonly Color ColorBorder = Color.FromArgb(228, 228, 231);              // #E4E4E7
    private static readonly Color ColorTextPrimary = Color.FromArgb(24, 24, 27);            // #18181B
    private static readonly Color ColorTextSecondary = Color.FromArgb(113, 113, 122);       // #71717A

    // Yumuşak Semantik Metin Renkleri (Yalnızca Tablo Durum Metni İçin)
    private static readonly Color ColorSuccess = Color.FromArgb(5, 150, 105);               // #059669
    private static readonly Color ColorError = Color.FromArgb(220, 38, 38);                 // #DC2626
    private static readonly Color ColorWarning = Color.FromArgb(217, 119, 6);               // #D97706

    private readonly OturumKullanici _musteri;

    private int? _seciliAracId;
    private int? _seciliPaketId;

    private readonly TextBox _txtAracAra;
    private readonly TextBox _txtBasvuruAra;
    private readonly TextBox _txtAbonelikAra;
    private readonly TextBox _txtGecmisAra;

    private bool _araclarYukleniyor;
    private bool _paketlerYukleniyor;

    public bool CikisYapildi { get; private set; }

    public MusteriForm(OturumKullanici musteri)
    {
        _musteri = musteri;
        InitializeComponent();
        InitializeModernUi();

        _txtAracAra = ListeArama.Ekle(dgvAraclar, "Plaka, marka, model veya renk ara...", () => AraclarimiYukle(_seciliAracId));
        _txtBasvuruAra = ListeArama.Ekle(dgvBasvurularim, "Plaka, paket, blok veya durum ara...", BasvurularimiYukle);
        _txtAbonelikAra = ListeArama.Ekle(dgvAboneliklerim, "Plaka, paket, park yeri veya durum ara...", AboneliklerimiYukle);
        _txtGecmisAra = ListeArama.Ekle(dgvGirisCikisGecmis, "Plaka, blok, park yeri veya tarih ara...", GirisCikisGecmisiniYukle);

        lblMusteriBilgi.Text = $"{_musteri.AdSoyad}\n{_musteri.Eposta}";
    }

    private void InitializeModernUi()
    {
        DoubleBuffered = true;

        Control[] bufferedControls =
        [
            pnlSidebar, pnlSidebarBrand, pnlSidebarLogo,
            pnlHeader, pnlHeaderRight, pnlBody,
            pnlAracForm, pnlAracGrid,
            pnlBasvuruForm, pnlPaketListe,
            tlpBasvuruAbonelik, pnlBasvurularim, pnlAboneliklerim,
            tlpGecmisDoluluk, pnlGecmis, pnlDoluluk,
            dgvAraclar, dgvAktifPaketler, dgvBasvurularim,
            dgvAboneliklerim, dgvGirisCikisGecmis, dgvAnlikDoluluk
        ];

        foreach (Control control in bufferedControls)
        {
            EnableDoubleBuffering(control);
        }

        ModernizeTextBox(txtPlaka, 36);
        ModernizeTextBox(txtMarka, 36);
        ModernizeTextBox(txtModel, 36);
        ModernizeTextBox(txtRenk, 36);

        AttachSidebarButtonPainting(btnNavAraclarim, tabAraclarim);
        AttachSidebarButtonPainting(btnNavBasvuruYap, tabBasvuruYap);
        AttachSidebarButtonPainting(btnNavBasvuruAbonelik, tabBasvuruAbonelik);
        AttachSidebarButtonPainting(btnNavGecmisDoluluk, tabGecmisDoluluk);

        UpdateNavigationUi();
    }

    private static void EnableDoubleBuffering(Control control)
    {
        typeof(Control).GetProperty(
            "DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(control, true);
    }

    private static void ModernizeTextBox(TextBox textBox, int wrapperHeight)
    {
        Control? parent = textBox.Parent;
        if (parent is null)
        {
            return;
        }

        Point originalLocation = textBox.Location;
        int originalWidth = textBox.Width;
        int originalTabIndex = textBox.TabIndex;

        var wrapper = new Panel
        {
            BackColor = Color.White,
            Cursor = Cursors.IBeam,
            Location = originalLocation,
            Size = new Size(originalWidth, textBox.LogicalToDeviceUnits(wrapperHeight)),
            TabIndex = originalTabIndex,
            TabStop = false
        };
        EnableDoubleBuffering(wrapper);

        parent.Controls.Remove(textBox);

        textBox.BorderStyle = BorderStyle.None;
        textBox.BackColor = Color.White;
        textBox.ForeColor = ColorTextPrimary;
        textBox.TabIndex = 0;

        int horizontalPadding = 10;
        textBox.Width = Math.Max(40, wrapper.Width - (horizontalPadding * 2));
        // Ekran ölçeği büyükken harflerin alt kısmı kesilmesin diye kutuya küçük bir pay bırakılır.
        textBox.AutoSize = false;
        textBox.Height = textBox.PreferredHeight + textBox.LogicalToDeviceUnits(4);
        int topOffset = Math.Max(0, (wrapper.Height - textBox.Height) / 2);
        textBox.Location = new Point(horizontalPadding, topOffset);
        textBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        wrapper.Controls.Add(textBox);
        parent.Controls.Add(wrapper);

        wrapper.Click += (_, _) => textBox.Focus();
        textBox.Enter += (_, _) => wrapper.Invalidate();
        textBox.Leave += (_, _) => wrapper.Invalidate();
        wrapper.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            bool focused = textBox.Focused;
            Color borderColor = focused ? ColorPrimary : ColorBorder;
            float borderWidth = focused ? 1.5F : 1F;

            var rect = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
            using var path = CreateRoundedRectPath(rect, 6);
            using var pen = new Pen(borderColor, borderWidth);
            e.Graphics.DrawPath(pen, path);
        };
    }

    private void AttachSidebarButtonPainting(Button button, TabPage targetTab)
    {
        // Nötr Zinc tasarımında aktif öğe doğrudan #E4E4E7 dolgu ve #18181B koyu metin ile vurgulanır.
    }

    private void UpdateNavigationUi()
    {
        TabPage? activeTab = tabMain.SelectedTab;

        UpdateSidebarButtonState(btnNavAraclarim, activeTab == tabAraclarim);
        UpdateSidebarButtonState(btnNavBasvuruYap, activeTab == tabBasvuruYap);
        UpdateSidebarButtonState(btnNavBasvuruAbonelik, activeTab == tabBasvuruAbonelik);
        UpdateSidebarButtonState(btnNavGecmisDoluluk, activeTab == tabGecmisDoluluk);

        if (activeTab == tabBasvuruYap)
        {
            lblAppTitle.Text = "Abonelik Başvurusu";
            lblAppSubtitle.Text = "Aktif paketleri inceleyin ve aracınız için abonelik başvurusu oluşturun";
        }
        else if (activeTab == tabBasvuruAbonelik)
        {
            lblAppTitle.Text = "Başvurularım ve Aboneliklerim";
            lblAppSubtitle.Text = "Başvuru durumlarınızı ve onaylanan aktif aboneliklerinizi takip edin";
        }
        else if (activeTab == tabGecmisDoluluk)
        {
            lblAppTitle.Text = "Geçmiş ve Anlık Doluluk";
            lblAppSubtitle.Text = "Araçlarınızın giriş-çıkış hareketlerini ve blok doluluk oranlarını görüntüleyin";
        }
        else
        {
            lblAppTitle.Text = "Araçlarım";
            lblAppSubtitle.Text = "Kayıtlı araçlarınızı ekleyin, güncelleyin ve yönetin";
        }
    }

    private static void UpdateSidebarButtonState(Button button, bool isActive)
    {
        button.BackColor = isActive ? ColorSidebarActiveBg : ColorSidebarBg;
        button.ForeColor = isActive ? ColorSidebarTextActive : ColorSidebarTextInactive;
        button.Font = isActive ? SidebarActiveFont : SidebarInactiveFont;
        button.FlatAppearance.MouseOverBackColor = ColorSidebarActiveBg;
        button.Invalidate();
    }

    private void PnlSidebarLogo_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, pnlSidebarLogo.Width - 1, pnlSidebarLogo.Height - 1);
        using var path = CreateRoundedRectPath(rect, 6);
        using var brush = new SolidBrush(ColorPrimary);
        e.Graphics.FillPath(brush, path);

        using var font = new Font("Segoe UI", 13F, FontStyle.Bold);
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        e.Graphics.DrawString("P", font, Brushes.White, rect, sf);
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

    private void MusteriForm_Load(object? sender, EventArgs e)
    {
        try
        {
            AraclarimiYukle();
            BasvuruSecenekleriniYukle();
            BasvurularimiYukle();
            AboneliklerimiYukle();
            GirisCikisGecmisiniYukle();
            AnlikDolulukYukle();
            UpdateNavigationUi();
            ActiveControl = btnNavAraclarim;
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Müşteri portalı başlangıç verileri yüklenirken hata oluştu.", ex);
        }
    }

    private void BtnCikisYap_Click(object? sender, EventArgs e)
    {
        CikisYapildi = true;
        Close();
    }

    private void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateNavigationUi();

        try
        {
            if (tabMain.SelectedTab == tabAraclarim)
            {
                AraclarimiYukle(_seciliAracId);
            }
            else if (tabMain.SelectedTab == tabBasvuruYap)
            {
                BasvuruSecenekleriniYukle();
            }
            else if (tabMain.SelectedTab == tabBasvuruAbonelik)
            {
                BasvurularimiYukle();
                AboneliklerimiYukle();
            }
            else if (tabMain.SelectedTab == tabGecmisDoluluk)
            {
                GirisCikisGecmisiniYukle();
                AnlikDolulukYukle();
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Sekme verileri yenilenirken hata oluştu.", ex);
        }
    }

    // =========================================================================
    // 1. SEKME — ARAÇLARIM (CRUD)
    // =========================================================================

    private void AraclarimiYukle(int? secilecekAracId = null)
    {
        try
        {
            _araclarYukleniyor = true;

            string sql = $"""
                SELECT arac_id, plaka, marka, model, renk, arac_tipi, kayit_tarihi
                FROM Arac
                WHERE musteri_id = @musteri_id
                  AND {ListeArama.Kosul("plaka, concat(marka, ' ', model), renk, arac_tipi")}
                ORDER BY kayit_tarihi DESC, arac_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId), DbHelper.Param("@arama", _txtAracAra.Text));
            dgvAraclar.DataSource = dt;

            SetColumnHeader(dgvAraclar, "arac_id", "ID", 64);
            SetColumnHeader(dgvAraclar, "plaka", "Plaka", 128);
            SetColumnHeader(dgvAraclar, "marka", "Marka", 152);
            SetColumnHeader(dgvAraclar, "model", "Model", 152);
            SetColumnHeader(dgvAraclar, "renk", "Renk", 112);
            SetColumnHeader(dgvAraclar, "arac_tipi", "Araç Tipi", 120);
            SetColumnHeader(dgvAraclar, "kayit_tarihi", "Kayıt Tarihi");

            if (dgvAraclar.Columns["kayit_tarihi"] is not null)
            {
                dgvAraclar.Columns["kayit_tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            if (dgvAraclar.Rows.Count > 0)
            {
                int hedefIndex = 0;
                if (secilecekAracId.HasValue)
                {
                    for (int i = 0; i < dgvAraclar.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dgvAraclar.Rows[i].Cells["arac_id"].Value) == secilecekAracId.Value)
                        {
                            hedefIndex = i;
                            break;
                        }
                    }
                }

                SelectGridRow(dgvAraclar, hedefIndex, "plaka");
                _araclarYukleniyor = false;
                SeciliAraciFormaAktar(dgvAraclar.Rows[hedefIndex]);
            }
            else
            {
                _araclarYukleniyor = false;
                AracFormunuTemizle();
            }
        }
        catch (Exception ex)
        {
            _araclarYukleniyor = false;
            HataMesajiGoster("Araçlarınız yüklenirken hata oluştu.", ex);
        }
    }

    private void DgvAraclar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_araclarYukleniyor || dgvAraclar.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliAraciFormaAktar(dgvAraclar.SelectedRows[0]);
    }

    private void SeciliAraciFormaAktar(DataGridViewRow row)
    {
        _seciliAracId = Convert.ToInt32(row.Cells["arac_id"].Value);
        string plaka = Convert.ToString(row.Cells["plaka"].Value) ?? string.Empty;

        txtPlaka.Text = plaka;
        txtMarka.Text = row.Cells["marka"].Value == DBNull.Value
            ? string.Empty
            : Convert.ToString(row.Cells["marka"].Value) ?? string.Empty;
        txtModel.Text = row.Cells["model"].Value == DBNull.Value
            ? string.Empty
            : Convert.ToString(row.Cells["model"].Value) ?? string.Empty;
        txtRenk.Text = row.Cells["renk"].Value == DBNull.Value
            ? string.Empty
            : Convert.ToString(row.Cells["renk"].Value) ?? string.Empty;

        string aracTipi = Convert.ToString(row.Cells["arac_tipi"].Value) ?? "Otomobil";
        int idx = cmbAracTipi.FindStringExact(aracTipi);
        cmbAracTipi.SelectedIndex = idx >= 0 ? idx : 0;

        lblAracSecimDurum.Text = $"Seçili Araç: #{_seciliAracId} ({plaka})";
    }

    private void AracFormunuTemizle()
    {
        _seciliAracId = null;
        txtPlaka.Clear();
        txtMarka.Clear();
        txtModel.Clear();
        txtRenk.Clear();
        cmbAracTipi.SelectedIndex = 0;
        lblAracSecimDurum.Text = "Yeni araç ekleme modu";
        dgvAraclar.ClearSelection();
    }

    private void BtnAracTemizle_Click(object? sender, EventArgs e)
    {
        AracFormunuTemizle();
        txtPlaka.Focus();
    }

    private void BtnAracYenile_Click(object? sender, EventArgs e) => AraclarimiYukle(_seciliAracId);

    private void BtnAracEkle_Click(object? sender, EventArgs e)
    {
        string plaka = DbHelper.NormalizePlaka(txtPlaka.Text);
        string marka = txtMarka.Text.Trim();
        string model = txtModel.Text.Trim();
        string renk = txtRenk.Text.Trim();
        string aracTipi = cmbAracTipi.SelectedItem?.ToString() ?? "Otomobil";

        if (string.IsNullOrWhiteSpace(plaka))
        {
            UyariMesajiGoster("Plaka alanı boş bırakılamaz.");
            txtPlaka.Focus();
            return;
        }

        try
        {
            const string mukerrerSql = """
                SELECT COUNT(*)
                FROM Arac
                WHERE REGEXP_REPLACE(UPPER(plaka), '\s+', '', 'g') = @plaka;
                """;

            long mevcutSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(mukerrerSql, DbHelper.Param("@plaka", plaka)) ?? 0);
            if (mevcutSayisi > 0)
            {
                UyariMesajiGoster($"'{plaka}' plakalı araç sistemde zaten kayıtlı.");
                txtPlaka.Focus();
                return;
            }

            const string sql = """
                INSERT INTO Arac (musteri_id, plaka, marka, model, renk, arac_tipi)
                VALUES (@musteri_id, @plaka, @marka, @model, @renk, @arac_tipi)
                RETURNING arac_id;
                """;

            object? yeniId = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@musteri_id", _musteri.KullaniciId),
                DbHelper.Param("@plaka", plaka),
                DbHelper.Param("@marka", string.IsNullOrWhiteSpace(marka) ? null : marka),
                DbHelper.Param("@model", string.IsNullOrWhiteSpace(model) ? null : model),
                DbHelper.Param("@renk", string.IsNullOrWhiteSpace(renk) ? null : renk),
                DbHelper.Param("@arac_tipi", aracTipi));

            int? secilecekId = yeniId is null ? null : Convert.ToInt32(yeniId);
            _txtAracAra.Clear();
            AraclarimiYukle(secilecekId);
            BasvuruAraclariniYukle();
            BilgiMesajiGoster($"'{plaka}' plakalı araç başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Araç eklenemedi.", ex);
        }
    }

    private void BtnAracGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliAracId.HasValue)
        {
            UyariMesajiGoster("Güncellemek için önce listeden bir araç seçin.");
            return;
        }

        string plaka = DbHelper.NormalizePlaka(txtPlaka.Text);
        string marka = txtMarka.Text.Trim();
        string model = txtModel.Text.Trim();
        string renk = txtRenk.Text.Trim();
        string aracTipi = cmbAracTipi.SelectedItem?.ToString() ?? "Otomobil";

        if (string.IsNullOrWhiteSpace(plaka))
        {
            UyariMesajiGoster("Plaka alanı boş bırakılamaz.");
            txtPlaka.Focus();
            return;
        }

        try
        {
            const string mukerrerSql = """
                SELECT COUNT(*)
                FROM Arac
                WHERE REGEXP_REPLACE(UPPER(plaka), '\s+', '', 'g') = @plaka
                  AND arac_id <> @arac_id;
                """;

            long mevcutSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(
                mukerrerSql,
                DbHelper.Param("@plaka", plaka),
                DbHelper.Param("@arac_id", _seciliAracId.Value)) ?? 0);

            if (mevcutSayisi > 0)
            {
                UyariMesajiGoster($"'{plaka}' plakası başka bir araçta zaten kayıtlı.");
                txtPlaka.Focus();
                return;
            }

            const string sql = """
                UPDATE Arac
                SET plaka = @plaka,
                    marka = @marka,
                    model = @model,
                    renk = @renk,
                    arac_tipi = @arac_tipi
                WHERE arac_id = @arac_id
                  AND musteri_id = @musteri_id;
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@plaka", plaka),
                DbHelper.Param("@marka", string.IsNullOrWhiteSpace(marka) ? null : marka),
                DbHelper.Param("@model", string.IsNullOrWhiteSpace(model) ? null : model),
                DbHelper.Param("@renk", string.IsNullOrWhiteSpace(renk) ? null : renk),
                DbHelper.Param("@arac_tipi", aracTipi),
                DbHelper.Param("@arac_id", _seciliAracId.Value),
                DbHelper.Param("@musteri_id", _musteri.KullaniciId));

            if (etkilenen > 0)
            {
                AraclarimiYukle(_seciliAracId);
                BasvuruAraclariniYukle();
                BasvurularimiYukle();
                AboneliklerimiYukle();
                BilgiMesajiGoster("Araç bilgileri güncellendi.");
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Araç güncellenemedi.", ex);
        }
    }

    private void BtnAracSil_Click(object? sender, EventArgs e)
    {
        if (!_seciliAracId.HasValue)
        {
            UyariMesajiGoster("Silmek için önce listeden bir araç seçin.");
            return;
        }

        string plaka = DbHelper.NormalizePlaka(txtPlaka.Text);
        int aracId = _seciliAracId.Value;

        try
        {
            // Aktif abonelik kontrolü
            const string aktifAbonelikSql = """
                SELECT COUNT(*)
                FROM Abonelik ab
                INNER JOIN AbonelikBasvurusu abv ON abv.basvuru_id = ab.basvuru_id
                WHERE abv.arac_id = @arac_id
                  AND ab.durum = 'Aktif';
                """;

            long aktifAbonelikSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(aktifAbonelikSql, DbHelper.Param("@arac_id", aracId)) ?? 0);
            if (aktifAbonelikSayisi > 0)
            {
                UyariMesajiGoster(
                    $"'{plaka}' plakalı araca tanımlı aktif bir abonelik bulunduğu için araç silinemez.");
                return;
            }

            // Otopark giriş-çıkış kaydı kontrolü
            const string girisCikisSql = """
                SELECT COUNT(*)
                FROM GirisCikisKaydi
                WHERE arac_id = @arac_id;
                """;

            long hareketSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(girisCikisSql, DbHelper.Param("@arac_id", aracId)) ?? 0);
            if (hareketSayisi > 0)
            {
                UyariMesajiGoster(
                    $"'{plaka}' plakalı aracın otopark giriş-çıkış kaydı bulunduğu için bu araç silinemez.");
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"'{plaka}' plakalı aracı silmek istediğinize emin misiniz?",
                "Araç Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            const string deleteSql = """
                DELETE FROM Arac
                WHERE arac_id = @arac_id
                  AND musteri_id = @musteri_id;
                """;

            DbHelper.ExecuteNonQuery(
                deleteSql,
                DbHelper.Param("@arac_id", aracId),
                DbHelper.Param("@musteri_id", _musteri.KullaniciId));

            AraclarimiYukle();
            BasvuruAraclariniYukle();
            BasvurularimiYukle();
            AboneliklerimiYukle();
            BilgiMesajiGoster($"'{plaka}' plakalı araç silindi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Araç silinemedi.", ex);
        }
    }

    // =========================================================================
    // 2. SEKME — ABONELİK BAŞVURUSU YAP
    // =========================================================================

    private void BasvuruSecenekleriniYukle()
    {
        AktifPaketleriYukle();
        BasvuruAraclariniYukle();
        TercihBloklariniYukle();
    }

    private void AktifPaketleriYukle()
    {
        try
        {
            _paketlerYukleniyor = true;

            const string sql = """
                SELECT paket_id, paket_adi, sure_tipi, sure_ay, ucret, aciklama
                FROM AbonelikPaketi
                WHERE aktif_mi = TRUE
                ORDER BY sure_ay ASC, ucret ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            dgvAktifPaketler.DataSource = dt;

            SetColumnHeader(dgvAktifPaketler, "paket_id", "ID", 64);
            SetColumnHeader(dgvAktifPaketler, "paket_adi", "Paket Adı", 208);
            SetColumnHeader(dgvAktifPaketler, "sure_tipi", "Süre Tipi", 104);
            SetColumnHeader(dgvAktifPaketler, "sure_ay", "Süre (Ay)", 96);
            SetColumnHeader(dgvAktifPaketler, "ucret", "Ücret (₺)", 120);
            SetColumnHeader(dgvAktifPaketler, "aciklama", "Açıklama");

            if (dgvAktifPaketler.Columns["ucret"] is not null)
            {
                dgvAktifPaketler.Columns["ucret"]!.DefaultCellStyle.Format = "N2";
                dgvAktifPaketler.Columns["ucret"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvAktifPaketler.Rows.Count > 0)
            {
                SelectGridRow(dgvAktifPaketler, 0, "paket_adi");
                _paketlerYukleniyor = false;
                SeciliPaketiGuncelle(dgvAktifPaketler.Rows[0]);
            }
            else
            {
                _paketlerYukleniyor = false;
                _seciliPaketId = null;
                lblSeciliPaketBilgi.Text = "Şu anda başvuruya açık aktif abonelik paketi bulunmamaktadır.";
            }
        }
        catch (Exception ex)
        {
            _paketlerYukleniyor = false;
            HataMesajiGoster("Aktif abonelik paketleri yüklenemedi.", ex);
        }
    }

    private void DgvAktifPaketler_SelectionChanged(object? sender, EventArgs e)
    {
        if (_paketlerYukleniyor || dgvAktifPaketler.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliPaketiGuncelle(dgvAktifPaketler.SelectedRows[0]);
    }

    private void SeciliPaketiGuncelle(DataGridViewRow row)
    {
        _seciliPaketId = Convert.ToInt32(row.Cells["paket_id"].Value);
        string paketAdi = Convert.ToString(row.Cells["paket_adi"].Value) ?? string.Empty;
        string sureTipi = Convert.ToString(row.Cells["sure_tipi"].Value) ?? string.Empty;
        int sureAy = Convert.ToInt32(row.Cells["sure_ay"].Value);
        decimal ucret = Convert.ToDecimal(row.Cells["ucret"].Value);

        lblSeciliPaketBilgi.Text = $"Seçili Paket: {paketAdi}  |  {sureTipi} ({sureAy} Ay)  |  {ucret:N2} ₺";
    }

    private void BasvuruAraclariniYukle()
    {
        try
        {
            const string sql = """
                SELECT
                    arac_id,
                    plaka || COALESCE(' — ' || NULLIF(TRIM(COALESCE(marka, '') || ' ' || COALESCE(model, '')), ''), ' (' || arac_tipi || ')') AS gorunum
                FROM Arac
                WHERE musteri_id = @musteri_id
                ORDER BY plaka ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId));
            cmbBasvuruArac.DataSource = dt;
            cmbBasvuruArac.DisplayMember = "gorunum";
            cmbBasvuruArac.ValueMember = "arac_id";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Başvuru araç listesi yüklenemedi.", ex);
        }
    }

    private void TercihBloklariniYukle()
    {
        try
        {
            const string sql = """
                SELECT
                    blok_id,
                    blok_adi || COALESCE(' — ' || konum, '') AS gorunum
                FROM Blok
                ORDER BY blok_adi ASC;
                """;

            DataTable dbTable = DbHelper.ExecuteQuery(sql);

            var secenekler = new DataTable();
            secenekler.Columns.Add("blok_id", typeof(int));
            secenekler.Columns.Add("gorunum", typeof(string));

            // Opsiyonel "Fark Etmez" seçeneği (blok_id = DBNull.Value)
            DataRow farkEtmezRow = secenekler.NewRow();
            farkEtmezRow["blok_id"] = DBNull.Value;
            farkEtmezRow["gorunum"] = "Fark Etmez (Uygun herhangi bir blok)";
            secenekler.Rows.Add(farkEtmezRow);

            foreach (DataRow row in dbTable.Rows)
            {
                DataRow yeni = secenekler.NewRow();
                yeni["blok_id"] = Convert.ToInt32(row["blok_id"]);
                yeni["gorunum"] = Convert.ToString(row["gorunum"]) ?? string.Empty;
                secenekler.Rows.Add(yeni);
            }

            cmbTercihBlok.DataSource = secenekler;
            cmbTercihBlok.DisplayMember = "gorunum";
            cmbTercihBlok.ValueMember = "blok_id";
            cmbTercihBlok.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Blok tercih listesi yüklenemedi.", ex);
        }
    }

    private void BtnPaketYenile_Click(object? sender, EventArgs e) => BasvuruSecenekleriniYukle();

    private void BtnBasvuruGonder_Click(object? sender, EventArgs e)
    {
        if (!_seciliPaketId.HasValue)
        {
            UyariMesajiGoster("Lütfen listeden bir abonelik paketi seçin.");
            return;
        }

        if (cmbBasvuruArac.SelectedItem is not DataRowView aracRow)
        {
            UyariMesajiGoster("Başvuru yapabilmek için önce 'Araçlarım' sekmesinden en az bir araç ekleyin.");
            return;
        }

        int aracId = Convert.ToInt32(aracRow["arac_id"]);
        int? tercihBlokId = null;

        if (cmbTercihBlok.SelectedItem is DataRowView blokRow && blokRow["blok_id"] != DBNull.Value)
        {
            tercihBlokId = Convert.ToInt32(blokRow["blok_id"]);
        }

        try
        {
            // 1. Aynı araç için beklemede olan başvuru var mı?
            const string bekleyenKontrolSql = """
                SELECT COUNT(*)
                FROM AbonelikBasvurusu
                WHERE arac_id = @arac_id
                  AND durum = 'Beklemede';
                """;

            long bekleyenSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(bekleyenKontrolSql, DbHelper.Param("@arac_id", aracId)) ?? 0);
            if (bekleyenSayisi > 0)
            {
                UyariMesajiGoster("Seçilen araç için halihazırda 'Beklemede' olan bir abonelik başvurunuz bulunmaktadır.");
                return;
            }

            // 2. Aynı araç için aktif abonelik var mı?
            const string aktifAbonelikKontrolSql = """
                SELECT COUNT(*)
                FROM Abonelik ab
                INNER JOIN AbonelikBasvurusu abv ON abv.basvuru_id = ab.basvuru_id
                WHERE abv.arac_id = @arac_id
                  AND ab.durum = 'Aktif';
                """;

            long aktifSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(aktifAbonelikKontrolSql, DbHelper.Param("@arac_id", aracId)) ?? 0);
            if (aktifSayisi > 0)
            {
                UyariMesajiGoster("Seçilen araç için halihazırda 'Aktif' bir abonelik bulunmaktadır.");
                return;
            }

            // 3. Başvuruyu kaydet
            const string insertSql = """
                INSERT INTO AbonelikBasvurusu (arac_id, paket_id, tercih_blok_id, durum)
                VALUES (@arac_id, @paket_id, @tercih_blok_id, 'Beklemede')
                RETURNING basvuru_id;
                """;

            object? yeniBasvuruId = DbHelper.ExecuteScalar(
                insertSql,
                DbHelper.Param("@arac_id", aracId),
                DbHelper.Param("@paket_id", _seciliPaketId.Value),
                DbHelper.Param("@tercih_blok_id", tercihBlokId, NpgsqlDbType.Integer));

            BasvurularimiYukle();
            AboneliklerimiYukle();

            BilgiMesajiGoster(
                $"Abonelik başvurunuz alındı (Başvuru #{yeniBasvuruId}).\n" +
                "Yönetici onayının ardından aboneliğiniz aktifleşecek ve park yeriniz otomatik atanacaktır.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik başvurusu gönderilemedi.", ex);
        }
    }

    // =========================================================================
    // 3. SEKME — BAŞVURULARIM VE AKTİF ABONELİKLERİM
    // =========================================================================

    private void BasvurularimiYukle()
    {
        try
        {
            string sql = $"""
                SELECT
                    ab.basvuru_id,
                    a.plaka,
                    p.paket_adi,
                    COALESCE(bl.blok_adi, 'Fark Etmez') AS tercih_blok,
                    ab.basvuru_tarihi,
                    ab.durum,
                    COALESCE(ab.red_nedeni, '-') AS red_nedeni
                FROM AbonelikBasvurusu ab
                INNER JOIN Arac a ON a.arac_id = ab.arac_id
                INNER JOIN AbonelikPaketi p ON p.paket_id = ab.paket_id
                LEFT JOIN Blok bl ON bl.blok_id = ab.tercih_blok_id
                WHERE a.musteri_id = @musteri_id
                  AND {ListeArama.Kosul("a.plaka, p.paket_adi, COALESCE(bl.blok_adi, 'Fark Etmez'), ab.durum, ab.red_nedeni")}
                ORDER BY ab.basvuru_tarihi DESC, ab.basvuru_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId), DbHelper.Param("@arama", _txtBasvuruAra.Text));
            dgvBasvurularim.DataSource = dt;

            SetColumnHeader(dgvBasvurularim, "basvuru_id", "ID", 64);
            SetColumnHeader(dgvBasvurularim, "plaka", "Araç Plakası", 120);
            SetColumnHeader(dgvBasvurularim, "paket_adi", "Paket Adı", 184);
            SetColumnHeader(dgvBasvurularim, "tercih_blok", "Tercih Edilen Blok", 136);
            SetColumnHeader(dgvBasvurularim, "basvuru_tarihi", "Başvuru Tarihi", 152);
            SetColumnHeader(dgvBasvurularim, "durum", "Durum", 112);
            SetColumnHeader(dgvBasvurularim, "red_nedeni", "Red Nedeni");

            if (dgvBasvurularim.Columns["basvuru_tarihi"] is not null)
            {
                dgvBasvurularim.Columns["basvuru_tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik başvurularınız yüklenemedi.", ex);
        }
    }

    private void AboneliklerimiYukle()
    {
        try
        {
            string sql = $"""
                SELECT
                    abn.abonelik_id,
                    a.plaka,
                    p.paket_adi,
                    bl.blok_adi,
                    py.yer_no,
                    py.kat_no,
                    abn.baslangic_tarihi,
                    abn.bitis_tarihi,
                    abn.odenen_tutar,
                    abn.durum
                FROM Abonelik abn
                INNER JOIN AbonelikBasvurusu abv ON abv.basvuru_id = abn.basvuru_id
                INNER JOIN Arac a ON a.arac_id = abv.arac_id
                INNER JOIN AbonelikPaketi p ON p.paket_id = abv.paket_id
                INNER JOIN ParkYeri py ON py.park_yeri_id = abn.park_yeri_id
                INNER JOIN Blok bl ON bl.blok_id = py.blok_id
                WHERE a.musteri_id = @musteri_id
                  AND {ListeArama.Kosul("a.plaka, p.paket_adi, bl.blok_adi, py.yer_no, abn.durum")}
                ORDER BY abn.baslangic_tarihi DESC, abn.abonelik_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId), DbHelper.Param("@arama", _txtAbonelikAra.Text));
            dgvAboneliklerim.DataSource = dt;

            SetColumnHeader(dgvAboneliklerim, "abonelik_id", "ID", 56);
            SetColumnHeader(dgvAboneliklerim, "plaka", "Araç Plakası", 112);
            SetColumnHeader(dgvAboneliklerim, "paket_adi", "Paket Adı");
            SetColumnHeader(dgvAboneliklerim, "blok_adi", "Atanan Blok", 104);
            SetColumnHeader(dgvAboneliklerim, "yer_no", "Park Yeri", 88);
            SetColumnHeader(dgvAboneliklerim, "kat_no", "Kat", 56);
            SetColumnHeader(dgvAboneliklerim, "baslangic_tarihi", "Başlangıç", 104);
            SetColumnHeader(dgvAboneliklerim, "bitis_tarihi", "Bitiş", 104);
            SetColumnHeader(dgvAboneliklerim, "odenen_tutar", "Ödenen (₺)", 104);
            SetColumnHeader(dgvAboneliklerim, "durum", "Durum", 112);

            if (dgvAboneliklerim.Columns["paket_adi"] is not null)
            {
                dgvAboneliklerim.Columns["paket_adi"]!.MinimumWidth = 144;
            }

            if (dgvAboneliklerim.Columns["baslangic_tarihi"] is not null)
            {
                dgvAboneliklerim.Columns["baslangic_tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            if (dgvAboneliklerim.Columns["bitis_tarihi"] is not null)
            {
                dgvAboneliklerim.Columns["bitis_tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            if (dgvAboneliklerim.Columns["odenen_tutar"] is not null)
            {
                dgvAboneliklerim.Columns["odenen_tutar"]!.DefaultCellStyle.Format = "N2";
                dgvAboneliklerim.Columns["odenen_tutar"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelikleriniz yüklenemedi.", ex);
        }
    }

    private void BtnBasvuruAbonelikYenile_Click(object? sender, EventArgs e)
    {
        BasvurularimiYukle();
        AboneliklerimiYukle();
    }

    private void DgvBasvurularim_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle is null ||
            dgvBasvurularim.Columns[e.ColumnIndex].Name != "durum" || e.Value is null)
        {
            return;
        }

        string durum = e.Value.ToString() ?? string.Empty;
        e.CellStyle.Font = BoldStatusFont;
        e.CellStyle.ForeColor = durum switch
        {
            "Onaylandi" => ColorSuccess,
            "Beklemede" => ColorWarning,
            "Reddedildi" => ColorError,
            _ => ColorTextPrimary
        };
    }

    private void DgvAboneliklerim_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle is null ||
            dgvAboneliklerim.Columns[e.ColumnIndex].Name != "durum" || e.Value is null)
        {
            return;
        }

        string durum = e.Value.ToString() ?? string.Empty;
        e.CellStyle.Font = BoldStatusFont;
        e.CellStyle.ForeColor = durum switch
        {
            "Aktif" => ColorSuccess,
            "Suresi Doldu" => ColorTextSecondary,
            _ => ColorTextPrimary
        };
    }

    private void DgvAnlikDoluluk_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle is null || e.Value is null)
        {
            return;
        }

        string columnName = dgvAnlikDoluluk.Columns[e.ColumnIndex].Name;
        switch (columnName)
        {
            case "bos_yer_sayisi":
                e.CellStyle.Font = BoldStatusFont;
                e.CellStyle.ForeColor = ColorSuccess;
                break;
            case "rezerve_yer_sayisi":
                e.CellStyle.Font = BoldStatusFont;
                e.CellStyle.ForeColor = ColorWarning;
                break;
            case "dolu_yer_sayisi":
                e.CellStyle.Font = BoldStatusFont;
                e.CellStyle.ForeColor = ColorError;
                break;
            case "doluluk_orani":
                if (decimal.TryParse(e.Value.ToString(), out decimal oran))
                {
                    e.CellStyle.Font = BoldStatusFont;
                    e.CellStyle.ForeColor = oran >= 85M
                        ? ColorError
                        : oran >= 60M
                            ? ColorWarning
                            : ColorSuccess;
                }
                break;
        }
    }

    // =========================================================================
    // 4. SEKME — GİRİŞ-ÇIKIŞ GEÇMİŞİM VE ANLIK DOLULUK
    // =========================================================================

    private void GirisCikisGecmisiniYukle()
    {
        try
        {
            string sql = $"""
                SELECT
                    g.hareket_id,
                    g.plaka,
                    bl.blok_adi,
                    py.yer_no,
                    py.kat_no,
                    g.giris_zamani,
                    g.cikis_zamani,
                    g.ucret
                FROM GirisCikisKaydi g
                INNER JOIN Arac a ON a.arac_id = g.arac_id
                INNER JOIN ParkYeri py ON py.park_yeri_id = g.park_yeri_id
                INNER JOIN Blok bl ON bl.blok_id = py.blok_id
                WHERE a.musteri_id = @musteri_id
                  AND {ListeArama.Kosul("g.plaka, bl.blok_adi, py.yer_no, to_char(g.giris_zamani, 'DD.MM.YYYY'), CASE WHEN g.cikis_zamani IS NULL THEN 'İçeride' ELSE to_char(g.cikis_zamani, 'DD.MM.YYYY') END")}
                ORDER BY g.giris_zamani DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId), DbHelper.Param("@arama", _txtGecmisAra.Text));
            dgvGirisCikisGecmis.DataSource = dt;

            SetColumnHeader(dgvGirisCikisGecmis, "hareket_id", "ID", 64);
            SetColumnHeader(dgvGirisCikisGecmis, "plaka", "Plaka", 120);
            SetColumnHeader(dgvGirisCikisGecmis, "blok_adi", "Blok", 120);
            SetColumnHeader(dgvGirisCikisGecmis, "yer_no", "Park Yeri", 104);
            SetColumnHeader(dgvGirisCikisGecmis, "kat_no", "Kat", 64);
            SetColumnHeader(dgvGirisCikisGecmis, "giris_zamani", "Giriş Zamanı", 160);
            SetColumnHeader(dgvGirisCikisGecmis, "cikis_zamani", "Çıkış Zamanı", 160);
            SetColumnHeader(dgvGirisCikisGecmis, "ucret", "Ödenen Ücret (₺)");

            if (dgvGirisCikisGecmis.Columns["giris_zamani"] is not null)
            {
                dgvGirisCikisGecmis.Columns["giris_zamani"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            if (dgvGirisCikisGecmis.Columns["cikis_zamani"] is not null)
            {
                dgvGirisCikisGecmis.Columns["cikis_zamani"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dgvGirisCikisGecmis.Columns["cikis_zamani"]!.DefaultCellStyle.NullValue = "İçeride";
            }

            if (dgvGirisCikisGecmis.Columns["ucret"] is not null)
            {
                dgvGirisCikisGecmis.Columns["ucret"]!.DefaultCellStyle.Format = "N2";
                dgvGirisCikisGecmis.Columns["ucret"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Giriş-çıkış geçmişiniz yüklenemedi.", ex);
        }
    }

    private void AnlikDolulukYukle()
    {
        try
        {
            DataTable dt = DbHelper.BlokDolulukRaporuGetir();
            dgvAnlikDoluluk.DataSource = dt;

            SetColumnHeader(dgvAnlikDoluluk, "blok_adi", "Blok Adı");
            SetColumnHeader(dgvAnlikDoluluk, "toplam_kapasite", "Toplam Kapasite");
            SetColumnHeader(dgvAnlikDoluluk, "tanimli_yer", "Tanımlı Yer");
            SetColumnHeader(dgvAnlikDoluluk, "dolu_yer_sayisi", "Dolu");
            SetColumnHeader(dgvAnlikDoluluk, "rezerve_yer_sayisi", "Rezerve");
            SetColumnHeader(dgvAnlikDoluluk, "bos_yer_sayisi", "Boş");
            SetColumnHeader(dgvAnlikDoluluk, "doluluk_orani", "Doluluk Oranı (%)");

            if (dgvAnlikDoluluk.Columns["doluluk_orani"] is not null)
            {
                dgvAnlikDoluluk.Columns["doluluk_orani"]!.DefaultCellStyle.Format = "N2";
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Anlık blok doluluk bilgisi yüklenemedi.", ex);
        }
    }

    private void BtnGecmisYenile_Click(object? sender, EventArgs e)
    {
        GirisCikisGecmisiniYukle();
        AnlikDolulukYukle();
    }

    // =========================================================================
    // YARDIMCI METOTLAR
    // =========================================================================

    private static void SelectGridRow(DataGridView grid, int rowIndex, string preferredColumnName)
    {
        if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
        {
            return;
        }

        grid.ClearSelection();
        DataGridViewRow row = grid.Rows[rowIndex];
        row.Selected = true;

        if (grid.Visible &&
            grid.Columns.Contains(preferredColumnName) &&
            row.Cells[preferredColumnName].Visible)
        {
            grid.CurrentCell = row.Cells[preferredColumnName];
        }
    }

    /// <summary>
    /// Sütun başlığının kesilmeden sığması için gereken genişlik (iç boşluk ve sıralama oku payı dahil).
    /// </summary>
    private static int BaslikGenisligi(DataGridView grid, string baslik)
    {
        DataGridViewCellStyle stil = grid.ColumnHeadersDefaultCellStyle;
        return TextRenderer.MeasureText(baslik, stil.Font ?? grid.Font).Width
            + stil.Padding.Horizontal
            + grid.LogicalToDeviceUnits(24);
    }

    private static void SetColumnHeader(DataGridView grid, string columnName, string headerText, int? fixedWidth = null)
    {
        if (grid.Columns[columnName] is not DataGridViewColumn col)
        {
            return;
        }

        col.HeaderText = headerText;
        if (fixedWidth.HasValue)
        {
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.Width = Math.Max(grid.LogicalToDeviceUnits(fixedWidth.Value), BaslikGenisligi(grid, headerText));
        }
    }

    private static void BilgiMesajiGoster(string mesaj)
    {
        MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void UyariMesajiGoster(string mesaj)
    {
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void HataMesajiGoster(string baslik, Exception ex)
    {
        string detay = DbHelper.FormatDbError(ex);
        MessageBox.Show($"{baslik}\n\n{detay}", "Veritabanı / İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

using System.Data;
using NpgsqlTypes;

namespace AkilliOtoparkSistemi;

public partial class MusteriForm : Form
{
    private static readonly Font BoldStatusFont = new("Segoe UI Semibold", 9F, FontStyle.Bold);

    private readonly OturumKullanici _musteri;

    private int? _seciliAracId;
    private int? _seciliPaketId;

    private bool _araclarYukleniyor;
    private bool _paketlerYukleniyor;

    public bool CikisYapildi { get; private set; }

    public MusteriForm(OturumKullanici musteri)
    {
        _musteri = musteri;
        InitializeComponent();

        lblMusteriBilgi.Text = $"{_musteri.AdSoyad}\n{_musteri.Eposta}";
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

            const string sql = """
                SELECT arac_id, plaka, marka, model, renk, arac_tipi, kayit_tarihi
                FROM Arac
                WHERE musteri_id = @musteri_id
                ORDER BY kayit_tarihi DESC, arac_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId));
            dgvAraclar.DataSource = dt;

            SetColumnHeader(dgvAraclar, "arac_id", "ID", 58);
            SetColumnHeader(dgvAraclar, "plaka", "Plaka", 125);
            SetColumnHeader(dgvAraclar, "marka", "Marka", 150);
            SetColumnHeader(dgvAraclar, "model", "Model", 150);
            SetColumnHeader(dgvAraclar, "renk", "Renk", 115);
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

            SetColumnHeader(dgvAktifPaketler, "paket_id", "ID", 60);
            SetColumnHeader(dgvAktifPaketler, "paket_adi", "Paket Adı", 210);
            SetColumnHeader(dgvAktifPaketler, "sure_tipi", "Süre Tipi", 105);
            SetColumnHeader(dgvAktifPaketler, "sure_ay", "Süre (Ay)", 95);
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
                INSERT INTO AbonelikBasvurusu (musteri_id, arac_id, paket_id, tercih_blok_id, durum)
                VALUES (@musteri_id, @arac_id, @paket_id, @tercih_blok_id, 'Beklemede')
                RETURNING basvuru_id;
                """;

            object? yeniBasvuruId = DbHelper.ExecuteScalar(
                insertSql,
                DbHelper.Param("@musteri_id", _musteri.KullaniciId),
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
            const string sql = """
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
                WHERE ab.musteri_id = @musteri_id
                ORDER BY ab.basvuru_tarihi DESC, ab.basvuru_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId));
            dgvBasvurularim.DataSource = dt;

            SetColumnHeader(dgvBasvurularim, "basvuru_id", "ID", 60);
            SetColumnHeader(dgvBasvurularim, "plaka", "Araç Plakası", 115);
            SetColumnHeader(dgvBasvurularim, "paket_adi", "Paket Adı", 180);
            SetColumnHeader(dgvBasvurularim, "tercih_blok", "Tercih Edilen Blok", 130);
            SetColumnHeader(dgvBasvurularim, "basvuru_tarihi", "Başvuru Tarihi", 145);
            SetColumnHeader(dgvBasvurularim, "durum", "Durum", 105);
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
            const string sql = """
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
                WHERE abv.musteri_id = @musteri_id
                ORDER BY abn.baslangic_tarihi DESC, abn.abonelik_id DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId));
            dgvAboneliklerim.DataSource = dt;

            SetColumnHeader(dgvAboneliklerim, "abonelik_id", "ID", 56);
            SetColumnHeader(dgvAboneliklerim, "plaka", "Araç Plakası", 110);
            SetColumnHeader(dgvAboneliklerim, "paket_adi", "Paket Adı", 170);
            SetColumnHeader(dgvAboneliklerim, "blok_adi", "Atanan Blok", 105);
            SetColumnHeader(dgvAboneliklerim, "yer_no", "Park Yeri", 90);
            SetColumnHeader(dgvAboneliklerim, "kat_no", "Kat", 58);
            SetColumnHeader(dgvAboneliklerim, "baslangic_tarihi", "Başlangıç", 105);
            SetColumnHeader(dgvAboneliklerim, "bitis_tarihi", "Bitiş", 105);
            SetColumnHeader(dgvAboneliklerim, "odenen_tutar", "Ödenen (₺)", 105);
            SetColumnHeader(dgvAboneliklerim, "durum", "Durum", 110);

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
            "Onaylandi" => Color.FromArgb(5, 150, 105),
            "Beklemede" => Color.FromArgb(217, 119, 6),
            "Reddedildi" => Color.FromArgb(220, 38, 38),
            _ => Color.FromArgb(15, 23, 42)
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
            "Aktif" => Color.FromArgb(5, 150, 105),
            "Suresi Doldu" => Color.FromArgb(100, 116, 139),
            _ => Color.FromArgb(15, 23, 42)
        };
    }

    // =========================================================================
    // 4. SEKME — GİRİŞ-ÇIKIŞ GEÇMİŞİM VE ANLIK DOLULUK
    // =========================================================================

    private void GirisCikisGecmisiniYukle()
    {
        try
        {
            const string sql = """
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
                ORDER BY g.giris_zamani DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@musteri_id", _musteri.KullaniciId));
            dgvGirisCikisGecmis.DataSource = dt;

            SetColumnHeader(dgvGirisCikisGecmis, "hareket_id", "ID", 64);
            SetColumnHeader(dgvGirisCikisGecmis, "plaka", "Plaka", 120);
            SetColumnHeader(dgvGirisCikisGecmis, "blok_adi", "Blok", 120);
            SetColumnHeader(dgvGirisCikisGecmis, "yer_no", "Park Yeri", 100);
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
            col.Width = fixedWidth.Value;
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

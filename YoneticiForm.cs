using System.Data;
using NpgsqlTypes;

namespace AkilliOtoparkSistemi;

public partial class YoneticiForm : Form
{
    private enum AktifRaporTuru
    {
        Yok,
        BlokDoluluk,
        AbonelikDagilim
    }

    private const int MaxSqlLogCount = 50;
    private static readonly Font BoldStatusFont = new("Segoe UI Semibold", 9F, FontStyle.Bold);

    private readonly OturumKullanici _yonetici;
    private readonly List<SqlLogEntry> _sqlLoglar = new();

    private int? _seciliBlokId;
    private string? _seciliBlokAdi;
    private int? _seciliParkYeriId;
    private string? _seciliParkYeriMevcutDurum;
    private int? _seciliPaketId;
    private int? _seciliBasvuruId;
    private AktifRaporTuru _aktifRapor = AktifRaporTuru.Yok;

    private bool _bloklarYukleniyor;
    private bool _parkYerleriYukleniyor;
    private bool _paketlerYukleniyor;
    private bool _basvurularYukleniyor;
    private bool _kayitliAraclarYukleniyor;

    public bool CikisYapildi { get; private set; }

    public YoneticiForm(OturumKullanici yonetici)
    {
        _yonetici = yonetici;
        InitializeComponent();

        lblYoneticiBilgi.Text = $"{_yonetici.AdSoyad}\n{_yonetici.Eposta}";
        DbHelper.QueryExecuted += DbHelper_QueryExecuted;
    }

    private void YoneticiForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        DbHelper.QueryExecuted -= DbHelper_QueryExecuted;
    }

    private void YoneticiForm_Load(object? sender, EventArgs e)
    {
        try
        {
            BloklariYukle();
            PaketleriYukle();
            BekleyenBasvurulariYukle();
            GirisCikisVerileriniYukle();
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Yönetici paneli başlangıç verileri yüklenirken hata oluştu.", ex);
        }
    }

    private void YoneticiForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            int minGerekli = splitBlokPark.Panel1MinSize + splitBlokPark.Panel2MinSize + splitBlokPark.SplitterWidth;
            if (splitBlokPark.Width > minGerekli)
            {
                int hedef = splitBlokPark.Width / 2;
                int maxMesafe = splitBlokPark.Width - splitBlokPark.Panel2MinSize - splitBlokPark.SplitterWidth;
                splitBlokPark.SplitterDistance = Math.Clamp(hedef, splitBlokPark.Panel1MinSize, maxMesafe);
            }
        }
        catch
        {
            // Pencere boyutlandırma aşamasında geçici yerleşim farklarını yoksay
        }
    }

    private void BtnOturumuKapat_Click(object? sender, EventArgs e)
    {
        CikisYapildi = true;
        Close();
    }

    private void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabMain.SelectedTab == tabBlokPark)
        {
            BloklariYukle(_seciliBlokId);
        }
        else if (tabMain.SelectedTab == tabPaketler)
        {
            PaketleriYukle(_seciliPaketId);
        }
        else if (tabMain.SelectedTab == tabBasvurular)
        {
            BekleyenBasvurulariYukle();
        }
        else if (tabMain.SelectedTab == tabGirisCikis)
        {
            GirisCikisVerileriniYukle();
        }
        else if (tabMain.SelectedTab == tabRaporlar && _aktifRapor != AktifRaporTuru.Yok)
        {
            AktifRaporuYenile();
        }
    }

    // =========================================================================
    // 1. SEKME — BLOK VE PARK YERİ YÖNETİMİ
    // =========================================================================

    private void BloklariYukle(int? secilecekBlokId = null)
    {
        try
        {
            _bloklarYukleniyor = true;

            const string sql = """
                SELECT
                    b.blok_id,
                    b.blok_adi,
                    b.konum,
                    b.kapasite,
                    b.yonetici_id,
                    COALESCE(y.ad || ' ' || y.soyad, 'Atanmamış') AS yonetici_adi
                FROM Blok b
                LEFT JOIN OtoparkYoneticisi y ON y.yonetici_id = b.yonetici_id
                ORDER BY b.blok_id ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            dgvBloklar.DataSource = dt;
            dgvBloklar.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            ConfigureAutoSizeColumn(dgvBloklar, "blok_id", "ID", DataGridViewAutoSizeColumnMode.AllCells, 48);
            ConfigureAutoSizeColumn(dgvBloklar, "blok_adi", "Blok Adı", DataGridViewAutoSizeColumnMode.AllCells, 92);
            ConfigureAutoSizeColumn(dgvBloklar, "konum", "Konum", DataGridViewAutoSizeColumnMode.Fill, 100);
            ConfigureAutoSizeColumn(dgvBloklar, "kapasite", "Kapasite", DataGridViewAutoSizeColumnMode.AllCells, 96);
            ConfigureAutoSizeColumn(dgvBloklar, "yonetici_adi", "Sorumlu Yönetici", DataGridViewAutoSizeColumnMode.AllCells, 165);
            HideColumn(dgvBloklar, "yonetici_id");

            if (dgvBloklar.Rows.Count > 0)
            {
                int hedefIndex = 0;
                if (secilecekBlokId.HasValue)
                {
                    for (int i = 0; i < dgvBloklar.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dgvBloklar.Rows[i].Cells["blok_id"].Value) == secilecekBlokId.Value)
                        {
                            hedefIndex = i;
                            break;
                        }
                    }
                }

                SelectGridRow(dgvBloklar, hedefIndex, "blok_adi");
                _bloklarYukleniyor = false;
                SeciliBlokuFormaAktar(dgvBloklar.Rows[hedefIndex]);
            }
            else
            {
                _bloklarYukleniyor = false;
                BlokFormunuTemizle();
                ParkYerleriniYukle(null);
            }
        }
        catch (Exception ex)
        {
            _bloklarYukleniyor = false;
            HataMesajiGoster("Bloklar yüklenirken hata oluştu.", ex);
        }
    }

    private void DgvBloklar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_bloklarYukleniyor || dgvBloklar.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliBlokuFormaAktar(dgvBloklar.SelectedRows[0]);
    }

    private void SeciliBlokuFormaAktar(DataGridViewRow row)
    {
        _seciliBlokId = Convert.ToInt32(row.Cells["blok_id"].Value);
        _seciliBlokAdi = Convert.ToString(row.Cells["blok_adi"].Value) ?? string.Empty;

        txtBlokAdi.Text = _seciliBlokAdi;
        txtBlokKonum.Text = row.Cells["konum"].Value == DBNull.Value
            ? string.Empty
            : Convert.ToString(row.Cells["konum"].Value) ?? string.Empty;

        int kapasite = Convert.ToInt32(row.Cells["kapasite"].Value);
        nudBlokKapasite.Value = Math.Clamp(kapasite, (int)nudBlokKapasite.Minimum, (int)nudBlokKapasite.Maximum);
        lblBlokSecimDurum.Text = $"Seçili Blok: #{_seciliBlokId} ({_seciliBlokAdi})";

        lblParkFormBaslik.Text = $"Park Yerleri — {_seciliBlokAdi}";
        ParkYerleriniYukle(_seciliBlokId);
    }

    private void BlokFormunuTemizle()
    {
        _seciliBlokId = null;
        _seciliBlokAdi = null;
        txtBlokAdi.Clear();
        txtBlokKonum.Clear();
        nudBlokKapasite.Value = 50;
        lblBlokSecimDurum.Text = "Yeni kayıt modu";
        lblParkFormBaslik.Text = "Park Yerleri — Blok Seçin";
        dgvBloklar.ClearSelection();
    }

    private void BtnBlokTemizle_Click(object? sender, EventArgs e)
    {
        BlokFormunuTemizle();
        ParkYerleriniYukle(null);
        txtBlokAdi.Focus();
    }

    private void BtnBlokYenile_Click(object? sender, EventArgs e) => BloklariYukle(_seciliBlokId);

    private void BtnBlokEkle_Click(object? sender, EventArgs e)
    {
        string blokAdi = txtBlokAdi.Text.Trim();
        string konum = txtBlokKonum.Text.Trim();
        int kapasite = (int)nudBlokKapasite.Value;

        if (string.IsNullOrWhiteSpace(blokAdi))
        {
            UyariMesajiGoster("Blok adı boş bırakılamaz.");
            txtBlokAdi.Focus();
            return;
        }

        try
        {
            const string sql = """
                INSERT INTO Blok (yonetici_id, blok_adi, konum, kapasite)
                VALUES (@yonetici_id, @blok_adi, @konum, @kapasite)
                RETURNING blok_id;
                """;

            object? yeniId = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@yonetici_id", _yonetici.KullaniciId),
                DbHelper.Param("@blok_adi", blokAdi),
                DbHelper.Param("@konum", string.IsNullOrWhiteSpace(konum) ? null : konum),
                DbHelper.Param("@kapasite", kapasite));

            int? secilecekId = yeniId is null ? null : Convert.ToInt32(yeniId);
            BloklariYukle(secilecekId);
            UygunParkYerleriniYukle();
            BilgiMesajiGoster($"'{blokAdi}' bloğu başarıyla eklendi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Blok eklenemedi.", ex);
        }
    }

    private void BtnBlokGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliBlokId.HasValue)
        {
            UyariMesajiGoster("Güncellemek için önce listeden bir blok seçin.");
            return;
        }

        string blokAdi = txtBlokAdi.Text.Trim();
        string konum = txtBlokKonum.Text.Trim();
        int kapasite = (int)nudBlokKapasite.Value;

        if (string.IsNullOrWhiteSpace(blokAdi))
        {
            UyariMesajiGoster("Blok adı boş bırakılamaz.");
            return;
        }

        try
        {
            const string sql = """
                UPDATE Blok
                SET blok_adi = @blok_adi,
                    konum = @konum,
                    kapasite = @kapasite,
                    yonetici_id = @yonetici_id
                WHERE blok_id = @blok_id;
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@blok_adi", blokAdi),
                DbHelper.Param("@konum", string.IsNullOrWhiteSpace(konum) ? null : konum),
                DbHelper.Param("@kapasite", kapasite),
                DbHelper.Param("@yonetici_id", _yonetici.KullaniciId),
                DbHelper.Param("@blok_id", _seciliBlokId.Value));

            if (etkilenen > 0)
            {
                BloklariYukle(_seciliBlokId);
                UygunParkYerleriniYukle();
                BilgiMesajiGoster("Blok bilgileri güncellendi.");
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Blok güncellenemedi.", ex);
        }
    }

    private void BtnBlokSil_Click(object? sender, EventArgs e)
    {
        if (!_seciliBlokId.HasValue)
        {
            UyariMesajiGoster("Silmek için önce listeden bir blok seçin.");
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{_seciliBlokAdi}' bloğunu ve bu bloğa bağlı park yerlerini silmek istediğinize emin misiniz?",
            "Blok Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            const string sql = "DELETE FROM Blok WHERE blok_id = @blok_id;";
            DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@blok_id", _seciliBlokId.Value));

            BloklariYukle();
            UygunParkYerleriniYukle();
            BilgiMesajiGoster("Blok silindi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Blok silinemedi.", ex);
        }
    }

    // --- Park Yeri CRUD ---

    private void ParkYerleriniYukle(int? blokId, int? secilecekParkYeriId = null)
    {
        try
        {
            _parkYerleriYukleniyor = true;

            if (!blokId.HasValue)
            {
                dgvParkYerleri.DataSource = null;
                ParkFormunuTemizle();
                _parkYerleriYukleniyor = false;
                return;
            }

            const string sql = """
                SELECT park_yeri_id, blok_id, yer_no, kat_no, yer_tipi, durum
                FROM ParkYeri
                WHERE blok_id = @blok_id
                ORDER BY kat_no ASC, yer_no ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql, DbHelper.Param("@blok_id", blokId.Value));
            dgvParkYerleri.DataSource = dt;

            SetColumnHeader(dgvParkYerleri, "park_yeri_id", "ID", 54);
            HideColumn(dgvParkYerleri, "blok_id");
            SetColumnHeader(dgvParkYerleri, "yer_no", "Yer No", 95);
            SetColumnHeader(dgvParkYerleri, "kat_no", "Kat", 64);
            SetColumnHeader(dgvParkYerleri, "yer_tipi", "Yer Tipi", 110);
            SetColumnHeader(dgvParkYerleri, "durum", "Durum", 100);

            if (dgvParkYerleri.Rows.Count > 0)
            {
                int hedefIndex = 0;
                if (secilecekParkYeriId.HasValue)
                {
                    for (int i = 0; i < dgvParkYerleri.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dgvParkYerleri.Rows[i].Cells["park_yeri_id"].Value) == secilecekParkYeriId.Value)
                        {
                            hedefIndex = i;
                            break;
                        }
                    }
                }

                SelectGridRow(dgvParkYerleri, hedefIndex, "yer_no");
                _parkYerleriYukleniyor = false;
                SeciliParkYeriniFormaAktar(dgvParkYerleri.Rows[hedefIndex]);
            }
            else
            {
                _parkYerleriYukleniyor = false;
                ParkFormunuTemizle();
            }
        }
        catch (Exception ex)
        {
            _parkYerleriYukleniyor = false;
            HataMesajiGoster("Park yerleri yüklenirken hata oluştu.", ex);
        }
    }

    private void DgvParkYerleri_SelectionChanged(object? sender, EventArgs e)
    {
        if (_parkYerleriYukleniyor || dgvParkYerleri.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliParkYeriniFormaAktar(dgvParkYerleri.SelectedRows[0]);
    }

    private void SeciliParkYeriniFormaAktar(DataGridViewRow row)
    {
        _seciliParkYeriId = Convert.ToInt32(row.Cells["park_yeri_id"].Value);
        txtYerNo.Text = Convert.ToString(row.Cells["yer_no"].Value) ?? string.Empty;

        int katNo = Convert.ToInt32(row.Cells["kat_no"].Value);
        nudKatNo.Value = Math.Clamp(katNo, (int)nudKatNo.Minimum, (int)nudKatNo.Maximum);

        string yerTipi = Convert.ToString(row.Cells["yer_tipi"].Value) ?? "Standart";
        int tipIndex = cmbYerTipi.FindStringExact(yerTipi);
        cmbYerTipi.SelectedIndex = tipIndex >= 0 ? tipIndex : 0;

        _seciliParkYeriMevcutDurum = Convert.ToString(row.Cells["durum"].Value) ?? "Bos";
        int durumIndex = cmbParkDurum.FindStringExact(_seciliParkYeriMevcutDurum);
        cmbParkDurum.SelectedIndex = durumIndex >= 0 ? durumIndex : 0;
    }

    private void DgvParkYerleri_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle is null ||
            dgvParkYerleri.Columns[e.ColumnIndex].Name != "durum" || e.Value is null)
        {
            return;
        }

        string durum = e.Value.ToString() ?? string.Empty;
        e.CellStyle.Font = BoldStatusFont;
        e.CellStyle.ForeColor = durum switch
        {
            "Bos" => Color.FromArgb(5, 150, 105),
            "Dolu" => Color.FromArgb(220, 38, 38),
            "Rezerve" => Color.FromArgb(37, 99, 235),
            "Bakimda" => Color.FromArgb(217, 119, 6),
            _ => Color.FromArgb(15, 23, 42)
        };
    }

    private void ParkFormunuTemizle()
    {
        _seciliParkYeriId = null;
        _seciliParkYeriMevcutDurum = null;
        txtYerNo.Clear();
        nudKatNo.Value = 0;
        cmbYerTipi.SelectedIndex = 0;
        cmbParkDurum.SelectedIndex = 0;
        dgvParkYerleri.ClearSelection();
    }

    private void BtnParkTemizle_Click(object? sender, EventArgs e)
    {
        ParkFormunuTemizle();
        txtYerNo.Focus();
    }

    private void BtnParkEkle_Click(object? sender, EventArgs e)
    {
        if (!_seciliBlokId.HasValue)
        {
            UyariMesajiGoster("Park yeri eklemek için önce sol listeden bir blok seçin.");
            return;
        }

        string yerNo = txtYerNo.Text.Trim().ToUpperInvariant();
        int katNo = (int)nudKatNo.Value;
        string yerTipi = cmbYerTipi.SelectedItem?.ToString() ?? "Standart";
        string durum = cmbParkDurum.SelectedItem?.ToString() ?? "Bos";

        if (string.IsNullOrWhiteSpace(yerNo))
        {
            UyariMesajiGoster("Park yeri numarası (Yer No) boş bırakılamaz.");
            txtYerNo.Focus();
            return;
        }

        try
        {
            const string sql = """
                INSERT INTO ParkYeri (blok_id, yer_no, kat_no, yer_tipi, durum)
                VALUES (@blok_id, @yer_no, @kat_no, @yer_tipi, @durum)
                RETURNING park_yeri_id;
                """;

            object? yeniId = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@blok_id", _seciliBlokId.Value),
                DbHelper.Param("@yer_no", yerNo),
                DbHelper.Param("@kat_no", katNo),
                DbHelper.Param("@yer_tipi", yerTipi),
                DbHelper.Param("@durum", durum));

            int? secilecekId = yeniId is null ? null : Convert.ToInt32(yeniId);
            ParkYerleriniYukle(_seciliBlokId, secilecekId);
            UygunParkYerleriniYukle();
            BilgiMesajiGoster($"'{yerNo}' park yeri eklendi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Park yeri eklenemedi.", ex);
        }
    }

    private void BtnParkGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliBlokId.HasValue || !_seciliParkYeriId.HasValue)
        {
            UyariMesajiGoster("Güncellemek için önce bir park yeri seçin.");
            return;
        }

        if (_seciliParkYeriMevcutDurum is "Dolu" or "Rezerve")
        {
            UyariMesajiGoster(
                $"Bu park yeri şu an '{_seciliParkYeriMevcutDurum}' durumundadır.\n" +
                "Aktif araç veya abonelik bulunan park yerlerinin durumu manuel olarak Bos/Bakimda yapılamaz.");
            return;
        }

        string yerNo = txtYerNo.Text.Trim().ToUpperInvariant();
        int katNo = (int)nudKatNo.Value;
        string yerTipi = cmbYerTipi.SelectedItem?.ToString() ?? "Standart";
        string yeniDurum = cmbParkDurum.SelectedItem?.ToString() ?? "Bos";

        if (string.IsNullOrWhiteSpace(yerNo))
        {
            UyariMesajiGoster("Yer No boş bırakılamaz.");
            return;
        }

        try
        {
            const string sql = """
                UPDATE ParkYeri
                SET yer_no = @yer_no,
                    kat_no = @kat_no,
                    yer_tipi = @yer_tipi,
                    durum = @durum
                WHERE park_yeri_id = @park_yeri_id
                  AND durum IN ('Bos', 'Bakimda');
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@yer_no", yerNo),
                DbHelper.Param("@kat_no", katNo),
                DbHelper.Param("@yer_tipi", yerTipi),
                DbHelper.Param("@durum", yeniDurum),
                DbHelper.Param("@park_yeri_id", _seciliParkYeriId.Value));

            if (etkilenen == 0)
            {
                UyariMesajiGoster("Park yeri durumu güncel değil veya Dolu/Rezerve durumuna geçmiş. Liste yenileniyor.");
            }
            else
            {
                BilgiMesajiGoster($"Park yeri güncellendi (Durum: {yeniDurum}).");
            }

            ParkYerleriniYukle(_seciliBlokId, _seciliParkYeriId);
            UygunParkYerleriniYukle();
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Park yeri güncellenemedi.", ex);
        }
    }

    private void BtnParkSil_Click(object? sender, EventArgs e)
    {
        if (!_seciliBlokId.HasValue || !_seciliParkYeriId.HasValue)
        {
            UyariMesajiGoster("Silmek için önce bir park yeri seçin.");
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{txtYerNo.Text.Trim()}' numaralı park yerini silmek istediğinize emin misiniz?",
            "Park Yeri Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            const string sql = "DELETE FROM ParkYeri WHERE park_yeri_id = @park_yeri_id;";
            DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@park_yeri_id", _seciliParkYeriId.Value));

            ParkYerleriniYukle(_seciliBlokId);
            UygunParkYerleriniYukle();
            BilgiMesajiGoster("Park yeri silindi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Park yeri silinemedi.", ex);
        }
    }

    // =========================================================================
    // 2. SEKME — ABONELİK PAKETLERİ YÖNETİMİ
    // =========================================================================

    private void PaketleriYukle(int? secilecekPaketId = null)
    {
        try
        {
            _paketlerYukleniyor = true;

            const string sql = """
                SELECT paket_id, paket_adi, sure_tipi, sure_ay, ucret, aciklama, aktif_mi
                FROM AbonelikPaketi
                ORDER BY paket_id ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            dgvPaketler.DataSource = dt;

            SetColumnHeader(dgvPaketler, "paket_id", "ID", 60);
            SetColumnHeader(dgvPaketler, "paket_adi", "Paket Adı", 190);
            SetColumnHeader(dgvPaketler, "sure_tipi", "Süre Tipi", 100);
            SetColumnHeader(dgvPaketler, "sure_ay", "Süre (Ay)", 90);
            SetColumnHeader(dgvPaketler, "ucret", "Ücret (₺)", 110);
            SetColumnHeader(dgvPaketler, "aciklama", "Açıklama");
            SetColumnHeader(dgvPaketler, "aktif_mi", "Aktif", 75);

            if (dgvPaketler.Columns["ucret"] is not null)
            {
                dgvPaketler.Columns["ucret"]!.DefaultCellStyle.Format = "N2";
                dgvPaketler.Columns["ucret"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvPaketler.Rows.Count > 0)
            {
                int hedefIndex = 0;
                if (secilecekPaketId.HasValue)
                {
                    for (int i = 0; i < dgvPaketler.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dgvPaketler.Rows[i].Cells["paket_id"].Value) == secilecekPaketId.Value)
                        {
                            hedefIndex = i;
                            break;
                        }
                    }
                }

                SelectGridRow(dgvPaketler, hedefIndex, "paket_adi");
                _paketlerYukleniyor = false;
                SeciliPaketiFormaAktar(dgvPaketler.Rows[hedefIndex]);
            }
            else
            {
                _paketlerYukleniyor = false;
                PaketFormunuTemizle();
            }
        }
        catch (Exception ex)
        {
            _paketlerYukleniyor = false;
            HataMesajiGoster("Abonelik paketleri yüklenirken hata oluştu.", ex);
        }
    }

    private void DgvPaketler_SelectionChanged(object? sender, EventArgs e)
    {
        if (_paketlerYukleniyor || dgvPaketler.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliPaketiFormaAktar(dgvPaketler.SelectedRows[0]);
    }

    private void SeciliPaketiFormaAktar(DataGridViewRow row)
    {
        _seciliPaketId = Convert.ToInt32(row.Cells["paket_id"].Value);
        txtPaketAdi.Text = Convert.ToString(row.Cells["paket_adi"].Value) ?? string.Empty;

        string sureTipi = Convert.ToString(row.Cells["sure_tipi"].Value) ?? "Aylik";
        int tipIdx = cmbSureTipi.FindStringExact(sureTipi);
        cmbSureTipi.SelectedIndex = tipIdx >= 0 ? tipIdx : 0;

        int sureAy = Convert.ToInt32(row.Cells["sure_ay"].Value);
        nudSureAy.Value = Math.Clamp(sureAy, (int)nudSureAy.Minimum, (int)nudSureAy.Maximum);

        decimal ucret = Convert.ToDecimal(row.Cells["ucret"].Value);
        nudPaketUcret.Value = Math.Clamp(ucret, nudPaketUcret.Minimum, nudPaketUcret.Maximum);

        txtPaketAciklama.Text = row.Cells["aciklama"].Value == DBNull.Value
            ? string.Empty
            : Convert.ToString(row.Cells["aciklama"].Value) ?? string.Empty;

        chkPaketAktif.Checked = row.Cells["aktif_mi"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["aktif_mi"].Value);
        lblPaketSecimDurum.Text = $"Seçili Paket: #{_seciliPaketId} ({txtPaketAdi.Text})";
    }

    private void CmbSureTipi_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_paketlerYukleniyor || _seciliPaketId.HasValue)
        {
            return;
        }

        string seciliTip = cmbSureTipi.SelectedItem?.ToString() ?? "Aylik";
        nudSureAy.Value = seciliTip == "Yillik" ? 12 : 1;
    }

    private void PaketFormunuTemizle()
    {
        _seciliPaketId = null;
        txtPaketAdi.Clear();
        cmbSureTipi.SelectedIndex = 0;
        nudSureAy.Value = 1;
        nudPaketUcret.Value = 1000;
        txtPaketAciklama.Clear();
        chkPaketAktif.Checked = true;
        lblPaketSecimDurum.Text = "Yeni paket ekleme modu";
        dgvPaketler.ClearSelection();
    }

    private void BtnPaketTemizle_Click(object? sender, EventArgs e)
    {
        PaketFormunuTemizle();
        txtPaketAdi.Focus();
    }

    private void BtnPaketYenile_Click(object? sender, EventArgs e) => PaketleriYukle(_seciliPaketId);

    private void BtnPaketEkle_Click(object? sender, EventArgs e)
    {
        string paketAdi = txtPaketAdi.Text.Trim();
        string sureTipi = cmbSureTipi.SelectedItem?.ToString() ?? "Aylik";
        int sureAy = (int)nudSureAy.Value;
        decimal ucret = nudPaketUcret.Value;
        string aciklama = txtPaketAciklama.Text.Trim();
        bool aktifMi = chkPaketAktif.Checked;

        if (string.IsNullOrWhiteSpace(paketAdi))
        {
            UyariMesajiGoster("Paket adı boş bırakılamaz.");
            txtPaketAdi.Focus();
            return;
        }

        try
        {
            const string sql = """
                INSERT INTO AbonelikPaketi (paket_adi, sure_tipi, sure_ay, ucret, aciklama, aktif_mi)
                VALUES (@paket_adi, @sure_tipi, @sure_ay, @ucret, @aciklama, @aktif_mi)
                RETURNING paket_id;
                """;

            object? yeniId = DbHelper.ExecuteScalar(
                sql,
                DbHelper.Param("@paket_adi", paketAdi),
                DbHelper.Param("@sure_tipi", sureTipi),
                DbHelper.Param("@sure_ay", sureAy),
                DbHelper.Param("@ucret", ucret),
                DbHelper.Param("@aciklama", string.IsNullOrWhiteSpace(aciklama) ? null : aciklama),
                DbHelper.Param("@aktif_mi", aktifMi));

            int? secilecekId = yeniId is null ? null : Convert.ToInt32(yeniId);
            PaketleriYukle(secilecekId);
            BilgiMesajiGoster($"'{paketAdi}' paketi eklendi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik paketi eklenemedi.", ex);
        }
    }

    private void BtnPaketGuncelle_Click(object? sender, EventArgs e)
    {
        if (!_seciliPaketId.HasValue)
        {
            UyariMesajiGoster("Güncellemek için önce listeden bir paket seçin.");
            return;
        }

        string paketAdi = txtPaketAdi.Text.Trim();
        string sureTipi = cmbSureTipi.SelectedItem?.ToString() ?? "Aylik";
        int sureAy = (int)nudSureAy.Value;
        decimal ucret = nudPaketUcret.Value;
        string aciklama = txtPaketAciklama.Text.Trim();
        bool aktifMi = chkPaketAktif.Checked;

        if (string.IsNullOrWhiteSpace(paketAdi))
        {
            UyariMesajiGoster("Paket adı boş bırakılamaz.");
            return;
        }

        try
        {
            const string sql = """
                UPDATE AbonelikPaketi
                SET paket_adi = @paket_adi,
                    sure_tipi = @sure_tipi,
                    sure_ay = @sure_ay,
                    ucret = @ucret,
                    aciklama = @aciklama,
                    aktif_mi = @aktif_mi
                WHERE paket_id = @paket_id;
                """;

            DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@paket_adi", paketAdi),
                DbHelper.Param("@sure_tipi", sureTipi),
                DbHelper.Param("@sure_ay", sureAy),
                DbHelper.Param("@ucret", ucret),
                DbHelper.Param("@aciklama", string.IsNullOrWhiteSpace(aciklama) ? null : aciklama),
                DbHelper.Param("@aktif_mi", aktifMi),
                DbHelper.Param("@paket_id", _seciliPaketId.Value));

            PaketleriYukle(_seciliPaketId);
            BilgiMesajiGoster("Abonelik paketi güncellendi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik paketi güncellenemedi.", ex);
        }
    }

    private void BtnPaketSil_Click(object? sender, EventArgs e)
    {
        if (!_seciliPaketId.HasValue)
        {
            UyariMesajiGoster("Silmek için önce listeden bir paket seçin.");
            return;
        }

        DialogResult onay = MessageBox.Show(
            $"'{txtPaketAdi.Text.Trim()}' paketini silmek istediğinize emin misiniz?",
            "Paket Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            const string sql = "DELETE FROM AbonelikPaketi WHERE paket_id = @paket_id;";
            DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@paket_id", _seciliPaketId.Value));

            PaketleriYukle();
            BilgiMesajiGoster("Abonelik paketi silindi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik paketi silinemedi.", ex);
        }
    }

    // =========================================================================
    // 3. SEKME — ABONELİK BAŞVURU ONAYI
    // =========================================================================

    private void BekleyenBasvurulariYukle()
    {
        try
        {
            _basvurularYukleniyor = true;

            const string sql = """
                SELECT
                    ab.basvuru_id,
                    m.ad || ' ' || m.soyad AS musteri_adi,
                    a.plaka,
                    p.paket_adi,
                    p.sure_tipi,
                    p.ucret,
                    COALESCE(b.blok_adi, 'Fark Etmez') AS tercih_blok,
                    ab.basvuru_tarihi,
                    ab.durum
                FROM AbonelikBasvurusu ab
                INNER JOIN Musteri m ON m.musteri_id = ab.musteri_id
                INNER JOIN Arac a ON a.arac_id = ab.arac_id
                INNER JOIN AbonelikPaketi p ON p.paket_id = ab.paket_id
                LEFT JOIN Blok b ON b.blok_id = ab.tercih_blok_id
                WHERE ab.durum = 'Beklemede'
                ORDER BY ab.basvuru_tarihi ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            dgvBasvurular.DataSource = dt;

            SetColumnHeader(dgvBasvurular, "basvuru_id", "Başvuru ID", 90);
            SetColumnHeader(dgvBasvurular, "musteri_adi", "Müşteri Adı", 170);
            SetColumnHeader(dgvBasvurular, "plaka", "Araç Plakası", 115);
            SetColumnHeader(dgvBasvurular, "paket_adi", "Paket Adı", 170);
            SetColumnHeader(dgvBasvurular, "sure_tipi", "Süre Tipi", 90);
            SetColumnHeader(dgvBasvurular, "ucret", "Ücret (₺)", 100);
            SetColumnHeader(dgvBasvurular, "tercih_blok", "Tercih Edilen Blok", 130);
            SetColumnHeader(dgvBasvurular, "basvuru_tarihi", "Başvuru Tarihi", 145);
            SetColumnHeader(dgvBasvurular, "durum", "Durum", 95);

            if (dgvBasvurular.Columns["ucret"] is not null)
            {
                dgvBasvurular.Columns["ucret"]!.DefaultCellStyle.Format = "N2";
                dgvBasvurular.Columns["ucret"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvBasvurular.Columns["basvuru_tarihi"] is not null)
            {
                dgvBasvurular.Columns["basvuru_tarihi"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }

            if (dgvBasvurular.Rows.Count > 0)
            {
                SelectGridRow(dgvBasvurular, 0, "musteri_adi");
                _basvurularYukleniyor = false;
                SeciliBasvuruyuGuncelle(dgvBasvurular.Rows[0]);
            }
            else
            {
                _basvurularYukleniyor = false;
                _seciliBasvuruId = null;
                lblSeciliBasvuru.Text = "Beklemede olan abonelik başvurusu bulunmamaktadır.";
            }
        }
        catch (Exception ex)
        {
            _basvurularYukleniyor = false;
            HataMesajiGoster("Abonelik başvuruları yüklenirken hata oluştu.", ex);
        }
    }

    private void DgvBasvurular_SelectionChanged(object? sender, EventArgs e)
    {
        if (_basvurularYukleniyor || dgvBasvurular.SelectedRows.Count == 0)
        {
            return;
        }

        SeciliBasvuruyuGuncelle(dgvBasvurular.SelectedRows[0]);
    }

    private void SeciliBasvuruyuGuncelle(DataGridViewRow row)
    {
        _seciliBasvuruId = Convert.ToInt32(row.Cells["basvuru_id"].Value);
        string musteri = Convert.ToString(row.Cells["musteri_adi"].Value) ?? string.Empty;
        string plaka = Convert.ToString(row.Cells["plaka"].Value) ?? string.Empty;
        string paket = Convert.ToString(row.Cells["paket_adi"].Value) ?? string.Empty;
        string blok = Convert.ToString(row.Cells["tercih_blok"].Value) ?? string.Empty;

        lblSeciliBasvuru.Text = $"Seçili Başvuru #{_seciliBasvuruId}: {musteri}  |  Plaka: {plaka}  |  Paket: {paket}  |  Blok: {blok}";
    }

    private void BtnBasvuruYenile_Click(object? sender, EventArgs e) => BekleyenBasvurulariYukle();

    private void BtnBasvuruOnayla_Click(object? sender, EventArgs e)
    {
        if (!_seciliBasvuruId.HasValue)
        {
            UyariMesajiGoster("Onaylamak için listeden bekleyen bir başvuru seçin.");
            return;
        }

        int basvuruId = _seciliBasvuruId.Value;

        DialogResult onay = MessageBox.Show(
            $"#{basvuruId} numaralı başvuruyu onaylamak istiyor musunuz?\n\n" +
            "PostgreSQL trigger'ı otomatik olarak Abonelik kaydı oluşturacak ve uygun park yerini Rezerve yapacaktır.",
            "Başvuru Onay",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            // SADECE AbonelikBasvurusu güncellenir; Abonelik INSERT ve ParkYeri Rezerve işlemleri trg_basvuru_onay trigger'ı tarafından yapılır.
            const string sql = """
                UPDATE AbonelikBasvurusu
                SET durum = 'Onaylandi',
                    yonetici_id = @yonetici_id
                WHERE basvuru_id = @basvuru_id
                  AND durum = 'Beklemede';
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@yonetici_id", _yonetici.KullaniciId),
                DbHelper.Param("@basvuru_id", basvuruId));

            if (etkilenen == 0)
            {
                UyariMesajiGoster("Seçili başvuru zaten değerlendirilmiş veya bulunamadı.");
            }
            else
            {
                txtRedNedeni.Clear();
                BilgiMesajiGoster($"#{basvuruId} numaralı başvuru onaylandı. Abonelik oluşturuldu ve park yeri rezerve edildi.");
            }

            BekleyenBasvurulariYukle();
            ParkYerleriniYukle(_seciliBlokId);
            UygunParkYerleriniYukle();
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Başvuru onaylanamadı.", ex);
        }
    }

    private void BtnBasvuruReddet_Click(object? sender, EventArgs e)
    {
        if (!_seciliBasvuruId.HasValue)
        {
            UyariMesajiGoster("Reddetmek için listeden bekleyen bir başvuru seçin.");
            return;
        }

        string redNedeni = txtRedNedeni.Text.Trim();
        if (string.IsNullOrWhiteSpace(redNedeni))
        {
            UyariMesajiGoster("Lütfen başvuruyu reddetme nedenini yazın.");
            txtRedNedeni.Focus();
            return;
        }

        int basvuruId = _seciliBasvuruId.Value;

        try
        {
            const string sql = """
                UPDATE AbonelikBasvurusu
                SET durum = 'Reddedildi',
                    yonetici_id = @yonetici_id,
                    red_nedeni = @red_nedeni
                WHERE basvuru_id = @basvuru_id
                  AND durum = 'Beklemede';
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                sql,
                DbHelper.Param("@yonetici_id", _yonetici.KullaniciId),
                DbHelper.Param("@red_nedeni", redNedeni),
                DbHelper.Param("@basvuru_id", basvuruId));

            if (etkilenen == 0)
            {
                UyariMesajiGoster("Seçili başvuru zaten değerlendirilmiş veya bulunamadı.");
            }
            else
            {
                txtRedNedeni.Clear();
                BilgiMesajiGoster($"#{basvuruId} numaralı başvuru reddedildi.");
            }

            BekleyenBasvurulariYukle();
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Başvuru reddedilemedi.", ex);
        }
    }

    // =========================================================================
    // 4. SEKME — ANLIK ARAÇ GİRİŞ-ÇIKIŞ
    // =========================================================================

    private void GirisCikisVerileriniYukle()
    {
        KayitliAraclariYukle();
        UygunParkYerleriniYukle();
        AktifAraclariYukle();
    }

    private void KayitliAraclariYukle()
    {
        try
        {
            _kayitliAraclarYukleniyor = true;

            int? oncekiSeciliAracId = SeciliKayitliAracIdGetir();

            const string sql = """
                SELECT
                    a.arac_id,
                    a.plaka,
                    a.plaka || ' — ' || m.ad || ' ' || m.soyad ||
                        COALESCE(' (' || NULLIF(TRIM(COALESCE(a.marka, '') || ' ' || COALESCE(a.model, '')), '') || ')', '') AS gorunum
                FROM Arac a
                INNER JOIN Musteri m ON m.musteri_id = a.musteri_id
                ORDER BY a.plaka ASC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            cmbKayitliArac.DataSource = dt;
            cmbKayitliArac.DisplayMember = "gorunum";
            cmbKayitliArac.ValueMember = "arac_id";

            if (oncekiSeciliAracId.HasValue && dt.Rows.Count > 0)
            {
                cmbKayitliArac.SelectedValue = oncekiSeciliAracId.Value;
            }

            _kayitliAraclarYukleniyor = false;
        }
        catch (Exception ex)
        {
            _kayitliAraclarYukleniyor = false;
            HataMesajiGoster("Kayıtlı araç listesi yüklenemedi.", ex);
        }
    }

    private int? SeciliKayitliAracIdGetir()
    {
        if (!rbKayitliArac.Checked || cmbKayitliArac.SelectedItem is not DataRowView drv)
        {
            return null;
        }

        return Convert.ToInt32(drv["arac_id"]);
    }

    private string? SeciliKayitliAracPlakaGetir()
    {
        if (!rbKayitliArac.Checked || cmbKayitliArac.SelectedItem is not DataRowView drv)
        {
            return null;
        }

        return Convert.ToString(drv["plaka"]);
    }

    private void UygunParkYerleriniYukle()
    {
        try
        {
            int? aracId = SeciliKayitliAracIdGetir();
            DataTable dt;

            if (aracId.HasValue)
            {
                const string sqlKayitli = """
                    SELECT
                        py.park_yeri_id,
                        bl.blok_adi || ' - ' || py.yer_no ||
                            ' (Kat ' || py.kat_no || ', ' || py.yer_tipi || ') [' ||
                            CASE WHEN py.durum = 'Rezerve' THEN 'Aktif Abone Rezerve' ELSE py.durum END || ']' AS gorunum
                    FROM ParkYeri py
                    INNER JOIN Blok bl ON bl.blok_id = py.blok_id
                    WHERE py.durum = 'Bos'
                       OR (
                           py.durum = 'Rezerve'
                           AND EXISTS (
                               SELECT 1
                               FROM Abonelik ab
                               INNER JOIN AbonelikBasvurusu abv ON abv.basvuru_id = ab.basvuru_id
                               WHERE ab.park_yeri_id = py.park_yeri_id
                                 AND abv.arac_id = @arac_id
                                 AND ab.durum = 'Aktif'
                           )
                       )
                    ORDER BY CASE WHEN py.durum = 'Rezerve' THEN 0 ELSE 1 END,
                             bl.blok_adi ASC, py.kat_no ASC, py.yer_no ASC;
                    """;

                dt = DbHelper.ExecuteQuery(sqlKayitli, DbHelper.Param("@arac_id", aracId.Value, NpgsqlDbType.Integer));
            }
            else
            {
                const string sqlMisafir = """
                    SELECT
                        py.park_yeri_id,
                        bl.blok_adi || ' - ' || py.yer_no ||
                            ' (Kat ' || py.kat_no || ', ' || py.yer_tipi || ') [' || py.durum || ']' AS gorunum
                    FROM ParkYeri py
                    INNER JOIN Blok bl ON bl.blok_id = py.blok_id
                    WHERE py.durum = 'Bos'
                    ORDER BY bl.blok_adi ASC, py.kat_no ASC, py.yer_no ASC;
                    """;

                dt = DbHelper.ExecuteQuery(sqlMisafir);
            }

            cmbUygunParkYeri.DataSource = dt;
            cmbUygunParkYeri.DisplayMember = "gorunum";
            cmbUygunParkYeri.ValueMember = "park_yeri_id";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Uygun park yerleri yüklenemedi.", ex);
        }
    }

    private void AktifAraclariYukle()
    {
        try
        {
            const string sql = """
                SELECT
                    g.hareket_id,
                    g.plaka,
                    CASE WHEN g.arac_id IS NULL THEN 'Misafir' ELSE m.ad || ' ' || m.soyad END AS arac_sahibi,
                    bl.blok_adi,
                    py.yer_no,
                    py.kat_no,
                    g.giris_zamani,
                    y.ad || ' ' || y.soyad AS giris_onaylayan
                FROM GirisCikisKaydi g
                INNER JOIN ParkYeri py ON py.park_yeri_id = g.park_yeri_id
                INNER JOIN Blok bl ON bl.blok_id = py.blok_id
                INNER JOIN OtoparkYoneticisi y ON y.yonetici_id = g.giris_onaylayan_id
                LEFT JOIN Arac a ON a.arac_id = g.arac_id
                LEFT JOIN Musteri m ON m.musteri_id = a.musteri_id
                WHERE g.cikis_zamani IS NULL
                ORDER BY g.giris_zamani DESC;
                """;

            DataTable dt = DbHelper.ExecuteQuery(sql);
            dgvAktifAraclar.DataSource = dt;

            SetColumnHeader(dgvAktifAraclar, "hareket_id", "Hareket ID", 88);
            SetColumnHeader(dgvAktifAraclar, "plaka", "Plaka", 115);
            SetColumnHeader(dgvAktifAraclar, "arac_sahibi", "Araç Sahibi", 170);
            SetColumnHeader(dgvAktifAraclar, "blok_adi", "Blok", 105);
            SetColumnHeader(dgvAktifAraclar, "yer_no", "Yer No", 90);
            SetColumnHeader(dgvAktifAraclar, "kat_no", "Kat", 64);
            SetColumnHeader(dgvAktifAraclar, "giris_zamani", "Giriş Zamanı", 155);
            SetColumnHeader(dgvAktifAraclar, "giris_onaylayan", "Giriş Onaylayan", 155);

            if (dgvAktifAraclar.Columns["giris_zamani"] is not null)
            {
                dgvAktifAraclar.Columns["giris_zamani"]!.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
            }

            lblAktifAracSayisi.Text = $"({dt.Rows.Count} aktif araç)";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("İçerideki aktif araçlar yüklenemedi.", ex);
        }
    }

    private void AracTipiDegisti(object? sender, EventArgs e)
    {
        bool kayitliMi = rbKayitliArac.Checked;
        cmbKayitliArac.Enabled = kayitliMi;
        txtMisafirPlaka.Enabled = !kayitliMi;

        if (!kayitliMi)
        {
            txtMisafirPlaka.Focus();
        }

        UygunParkYerleriniYukle();
    }

    private void CmbKayitliArac_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_kayitliAraclarYukleniyor)
        {
            return;
        }

        UygunParkYerleriniYukle();
    }

    private void BtnGirisCikisYenile_Click(object? sender, EventArgs e) => GirisCikisVerileriniYukle();

    private void BtnAracGiris_Click(object? sender, EventArgs e)
    {
        int? aracId = null;
        string plaka;

        if (rbKayitliArac.Checked)
        {
            aracId = SeciliKayitliAracIdGetir();
            plaka = DbHelper.NormalizePlaka(SeciliKayitliAracPlakaGetir() ?? string.Empty);

            if (!aracId.HasValue || string.IsNullOrWhiteSpace(plaka))
            {
                UyariMesajiGoster("Lütfen geçerli bir kayıtlı araç seçin.");
                return;
            }
        }
        else
        {
            plaka = DbHelper.NormalizePlaka(txtMisafirPlaka.Text);
            if (string.IsNullOrWhiteSpace(plaka))
            {
                UyariMesajiGoster("Lütfen misafir aracın plakasını girin.");
                txtMisafirPlaka.Focus();
                return;
            }
        }

        if (cmbUygunParkYeri.SelectedItem is not DataRowView seciliParkRow)
        {
            UyariMesajiGoster("Giriş için uygun park yeri bulunamadı.");
            return;
        }

        int parkYeriId = Convert.ToInt32(seciliParkRow["park_yeri_id"]);

        try
        {
            const string kontrolSql = """
                SELECT COUNT(*)
                FROM GirisCikisKaydi
                WHERE REGEXP_REPLACE(UPPER(plaka), '\s+', '', 'g') = @plaka
                  AND cikis_zamani IS NULL;
                """;

            long icerideSayisi = Convert.ToInt64(DbHelper.ExecuteScalar(kontrolSql, DbHelper.Param("@plaka", plaka)) ?? 0);
            if (icerideSayisi > 0)
            {
                UyariMesajiGoster($"'{plaka}' plakalı araç zaten otoparkta içeride görünüyor.");
                return;
            }

            // SADECE GirisCikisKaydi INSERT atılır; ParkYeri.durum = 'Dolu' güncellemesi trg_arac_giris_cikis trigger'ı tarafından yapılır.
            const string insertSql = """
                INSERT INTO GirisCikisKaydi (arac_id, park_yeri_id, giris_onaylayan_id, plaka)
                VALUES (@arac_id, @park_yeri_id, @giris_onaylayan_id, @plaka)
                RETURNING hareket_id;
                """;

            object? hareketId = DbHelper.ExecuteScalar(
                insertSql,
                DbHelper.Param("@arac_id", aracId, NpgsqlDbType.Integer),
                DbHelper.Param("@park_yeri_id", parkYeriId),
                DbHelper.Param("@giris_onaylayan_id", _yonetici.KullaniciId),
                DbHelper.Param("@plaka", plaka));

            txtMisafirPlaka.Clear();
            AktifAraclariYukle();
            UygunParkYerleriniYukle();
            ParkYerleriniYukle(_seciliBlokId);

            BilgiMesajiGoster($"'{plaka}' plakalı aracın girişi kaydedildi (Hareket #{hareketId}).");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Araç girişi kaydedilemedi.", ex);
        }
    }

    private void BtnAracCikis_Click(object? sender, EventArgs e)
    {
        if (dgvAktifAraclar.SelectedRows.Count == 0)
        {
            UyariMesajiGoster("Çıkış işlemi için listeden içerideki bir aracı seçin.");
            return;
        }

        DataGridViewRow row = dgvAktifAraclar.SelectedRows[0];
        int hareketId = Convert.ToInt32(row.Cells["hareket_id"].Value);
        string plaka = Convert.ToString(row.Cells["plaka"].Value) ?? string.Empty;
        string blokAdi = Convert.ToString(row.Cells["blok_adi"].Value) ?? string.Empty;
        string yerNo = Convert.ToString(row.Cells["yer_no"].Value) ?? string.Empty;

        DialogResult onay = MessageBox.Show(
            $"'{plaka}' plakalı aracın ({blokAdi} - {yerNo}) çıkışını onaylıyor musunuz?",
            "Araç Çıkış Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            // SADECE cikis_zamani ve cikis_onaylayan_id güncellenir; ücret ve park yeri durumu trg_arac_giris_cikis trigger'ı tarafından hesaplanır.
            const string updateSql = """
                UPDATE GirisCikisKaydi
                SET cikis_zamani = CURRENT_TIMESTAMP,
                    cikis_onaylayan_id = @cikis_onaylayan_id
                WHERE hareket_id = @hareket_id
                  AND cikis_zamani IS NULL;
                """;

            int etkilenen = DbHelper.ExecuteNonQuery(
                updateSql,
                DbHelper.Param("@cikis_onaylayan_id", _yonetici.KullaniciId),
                DbHelper.Param("@hareket_id", hareketId));

            if (etkilenen == 0)
            {
                UyariMesajiGoster("Bu kaydın çıkışı zaten yapılmış görünüyor.");
                AktifAraclariYukle();
                return;
            }

            const string sonucSql = """
                SELECT plaka, giris_zamani, cikis_zamani, ucret
                FROM GirisCikisKaydi
                WHERE hareket_id = @hareket_id;
                """;

            DataTable sonucDt = DbHelper.ExecuteQuery(sonucSql, DbHelper.Param("@hareket_id", hareketId));

            AktifAraclariYukle();
            UygunParkYerleriniYukle();
            ParkYerleriniYukle(_seciliBlokId);

            if (sonucDt.Rows.Count > 0)
            {
                DataRow r = sonucDt.Rows[0];
                DateTime girisZamani = Convert.ToDateTime(r["giris_zamani"]);
                DateTime cikisZamani = Convert.ToDateTime(r["cikis_zamani"]);
                decimal ucret = r["ucret"] == DBNull.Value ? 0m : Convert.ToDecimal(r["ucret"]);
                TimeSpan sure = cikisZamani - girisZamani;

                string ucretMetni = ucret == 0m
                    ? "0,00 ₺ (Aktif Abone — Ücretsiz)"
                    : $"{ucret:N2} ₺";

                BilgiMesajiGoster(
                    $"Araç çıkışı tamamlandı.\n\n" +
                    $"Plaka: {plaka}\n" +
                    $"Park Yeri: {blokAdi} - {yerNo}\n" +
                    $"Giriş: {girisZamani:dd.MM.yyyy HH:mm:ss}\n" +
                    $"Çıkış: {cikisZamani:dd.MM.yyyy HH:mm:ss}\n" +
                    $"Kalış Süresi: {(int)sure.TotalHours} saat {sure.Minutes} dk\n" +
                    $"Hesaplanan Ücret: {ucretMetni}");
            }
            else
            {
                BilgiMesajiGoster($"'{plaka}' plakalı aracın çıkışı tamamlandı.");
            }
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Araç çıkış işlemi tamamlanamadı.", ex);
        }
    }

    // =========================================================================
    // 5. SEKME — RAPORLAR VE BAKIM
    // =========================================================================

    private void BtnBlokDolulukRaporu_Click(object? sender, EventArgs e)
    {
        BlokDolulukRaporunuGoster();
    }

    private void BtnAbonelikDagilimRaporu_Click(object? sender, EventArgs e)
    {
        AbonelikDagilimRaporunuGoster();
    }

    private void BlokDolulukRaporunuGoster()
    {
        try
        {
            _aktifRapor = AktifRaporTuru.BlokDoluluk;
            DataTable dt = DbHelper.BlokDolulukRaporuGetir();
            dgvRapor.DataSource = dt;

            SetColumnHeader(dgvRapor, "blok_adi", "Blok Adı");
            SetColumnHeader(dgvRapor, "toplam_kapasite", "Toplam Kapasite");
            SetColumnHeader(dgvRapor, "tanimli_yer", "Tanımlı Park Yeri");
            SetColumnHeader(dgvRapor, "dolu_yer_sayisi", "Dolu");
            SetColumnHeader(dgvRapor, "rezerve_yer_sayisi", "Rezerve");
            SetColumnHeader(dgvRapor, "bos_yer_sayisi", "Boş");
            SetColumnHeader(dgvRapor, "doluluk_orani", "Doluluk Oranı (%)");

            if (dgvRapor.Columns["doluluk_orani"] is not null)
            {
                dgvRapor.Columns["doluluk_orani"]!.DefaultCellStyle.Format = "N2";
            }

            lblRaporSonucBaslik.Text = $"Blok Doluluk Raporu — {dt.Rows.Count} blok listelendi ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Blok doluluk raporu alınamadı.", ex);
        }
    }

    private void AbonelikDagilimRaporunuGoster()
    {
        try
        {
            _aktifRapor = AktifRaporTuru.AbonelikDagilim;
            DataTable dt = DbHelper.AbonelikDagilimRaporuGetir();
            dgvRapor.DataSource = dt;

            SetColumnHeader(dgvRapor, "paket_adi", "Paket Adı");
            SetColumnHeader(dgvRapor, "sure_tipi", "Süre Tipi");
            SetColumnHeader(dgvRapor, "aktif_abone_sayisi", "Aktif Abone Sayısı");
            SetColumnHeader(dgvRapor, "toplam_gelir", "Toplam Gelir (₺)");

            if (dgvRapor.Columns["toplam_gelir"] is not null)
            {
                dgvRapor.Columns["toplam_gelir"]!.DefaultCellStyle.Format = "N2";
                dgvRapor.Columns["toplam_gelir"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            lblRaporSonucBaslik.Text = $"Abonelik Dağılım Raporu — {dt.Rows.Count} paket listelendi ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Abonelik dağılım raporu alınamadı.", ex);
        }
    }

    private void BtnSuresiDolanGuncelle_Click(object? sender, EventArgs e)
    {
        try
        {
            DbHelper.SuresiDolanAbonelikleriGuncelle();

            ParkYerleriniYukle(_seciliBlokId);
            UygunParkYerleriniYukle();
            AktifRaporuYenile();

            BilgiMesajiGoster(
                "Süresi dolan abonelikler başarıyla güncellendi (sp_suresi_dolan_abonelikleri_guncelle).\n" +
                "Süresi biten aboneliklere ait rezerve park yerleri tekrar 'Bos' durumuna geçirildi.");
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Süresi dolan abonelikler güncellenemedi.", ex);
        }
    }

    private void AktifRaporuYenile()
    {
        if (_aktifRapor == AktifRaporTuru.BlokDoluluk)
        {
            BlokDolulukRaporunuGoster();
        }
        else if (_aktifRapor == AktifRaporTuru.AbonelikDagilim)
        {
            AbonelikDagilimRaporunuGoster();
        }
    }

    // =========================================================================
    // CANLI SALT OKUNUR SQL GÜNLÜĞÜ PANELİ
    // =========================================================================

    private void DbHelper_QueryExecuted(SqlLogEntry entry)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(new Action<SqlLogEntry>(SqlLogEkle), entry);
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
            return;
        }

        SqlLogEkle(entry);
    }

    private void SqlLogEkle(SqlLogEntry entry)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        _sqlLoglar.Add(entry);
        bool kirpildi = false;
        while (_sqlLoglar.Count > MaxSqlLogCount)
        {
            _sqlLoglar.RemoveAt(0);
            kirpildi = true;
        }

        string durumMetni = string.IsNullOrEmpty(entry.Hata)
            ? $"Son: {entry.Zaman:HH:mm:ss} ({entry.SureMs} ms, {entry.SatirSayisi ?? 0} satır)"
            : $"Son: {entry.Zaman:HH:mm:ss} ({entry.SureMs} ms — HATA)";
        lblSqlOzet.Text = $"{_sqlLoglar.Count} sorgu kaydedildi  |  {durumMetni}";

        if (!pnlSqlContainer.Visible)
        {
            return;
        }

        if (kirpildi)
        {
            SqlLogGorunumunuYenile();
        }
        else
        {
            SqlLogKaydiYaz(entry);
            rtbSqlLog.SelectionStart = rtbSqlLog.TextLength;
            rtbSqlLog.ScrollToCaret();
        }
    }

    private void SqlLogGorunumunuYenile()
    {
        rtbSqlLog.Clear();
        foreach (SqlLogEntry entry in _sqlLoglar)
        {
            SqlLogKaydiYaz(entry);
        }

        rtbSqlLog.SelectionStart = rtbSqlLog.TextLength;
        rtbSqlLog.ScrollToCaret();
    }

    private void SqlLogKaydiYaz(SqlLogEntry entry)
    {
        bool hatali = !string.IsNullOrEmpty(entry.Hata);
        string satirBilgi = hatali
            ? $"HATA: {entry.Hata!.Replace('\r', ' ').Replace('\n', ' ')}"
            : $"Satır: {entry.SatirSayisi ?? 0}";

        AppendColoredSqlText(
            $"[{entry.Zaman:HH:mm:ss.fff}]  Süre: {entry.SureMs} ms  |  {satirBilgi}{Environment.NewLine}",
            hatali ? Color.FromArgb(220, 38, 38) : Color.FromArgb(37, 99, 235));

        string temizSql = string.Join(
            Environment.NewLine,
            entry.Sql.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                     .Select(satir => "  " + satir.Trim()));

        AppendColoredSqlText(
            $"{temizSql}{Environment.NewLine}",
            Color.FromArgb(30, 41, 59));

        if (!string.IsNullOrWhiteSpace(entry.Parametreler))
        {
            AppendColoredSqlText(
                $"  Parametreler: {entry.Parametreler}{Environment.NewLine}",
                Color.FromArgb(15, 118, 110));
        }

        AppendColoredSqlText(
            "--------------------------------------------------------------------------------" + Environment.NewLine,
            Color.FromArgb(203, 213, 225));
    }

    private void AppendColoredSqlText(string text, Color color)
    {
        rtbSqlLog.SelectionStart = rtbSqlLog.TextLength;
        rtbSqlLog.SelectionLength = 0;
        rtbSqlLog.SelectionColor = color;
        rtbSqlLog.AppendText(text);
        rtbSqlLog.SelectionColor = rtbSqlLog.ForeColor;
    }

    private void BtnSqlToggle_Click(object? sender, EventArgs e)
    {
        bool acilacak = !pnlSqlContainer.Visible;

        SuspendLayout();
        try
        {
            if (acilacak)
            {
                int maksYukseklik = Math.Max(
                    splSqlPanel.MinSize,
                    ClientSize.Height - pnlHeader.Height - pnlSqlToggleBar.Height - splSqlPanel.Height - splSqlPanel.MinExtra);
                pnlSqlContainer.Height = Math.Clamp(pnlSqlContainer.Height, splSqlPanel.MinSize, maksYukseklik);
            }

            pnlSqlContainer.Visible = acilacak;
            splSqlPanel.Visible = acilacak;

            // Z-order hiyerarşisini her açılış/kapanışta garanti altında tut:
            // En altta toggle çubuğu -> üstünde SQL paneli -> hemen üstünde Splitter -> kalan üst alanda TabControl (Fill)
            pnlHeader.SendToBack();
            pnlSqlToggleBar.BringToFront();
            pnlSqlContainer.BringToFront();
            splSqlPanel.BringToFront();
            pnlBody.BringToFront();

            btnSqlToggle.Text = acilacak ? "▼  SQL Gizle" : "▲  SQL Göster";
        }
        finally
        {
            ResumeLayout(true);
        }

        if (acilacak)
        {
            SqlLogGorunumunuYenile();
        }
    }

    private void BtnSqlTemizle_Click(object? sender, EventArgs e)
    {
        _sqlLoglar.Clear();
        rtbSqlLog.Clear();
        lblSqlOzet.Text = "0 sorgu kaydedildi";
    }

    private void BtnSqlKopyala_Click(object? sender, EventArgs e)
    {
        if (_sqlLoglar.Count == 0)
        {
            UyariMesajiGoster("Kopyalanacak SQL sorgusu henüz kaydedilmedi.");
            return;
        }

        try
        {
            SqlLogEntry son = _sqlLoglar[^1];
            string metin = string.IsNullOrWhiteSpace(son.Parametreler)
                ? son.Sql
                : $"{son.Sql}{Environment.NewLine}-- Parametreler: {son.Parametreler}";

            Clipboard.SetText(metin);
            lblSqlOzet.Text = $"{_sqlLoglar.Count} sorgu kaydedildi  |  Son sorgu panoya kopyalandı ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            HataMesajiGoster("Son sorgu panoya kopyalanamadı.", ex);
        }
    }

    // =========================================================================
    // YARDIMCI METOTLAR
    // =========================================================================

    private static void ConfigureAutoSizeColumn(
        DataGridView grid,
        string columnName,
        string headerText,
        DataGridViewAutoSizeColumnMode autoSizeMode,
        int minimumWidth)
    {
        if (grid.Columns[columnName] is not DataGridViewColumn col)
        {
            return;
        }

        col.HeaderText = headerText;
        col.AutoSizeMode = autoSizeMode;
        col.MinimumWidth = minimumWidth;
    }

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

    private static void HideColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns[columnName] is DataGridViewColumn col)
        {
            col.Visible = false;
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

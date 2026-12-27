namespace AkilliOtoparkSistemi;

/// <summary>
/// Liste ekranlarındaki arama kutusunu ve bu kutunun SQL koşulunu üretir.
/// </summary>
internal static class ListeArama
{
    private const int GecikmeMs = 300;

    /// <summary>
    /// Verilen sütunlarda @arama metnini arayan SQL koşulunu döndürür. Büyük-küçük harf, Türkçe karakter
    /// ve boşluk farkı gözetilmez; boş arama bütün satırları getirir.
    /// Sütun listesi yalnızca kod içinden verilir, kullanıcı metni her zaman parametre olarak gönderilir.
    /// </summary>
    public static string Kosul(string sutunlar)
    {
        return $"strpos({Sadelestir($"concat_ws('|', {sutunlar})")}, {Sadelestir("@arama")}) > 0";
    }

    private static string Sadelestir(string ifade)
    {
        return $"lower(translate({ifade}, 'İIıŞşĞğÜüÖöÇç ', 'iiissgguuoocc'))";
    }

    /// <summary>
    /// Listenin hemen üstüne arama kutusu ekler. Yazma durunca, Enter'da veya Esc ile temizlenince liste yenilenir.
    /// </summary>
    public static TextBox Ekle(DataGridView liste, string ipucu, Action listeyiYenile)
    {
        Control kart = liste.Parent
            ?? throw new InvalidOperationException("Arama kutusu eklenecek liste bir panele yerleştirilmemiş.");

        var kutu = new TextBox
        {
            Name = "txtAra" + liste.Name,
            AccessibleName = "Listede ara",
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(24, 24, 27),
            BackColor = Color.White,
            MaxLength = 50,
            PlaceholderText = ipucu,
            Dock = DockStyle.Left,
            Width = liste.LogicalToDeviceUnits(360)
        };

        int altBosluk = liste.LogicalToDeviceUnits(8);
        var cubuk = new Panel
        {
            Name = "pnlAra" + liste.Name,
            Dock = DockStyle.Top,
            Height = kutu.PreferredHeight + altBosluk,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 0, altBosluk)
        };
        cubuk.Controls.Add(kutu);

        var zamanlayici = new System.Windows.Forms.Timer { Interval = GecikmeMs };
        zamanlayici.Tick += (_, _) =>
        {
            zamanlayici.Stop();
            listeyiYenile();
        };
        cubuk.Disposed += (_, _) => zamanlayici.Dispose();

        kutu.TextChanged += (_, _) =>
        {
            zamanlayici.Stop();
            zamanlayici.Start();
        };
        kutu.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                kutu.Clear();
            }
            else if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            zamanlayici.Stop();
            listeyiYenile();
        };

        // Dar pencerede listenin en küçük yüksekliği korunur.
        if (kart.MinimumSize.Height > 0)
        {
            kart.MinimumSize = new Size(kart.MinimumSize.Width, kart.MinimumSize.Height + cubuk.Height);
        }

        // Liste 0. sırada (Fill) kalır; çubuk varsa kart başlığının altına, listenin üstüne yerleşir.
        kart.Controls.Add(cubuk);
        kart.Controls.SetChildIndex(cubuk, kart.Controls.GetChildIndex(liste) + 1);
        return kutu;
    }
}

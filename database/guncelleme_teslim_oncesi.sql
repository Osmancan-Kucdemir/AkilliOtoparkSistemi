-- =====================================================================
-- Mevcut otopark_db veritabanını teslim öncesi düzeltmelere yükseltir.
-- Yeni kurulumda GEREKMEZ; otopark_db.sql bu değişiklikleri zaten içerir.
-- Çalıştırmadan önce yedek alın. Hata olursa hiçbir değişiklik kalmaz.
-- Birden fazla kez çalıştırılabilir.
-- =====================================================================
SET client_encoding = 'UTF8';
BEGIN;
SET LOCAL search_path = public;

-- ---------------------------------------------------------------------
-- 1. TRIGGER DÜZELTMELERİ
-- ---------------------------------------------------------------------

-- Araç giriş-çıkışı: rezerve yer kontrolü ve bitiş tarihine göre ücret
CREATE OR REPLACE FUNCTION public.fn_arac_giris_cikis_yonet() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    mevcut_durum VARCHAR(20);
    abonelik_bitis DATE;
    ucret_baslangici TIMESTAMP;
    kalis_saat NUMERIC;
BEGIN
    IF TG_OP = 'INSERT' THEN
        SELECT durum INTO mevcut_durum FROM ParkYeri WHERE park_yeri_id = NEW.park_yeri_id;

        IF mevcut_durum IN ('Dolu', 'Bakimda') THEN
            RAISE EXCEPTION 'Seçilen park yeri şu an uygun değil (Durum: %)!', mevcut_durum;
        END IF;

        -- Rezerve yere yalnızca o yerin geçerli abonesi olan araç girebilir.
        IF mevcut_durum = 'Rezerve' AND NOT EXISTS (
            SELECT 1
            FROM Abonelik a
            JOIN AbonelikBasvurusu ab ON a.basvuru_id = ab.basvuru_id
            WHERE a.park_yeri_id = NEW.park_yeri_id
              AND ab.arac_id = NEW.arac_id
              AND a.durum = 'Aktif'
              AND a.bitis_tarihi >= COALESCE(NEW.giris_zamani, CURRENT_TIMESTAMP)::DATE
        ) THEN
            RAISE EXCEPTION 'Bu park yeri rezerve! Yalnızca aboneliği devam eden araç giriş yapabilir.';
        END IF;

        UPDATE ParkYeri SET durum = 'Dolu' WHERE park_yeri_id = NEW.park_yeri_id;
        RETURN NEW;
    END IF;

    IF TG_OP = 'UPDATE' AND OLD.cikis_zamani IS NULL AND NEW.cikis_zamani IS NOT NULL THEN
        -- Aboneliğin geçerliliği durum alanına değil tarihe göre belirlenir;
        -- böylece bakım prosedürü çalışmamış olsa da sonuç doğru olur.
        SELECT MAX(a.bitis_tarihi) INTO abonelik_bitis
        FROM Abonelik a
        JOIN AbonelikBasvurusu ab ON a.basvuru_id = ab.basvuru_id
        WHERE ab.arac_id = NEW.arac_id
          AND a.durum <> 'Iptal'
          AND a.baslangic_tarihi <= NEW.cikis_zamani::DATE;

        IF abonelik_bitis >= NEW.cikis_zamani::DATE THEN
            NEW.ucret := 0;
        ELSE
            -- Araç içerideyken abonelik bittiyse yalnızca bitişten sonraki süre ücretlenir.
            ucret_baslangici := GREATEST(NEW.giris_zamani, (abonelik_bitis + 1)::TIMESTAMP);
            kalis_saat := GREATEST(1, CEIL(EXTRACT(EPOCH FROM (NEW.cikis_zamani - ucret_baslangici)) / 3600.0));
            NEW.ucret := kalis_saat * 50.00;
        END IF;

        IF EXISTS (
            SELECT 1 FROM Abonelik
            WHERE park_yeri_id = NEW.park_yeri_id
              AND durum = 'Aktif'
              AND bitis_tarihi >= NEW.cikis_zamani::DATE
        ) THEN
            UPDATE ParkYeri SET durum = 'Rezerve' WHERE park_yeri_id = NEW.park_yeri_id;
        ELSE
            UPDATE ParkYeri SET durum = 'Bos' WHERE park_yeri_id = NEW.park_yeri_id;
        END IF;

        RETURN NEW;
    END IF;

    RETURN NEW;
END;
$$;

-- Başvuru onayı: yalnızca 'Standart' yer atanır (engelli/elektrikli yerler korunur)
CREATE OR REPLACE FUNCTION public.fn_basvuru_onay_islem() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    secilen_park_yeri_id INT;
    paket_sure_ay INT;
    paket_ucret NUMERIC(10, 2);
BEGIN
    IF OLD.durum = 'Beklemede' AND NEW.durum = 'Onaylandi' THEN
        SELECT park_yeri_id INTO secilen_park_yeri_id
        FROM ParkYeri
        WHERE durum = 'Bos'
          AND yer_tipi = 'Standart'
          AND (NEW.tercih_blok_id IS NULL OR blok_id = NEW.tercih_blok_id)
        ORDER BY park_yeri_id ASC
        LIMIT 1;

        IF secilen_park_yeri_id IS NULL THEN
            RAISE EXCEPTION 'Abonelik için atanabilecek boş standart park yeri bulunmamaktadır!';
        END IF;

        SELECT sure_ay, ucret INTO paket_sure_ay, paket_ucret
        FROM AbonelikPaketi
        WHERE paket_id = NEW.paket_id;

        INSERT INTO Abonelik (basvuru_id, park_yeri_id, baslangic_tarihi, bitis_tarihi, odenen_tutar, durum)
        VALUES (
            NEW.basvuru_id,
            secilen_park_yeri_id,
            CURRENT_DATE,
            (CURRENT_DATE + (paket_sure_ay || ' months')::INTERVAL)::DATE,
            paket_ucret,
            'Aktif'
        );

        UPDATE ParkYeri SET durum = 'Rezerve' WHERE park_yeri_id = secilen_park_yeri_id;
        NEW.degerlendirme_tarihi := CURRENT_TIMESTAMP;

    ELSIF OLD.durum = 'Beklemede' AND NEW.durum = 'Reddedildi' THEN
        NEW.degerlendirme_tarihi := CURRENT_TIMESTAMP;
    END IF;

    RETURN NEW;
END;
$$;

-- Kapasite: bir bloktaki park yeri sayısı blok kapasitesini aşamaz
CREATE OR REPLACE FUNCTION public.fn_blok_kapasite_kontrol() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    blok_kapasitesi INT;
    yer_sayisi INT;
BEGIN
    IF TG_TABLE_NAME = 'blok' THEN
        SELECT COUNT(*) INTO yer_sayisi FROM ParkYeri WHERE blok_id = NEW.blok_id;
        IF NEW.kapasite < yer_sayisi THEN
            RAISE EXCEPTION 'Kapasite, blokta tanımlı park yeri sayısından (%) küçük olamaz!', yer_sayisi;
        END IF;
        RETURN NEW;
    END IF;

    -- Blok satırı kilitlenir; eşzamanlı eklemeler kapasiteyi aşamaz.
    SELECT kapasite INTO blok_kapasitesi FROM Blok WHERE blok_id = NEW.blok_id FOR UPDATE;
    SELECT COUNT(*) INTO yer_sayisi FROM ParkYeri
    WHERE blok_id = NEW.blok_id AND park_yeri_id <> NEW.park_yeri_id;

    IF yer_sayisi >= blok_kapasitesi THEN
        RAISE EXCEPTION 'Blok kapasitesi dolu (%)! Yeni park yeri eklenemez.', blok_kapasitesi;
    END IF;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_parkyeri_kapasite ON public.parkyeri;
CREATE TRIGGER trg_parkyeri_kapasite
    BEFORE INSERT OR UPDATE OF blok_id ON public.parkyeri
    FOR EACH ROW EXECUTE FUNCTION public.fn_blok_kapasite_kontrol();

DROP TRIGGER IF EXISTS trg_blok_kapasite ON public.blok;
CREATE TRIGGER trg_blok_kapasite
    BEFORE UPDATE OF kapasite ON public.blok
    FOR EACH ROW EXECUTE FUNCTION public.fn_blok_kapasite_kontrol();

-- ---------------------------------------------------------------------
-- 2. NORMALİZASYON (3NF)
-- basvuru_id -> arac_id -> musteri_id geçişli bağımlılığı kaldırılır.
-- Müşteri bilgisi artık yalnızca Arac tablosundan bulunur.
-- ---------------------------------------------------------------------
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public'
          AND table_name = 'abonelikbasvurusu'
          AND column_name = 'musteri_id'
    ) THEN
        -- Veri kaybını önle: araç sahibiyle uyuşmayan başvuru varsa dur.
        IF EXISTS (
            SELECT 1
            FROM AbonelikBasvurusu ab
            JOIN Arac a ON a.arac_id = ab.arac_id
            WHERE a.musteri_id <> ab.musteri_id
        ) THEN
            RAISE EXCEPTION 'Araç sahibi ile başvuru sahibi farklı olan kayıtlar var; önce bunları düzeltin.';
        END IF;

        ALTER TABLE AbonelikBasvurusu DROP COLUMN musteri_id;
    END IF;
END;
$$;

-- ---------------------------------------------------------------------
-- 3. DÜZ METİN ŞİFRELER
-- Düz metin kayıtlar SHA-256'ya çevrilir. Uygulama, ilk başarılı girişte
-- kaydı otomatik olarak tuzlu PBKDF2 biçimine yükseltir.
-- ---------------------------------------------------------------------
UPDATE Musteri
SET sifre_hash = encode(sha256(convert_to(sifre_hash, 'UTF8')), 'hex')
WHERE sifre_hash !~* '^[0-9a-f]{64}$' AND sifre_hash NOT LIKE 'pbkdf2-sha256$%';

UPDATE OtoparkYoneticisi
SET sifre_hash = encode(sha256(convert_to(sifre_hash, 'UTF8')), 'hex')
WHERE sifre_hash !~* '^[0-9a-f]{64}$' AND sifre_hash NOT LIKE 'pbkdf2-sha256$%';

COMMIT;

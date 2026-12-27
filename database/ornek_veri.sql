-- =====================================================================
-- Örnek veri: otopark_db içine deneme kayıtları ekler.
-- Mevcut kayıtları değiştirmez; yeni bloklar, müşteriler ve araçlar kullanır.
-- Önce otopark_db.sql kurulu olmalıdır. Bir kez çalıştırılır; ikinci
-- çalıştırmada veya hatada hiçbir şey eklenmez.
-- Kişiler, plakalar ve telefonlar uydurmadır. Yeni müşterilerin şifresi: 1234
-- =====================================================================
SET client_encoding = 'UTF8';

DO $$
DECLARE
    c_blok INT;
    d_blok INT;
    y1 INT;
    y2 INT;
    sifre CONSTANT TEXT := 'pbkdf2-sha256$210000$+o6d9rclSefSzE64HTY/8w==$S+fN2mn2fz9qsunj8pjKG2x2efs8NMGHSRRH/5CTmlA=';
    kayit RECORD;
    yeni_basvuru INT;
    paket_sure INT;
    baslangic DATE;
    plakalar TEXT[];
    secilen TEXT;
    secilen_arac INT;
    yer INT;
    yeni_hareket INT;
    giris TIMESTAMP;
    gun INT;
    sira INT;
BEGIN
    IF EXISTS (SELECT 1 FROM Musteri WHERE eposta = 'zeynep.arslan@ornek.com')
       OR EXISTS (SELECT 1 FROM Blok WHERE blok_adi IN ('C Blok', 'D Blok')) THEN
        RAISE EXCEPTION 'Örnek veri zaten eklenmiş veya C/D Blok adları kullanılıyor. Hiçbir şey değiştirilmedi.';
    END IF;

    SELECT MIN(yonetici_id), MAX(yonetici_id) INTO y1, y2 FROM OtoparkYoneticisi;
    IF y1 IS NULL THEN
        RAISE EXCEPTION 'Önce en az bir otopark yöneticisi tanımlanmalıdır.';
    END IF;

    -- 1. Bloklar ve park yerleri ---------------------------------------
    INSERT INTO Blok (yonetici_id, blok_adi, konum, kapasite)
    VALUES (y2, 'C Blok', 'Arka Giriş - Kapalı', 20) RETURNING blok_id INTO c_blok;
    INSERT INTO Blok (yonetici_id, blok_adi, konum, kapasite)
    VALUES (y2, 'D Blok', 'Teras Katı', 15) RETURNING blok_id INTO d_blok;

    INSERT INTO ParkYeri (blok_id, yer_no, kat_no, yer_tipi, durum)
    SELECT c_blok, 'C-' || lpad(n::TEXT, 2, '0'), CASE WHEN n <= 8 THEN -1 ELSE -2 END,
           CASE n WHEN 1 THEN 'Engelli' WHEN 2 THEN 'Elektrikli' ELSE 'Standart' END,
           CASE n WHEN 16 THEN 'Bakimda' ELSE 'Bos' END
    FROM generate_series(1, 16) n ORDER BY n;

    INSERT INTO ParkYeri (blok_id, yer_no, kat_no, yer_tipi)
    SELECT d_blok, 'D-' || lpad(n::TEXT, 2, '0'), 3,
           CASE n WHEN 1 THEN 'Engelli' WHEN 2 THEN 'Elektrikli' ELSE 'Standart' END
    FROM generate_series(1, 10) n ORDER BY n;

    -- 2. Paketler ------------------------------------------------------
    INSERT INTO AbonelikPaketi (paket_adi, sure_tipi, sure_ay, ucret, aciklama, aktif_mi) VALUES
        ('3 Aylık Paket', 'Aylik', 3, 4200.00, '3 ay boyunca sabit park yeri', true),
        ('6 Aylık Paket', 'Aylik', 6, 7800.00, '6 ay boyunca sabit park yeri', true);

    -- 3. Müşteriler ve araçlar -----------------------------------------
    INSERT INTO Musteri (ad, soyad, eposta, telefon, sifre_hash, kayit_tarihi)
    SELECT v.ad, v.soyad, v.eposta, v.telefon, sifre, CURRENT_DATE - v.gun + TIME '10:15'
    FROM (VALUES
        (1, 'Zeynep', 'Arslan', 'zeynep.arslan@ornek.com', '05000000001', 210),
        (2, 'Emre', 'Yıldız', 'emre.yildiz@ornek.com', '05000000002', 180),
        (3, 'Elif', 'Şahin', 'elif.sahin@ornek.com', '05000000003', 150),
        (4, 'Can', 'Öztürk', 'can.ozturk@ornek.com', '05000000004', 120),
        (5, 'Selin', 'Aydın', 'selin.aydin@ornek.com', '05000000005', 95),
        (6, 'Burak', 'Çelik', 'burak.celik@ornek.com', '05000000006', 80),
        (7, 'Merve', 'Koç', 'merve.koc@ornek.com', NULL, 60),
        (8, 'Hakan', 'Güneş', 'hakan.gunes@ornek.com', '05000000008', 45),
        (9, 'Derya', 'Polat', 'derya.polat@ornek.com', '05000000009', 30),
        (10, 'Okan', 'Kurt', 'okan.kurt@ornek.com', NULL, 20)
    ) v(sira, ad, soyad, eposta, telefon, gun) ORDER BY v.sira;

    INSERT INTO Arac (musteri_id, plaka, marka, model, renk, arac_tipi, kayit_tarihi)
    SELECT m.musteri_id, v.plaka, v.marka, v.model, v.renk, v.tip, m.kayit_tarihi + INTERVAL '20 minutes'
    FROM (VALUES
        (1, 'zeynep.arslan', '06ZA101', 'Volkswagen', 'Golf', 'Beyaz', 'Otomobil'),
        (2, 'emre.yildiz', '34EY202', 'Honda', 'Civic', 'Kırmızı', 'Otomobil'),
        (3, 'emre.yildiz', '34EY203', 'Yamaha', 'MT-07', 'Siyah', 'Motosiklet'),
        (4, 'elif.sahin', '35ES303', 'Hyundai', 'i20', 'Mavi', 'Otomobil'),
        (5, 'can.ozturk', '06CO404', 'Fiat', 'Egea', 'Gri', 'Otomobil'),
        (6, 'can.ozturk', '06CO405', 'Ford', 'Transit', 'Beyaz', 'Minibüs'),
        (7, 'selin.aydin', '16SA505', 'Peugeot', '3008', 'Lacivert', 'SUV'),
        (8, 'burak.celik', '41BC606', 'Skoda', 'Octavia', 'Gri', 'Otomobil'),
        (9, 'merve.koc', '07MK707', 'Opel', 'Corsa', 'Turuncu', 'Otomobil'),
        (10, 'hakan.gunes', '06HG808', 'Dacia', 'Duster', 'Yeşil', 'SUV'),
        (11, 'derya.polat', '34DP909', 'Tesla', 'Model Y', 'Beyaz', 'SUV'),
        (12, 'derya.polat', '34DP910', 'Renault', 'Clio', 'Kırmızı', 'Otomobil'),
        (13, 'okan.kurt', '01OK010', 'Nissan', 'Qashqai', 'Siyah', 'SUV'),
        (14, 'okan.kurt', '01OK011', 'Citroen', 'C3', 'Beyaz', 'Otomobil')
    ) v(sira, kisi, plaka, marka, model, renk, tip)
    JOIN Musteri m ON m.eposta = v.kisi || '@ornek.com' ORDER BY v.sira;

    -- 4. Başvurular; onaylananların aboneliğini trigger oluşturur ------
    FOR kayit IN
        SELECT * FROM (VALUES
            (1, '06ZA101', 'Yıllık Avantaj Paket', 'C', 'Onaylandi', 200, NULL),
            (2, '34EY202', '6 Aylık Paket', 'C', 'Onaylandi', 110, NULL),
            (3, '35ES303', '3 Aylık Paket', 'D', 'Onaylandi', 50, NULL),
            (4, '06CO404', 'Yıllık Avantaj Paket', 'C', 'Onaylandi', 90, NULL),
            (5, '16SA505', 'Aylık Standart Paket', 'D', 'Onaylandi', 18, NULL),
            (6, '41BC606', 'Aylık Standart Paket', 'C', 'Onaylandi', 65, NULL),
            (7, '06HG808', '3 Aylık Paket', 'C', 'Onaylandi', 25, NULL),
            (8, '06CO405', 'Aylık Standart Paket', 'D', 'Reddedildi', 40, 'Araç boyu park yerine uygun değil'),
            (9, '34EY203', 'Yıllık Avantaj Paket', NULL, 'Reddedildi', 30, 'Motosiklet için ayrılmış yer yok'),
            (10, '07MK707', '3 Aylık Paket', 'D', 'Beklemede', 3, NULL),
            (11, '34DP909', 'Yıllık Avantaj Paket', NULL, 'Beklemede', 2, NULL),
            (12, '01OK010', '6 Aylık Paket', 'C', 'Beklemede', 1, NULL)
        ) v(sira, plaka, paket, blok, durum, gun, neden) ORDER BY v.sira
    LOOP
        INSERT INTO AbonelikBasvurusu (arac_id, paket_id, tercih_blok_id, basvuru_tarihi)
        SELECT a.arac_id, (SELECT MIN(p.paket_id) FROM AbonelikPaketi p WHERE p.paket_adi = kayit.paket),
               CASE kayit.blok WHEN 'C' THEN c_blok WHEN 'D' THEN d_blok END,
               CURRENT_DATE - kayit.gun + TIME '11:30'
        FROM Arac a WHERE a.plaka = kayit.plaka
        RETURNING basvuru_id INTO yeni_basvuru;

        IF kayit.durum <> 'Beklemede' THEN
            UPDATE AbonelikBasvurusu
            SET durum = kayit.durum, yonetici_id = CASE WHEN kayit.sira % 2 = 0 THEN y2 ELSE y1 END, red_nedeni = kayit.neden
            WHERE basvuru_id = yeni_basvuru;

            -- Trigger bugünün tarihini yazar; kayıtlar geçmişe taşınır.
            baslangic := CURRENT_DATE - kayit.gun;
            UPDATE AbonelikBasvurusu SET degerlendirme_tarihi = baslangic + TIME '15:00' WHERE basvuru_id = yeni_basvuru;
            SELECT p.sure_ay INTO paket_sure
            FROM AbonelikPaketi p JOIN AbonelikBasvurusu b ON b.paket_id = p.paket_id WHERE b.basvuru_id = yeni_basvuru;
            UPDATE Abonelik
            SET baslangic_tarihi = baslangic, bitis_tarihi = (baslangic + make_interval(months => paket_sure))::DATE
            WHERE basvuru_id = yeni_basvuru;
        END IF;
    END LOOP;

    -- 5. Son 14 günün tamamlanmış giriş-çıkışları (günde 4) ------------
    -- Ücreti ve park yeri durumunu trigger hesaplar. 41BC606'nın aboneliği
    -- dolduğu için listede yoktur.
    plakalar := ARRAY['06ZA101', '34MSF11', '34EY203', '06CO404', '06MSF12', '34DP909', '35ES303', '35MSF13',
                      '07MK707', '34EY202', '16MSF14', '01OK010', '16SA505', '06CO405', '07MSF15', '06HG808',
                      '34DP910', '41MSF16', '01OK011'];
    FOR gun IN REVERSE 14..1 LOOP
        FOR sira IN 0..3 LOOP
            secilen := plakalar[1 + (gun * 4 + sira) % array_length(plakalar, 1)];
            secilen_arac := (SELECT arac_id FROM Arac WHERE plaka = secilen);
            yer := (SELECT ab.park_yeri_id FROM Abonelik ab
                    JOIN AbonelikBasvurusu b ON b.basvuru_id = ab.basvuru_id WHERE b.arac_id = secilen_arac);
            IF yer IS NULL THEN
                SELECT park_yeri_id INTO yer FROM ParkYeri
                WHERE blok_id IN (c_blok, d_blok) AND durum = 'Bos' AND yer_tipi = 'Standart'
                ORDER BY park_yeri_id OFFSET (gun * 3 + sira) % 10 LIMIT 1;
            END IF;
            giris := CURRENT_DATE - gun + TIME '08:00' + make_interval(mins => (gun * 37 + sira * 71) % 300);

            INSERT INTO GirisCikisKaydi (arac_id, park_yeri_id, giris_onaylayan_id, plaka, giris_zamani)
            VALUES (secilen_arac, yer, CASE WHEN gun % 2 = 0 THEN y1 ELSE y2 END, secilen, giris)
            RETURNING hareket_id INTO yeni_hareket;
            UPDATE GirisCikisKaydi
            SET cikis_zamani = giris + make_interval(mins => 35 + (gun * 53 + sira * 97) % 400),
                cikis_onaylayan_id = CASE WHEN sira % 2 = 0 THEN y1 ELSE y2 END
            WHERE hareket_id = yeni_hareket;
        END LOOP;
    END LOOP;

    -- 6. Şu an içeride olan araçlar ------------------------------------
    FOR kayit IN
        SELECT * FROM (VALUES ('06ZA101', 170), ('35ES303', 140), ('07MK707', 95), ('01OK011', 60), ('34MSF17', 45), ('06MSF18', 20)
        ) v(plaka, dakika)
    LOOP
        secilen_arac := (SELECT arac_id FROM Arac WHERE plaka = kayit.plaka);
        yer := (SELECT ab.park_yeri_id FROM Abonelik ab
                JOIN AbonelikBasvurusu b ON b.basvuru_id = ab.basvuru_id WHERE b.arac_id = secilen_arac);
        IF yer IS NULL THEN
            SELECT park_yeri_id INTO yer FROM ParkYeri
            WHERE blok_id IN (c_blok, d_blok) AND durum = 'Bos' AND yer_tipi = 'Standart'
            ORDER BY park_yeri_id DESC OFFSET kayit.dakika % 7 LIMIT 1;
        END IF;
        INSERT INTO GirisCikisKaydi (arac_id, park_yeri_id, giris_onaylayan_id, plaka, giris_zamani)
        VALUES (secilen_arac, yer, y1, kayit.plaka, LOCALTIMESTAMP(0) - make_interval(mins => kayit.dakika));
    END LOOP;
END;
$$;

-- Sonuç: tablolardaki toplam kayıt sayıları
SELECT (SELECT COUNT(*) FROM Musteri) AS musteri, (SELECT COUNT(*) FROM Arac) AS arac,
       (SELECT COUNT(*) FROM Blok) AS blok, (SELECT COUNT(*) FROM ParkYeri) AS park_yeri,
       (SELECT COUNT(*) FROM AbonelikPaketi) AS paket, (SELECT COUNT(*) FROM AbonelikBasvurusu) AS basvuru,
       (SELECT COUNT(*) FROM Abonelik) AS abonelik, (SELECT COUNT(*) FROM GirisCikisKaydi) AS giris_cikis;

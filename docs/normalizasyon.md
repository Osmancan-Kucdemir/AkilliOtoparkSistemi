# Veritabanı Tasarımı ve Normalizasyon

## ER diyagramı

```mermaid
erDiagram
    MUSTERI ||--o{ ARAC : "sahiptir"
    ARAC ||--o{ ABONELIKBASVURUSU : "için yapılır"
    ABONELIKPAKETI ||--o{ ABONELIKBASVURUSU : "seçilir"
    BLOK |o--o{ ABONELIKBASVURUSU : "tercih edilir"
    OTOPARKYONETICISI |o--o{ ABONELIKBASVURUSU : "değerlendirir"
    ABONELIKBASVURUSU ||--o| ABONELIK : "onaylanınca oluşur"
    PARKYERI ||--o{ ABONELIK : "atanır"
    OTOPARKYONETICISI |o--o{ BLOK : "sorumludur"
    BLOK ||--o{ PARKYERI : "içerir"
    ARAC |o--o{ GIRISCIKISKAYDI : "hareket yapar"
    PARKYERI ||--o{ GIRISCIKISKAYDI : "kullanılır"
    OTOPARKYONETICISI ||--o{ GIRISCIKISKAYDI : "girişi onaylar"
    OTOPARKYONETICISI |o--o{ GIRISCIKISKAYDI : "çıkışı onaylar"

    MUSTERI {
        int musteri_id PK
        varchar ad
        varchar soyad
        varchar eposta UK
        varchar telefon
        varchar sifre_hash
        timestamp kayit_tarihi
    }
    OTOPARKYONETICISI {
        int yonetici_id PK
        varchar ad
        varchar soyad
        varchar eposta UK
        varchar telefon
        varchar sifre_hash
    }
    ARAC {
        int arac_id PK
        int musteri_id FK
        varchar plaka UK
        varchar marka
        varchar model
        varchar renk
        varchar arac_tipi
        timestamp kayit_tarihi
    }
    BLOK {
        int blok_id PK
        int yonetici_id FK
        varchar blok_adi UK
        varchar konum
        int kapasite
    }
    PARKYERI {
        int park_yeri_id PK
        int blok_id FK
        varchar yer_no
        int kat_no
        varchar yer_tipi
        varchar durum
    }
    ABONELIKPAKETI {
        int paket_id PK
        varchar paket_adi
        varchar sure_tipi
        int sure_ay
        numeric ucret
        text aciklama
        boolean aktif_mi
    }
    ABONELIKBASVURUSU {
        int basvuru_id PK
        int arac_id FK
        int paket_id FK
        int tercih_blok_id FK
        int yonetici_id FK
        timestamp basvuru_tarihi
        varchar durum
        timestamp degerlendirme_tarihi
        text red_nedeni
    }
    ABONELIK {
        int abonelik_id PK
        int basvuru_id FK,UK
        int park_yeri_id FK
        date baslangic_tarihi
        date bitis_tarihi
        numeric odenen_tutar
        varchar durum
    }
    GIRISCIKISKAYDI {
        int hareket_id PK
        int arac_id FK
        int park_yeri_id FK
        int giris_onaylayan_id FK
        int cikis_onaylayan_id FK
        varchar plaka
        timestamp giris_zamani
        timestamp cikis_zamani
        numeric ucret
    }
```

## 1NF: Atomik değerler, tekrar eden grup yok
Her sütun tek bir değer tutar ve her tablonun birincil anahtarı vardır. Bir müşterinin araçları `arac1, arac2` gibi sütunlarda değil, `Arac` tablosunda ayrı satırlardadır.

## 2NF: Kısmi bağımlılık yok
Bütün birincil anahtarlar tek sütunludur. `ParkYeri` tablosunun ayrıca bileşik bir aday anahtarı vardır: `(blok_id, yer_no)`. `kat_no`, `yer_tipi` ve `durum` bu anahtarın tamamına bağlıdır. Yalnızca bloğa bağlı olan `konum` ve `kapasite` ise `Blok` tablosundadır.

## 3NF: Geçişli bağımlılık yok
Anahtar olmayan bir sütun, anahtar olmayan başka bir sütuna bağlı olmamalıdır.

**Düzeltilen örnek:** `AbonelikBasvurusu` tablosunda önceden hem `arac_id` hem `musteri_id` vardı. Bir aracın tek sahibi olduğundan şu geçişli bağımlılık oluşuyordu:

```
basvuru_id → arac_id → musteri_id
```

Bu durumda bir müşteri adına başkasının aracıyla başvuru kaydedilebiliyordu. `musteri_id` sütunu kaldırıldı. Müşteri artık `Arac` tablosu üzerinden bulunur:

```sql
SELECT ab.basvuru_id, m.ad, m.soyad
FROM AbonelikBasvurusu ab
JOIN Arac a    ON a.arac_id = ab.arac_id
JOIN Musteri m ON m.musteri_id = a.musteri_id;
```

## Bilinçli istisnalar
| Sütun | Neden tutuluyor |
|---|---|
| `GirisCikisKaydi.plaka` | Misafir araçların `Arac` kaydı yoktur (`arac_id` boştur). Kayıtlı araçlarda ise giriş anındaki plakayı saklar; plaka sonradan değişse veya araç silinse de geçmiş bozulmaz. Kayıtlı araçlar için kontrollü bir tekrardır. |
| `Abonelik.odenen_tutar` | Ödeme anındaki fiyattır. Paket ücreti sonradan değişse de ödenen tutar değişmez. |
| `GirisCikisKaydi.ucret` | Çıkış anında hesaplanan ve tahsil edilen tutardır. Tarife değişse de korunur. |
| `ParkYeri.durum` | `Dolu` ve `Rezerve` diğer tablolardan türetilebilir, `Bakimda` türetilemez. Hızlı listeleme için tutulur; giriş, çıkış ve onay işlemlerinde trigger'lar tarafından güncellenir. |

## İş kurallarını koruyan nesneler
| Nesne | Görevi |
|---|---|
| `trg_arac_giris_cikis` | Dolu, bakımdaki veya başkasına rezerve yere girişi engeller; çıkışta ücreti hesaplar ve yer durumunu günceller |
| `trg_basvuru_onay` | Onaylanan başvuru için abonelik oluşturur ve boş bir standart yeri rezerve eder |
| `trg_parkyeri_kapasite`, `trg_blok_kapasite` | Park yeri sayısının blok kapasitesini aşmasını engeller |
| `sp_suresi_dolan_abonelikleri_guncelle` | Süresi dolan abonelikleri kapatır ve yerlerini boşaltır |

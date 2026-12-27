# Akıllı Otopark ve Abonelik Yönetim Sistemi

BMT-311 dönem projesi. C# (.NET 10, Windows Forms) ve PostgreSQL ile geliştirilmiş masaüstü uygulaması.

## Gereksinimler
- Windows ve .NET 10 SDK
- PostgreSQL 16

## Kurulum
1. Veritabanını oluşturun ve dökümü yükleyin (pgAdmin Query Tool da kullanılabilir):
   ```
   psql -U postgres -c "CREATE DATABASE otopark_db"
   psql -U postgres -d otopark_db -f database/otopark_db.sql
   ```
2. `dbayar.ornek.json` dosyasını `dbayar.json` adıyla kopyalayın ve `SIFRENIZ` yerine kendi PostgreSQL şifrenizi yazın. Bu dosya git'e eklenmez. İsterseniz bunun yerine bağlantı metnini `OTOPARK_DB` ortam değişkenine yazabilirsiniz.
3. Uygulamayı başlatın:
   ```
   dotnet run
   ```

### Eski veritabanını güncelleme
Önceki sürümün veritabanı kuruluysa önce yedek alın, sonra güncelleme betiğini çalıştırın:
```
pg_dump -U postgres -f yedek.sql otopark_db
psql -U postgres -d otopark_db -v ON_ERROR_STOP=1 -f database/guncelleme_teslim_oncesi.sql
```

## Örnek kullanıcılar
| Tip | E-posta | Şifre |
|---|---|---|
| Yönetici | admin@otopark.com | 1234 |
| Müşteri | mehmet@gmail.com | 1234 |

## İsterlerin karşılığı
| İster | Projedeki yeri |
|---|---|
| CRUD | Blok, Park Yeri, Abonelik Paketi (yönetici), Araç (müşteri) |
| Stored procedure | `sp_suresi_dolan_abonelikleri_guncelle` |
| Trigger | `trg_arac_giris_cikis`, `trg_basvuru_onay`, `trg_parkyeri_kapasite`, `trg_blok_kapasite` |
| Rapor fonksiyonları | `fn_blok_doluluk_raporu`, `fn_abonelik_dagilim_raporu` |
| Normalizasyon | [docs/normalizasyon.md](docs/normalizasyon.md) |
| Kullanıcı tipleri | Müşteri, Otopark Yöneticisi |

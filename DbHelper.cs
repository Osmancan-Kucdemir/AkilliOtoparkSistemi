using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;

namespace AkilliOtoparkSistemi;

/// <summary>
/// Sistemde oturum açabilen kullanıcı rolleri.
/// </summary>
public enum KullaniciRol
{
    Musteri,
    OtoparkYoneticisi
}

/// <summary>
/// Giriş yapan kullanıcının oturum bilgilerini tutar.
/// </summary>
public sealed class OturumKullanici
{
    public int KullaniciId { get; init; }
    public string Ad { get; init; } = string.Empty;
    public string Soyad { get; init; } = string.Empty;
    public string Eposta { get; init; } = string.Empty;
    public string? Telefon { get; init; }
    public DateTime? KayitTarihi { get; init; }
    public KullaniciRol Rol { get; init; }

    public string AdSoyad => $"{Ad} {Soyad}".Trim();

    public string RolAdi => Rol == KullaniciRol.OtoparkYoneticisi
        ? "Otopark Yöneticisi"
        : "Müşteri";
}

/// <summary>
/// DbHelper üzerinden çalıştırılan bir SQL sorgusunun canlı günlük kaydını temsil eder.
/// </summary>
public sealed class SqlLogEntry
{
    public DateTime Zaman { get; init; } = DateTime.Now;
    public string Sql { get; init; } = string.Empty;
    public string Parametreler { get; init; } = string.Empty;
    public long SureMs { get; init; }
    public int? SatirSayisi { get; init; }
    public string? Hata { get; init; }
}

/// <summary>
/// PostgreSQL (Npgsql) bağlantı yönetimi, parametreli SQL yardımcıları,
/// veritabanı prosedür/fonksiyon çağrıları ve şifre karma yardımcıları.
/// </summary>
public static class DbHelper
{
    public const string ConnectionString =
        "Host=localhost;Port=5432;Username=postgres;Password=barbaros;Database=otopark_db";

    /// <summary>
    /// DbHelper üzerinden bir SQL sorgusu çalıştırıldığında tetiklenen canlı günlük olayı.
    /// </summary>
    public static event Action<SqlLogEntry>? QueryExecuted;

    /// <summary>
    /// Yeni bir NpgsqlConnection örneği döndürür.
    /// </summary>
    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(ConnectionString);
    }

    /// <summary>
    /// Parametreli SQL sorguları için DBNull güvenli NpgsqlParameter oluşturur.
    /// </summary>
    public static NpgsqlParameter Param(string name, object? value)
    {
        return new NpgsqlParameter(name, value ?? DBNull.Value);
    }

    /// <summary>
    /// Açık PostgreSQL veri tipiyle DBNull güvenli NpgsqlParameter oluşturur.
    /// </summary>
    public static NpgsqlParameter Param(string name, object? value, NpgsqlDbType dbType)
    {
        return new NpgsqlParameter(name, dbType)
        {
            Value = value ?? DBNull.Value
        };
    }

    /// <summary>
    /// PostgreSQL/Trigger hatalarını kullanıcıya gösterilmeye uygun temiz mesaja çevirir.
    /// </summary>
    public static string FormatDbError(Exception ex)
    {
        if (ex is PostgresException pgEx)
        {
            // Trigger RAISE EXCEPTION (P0001) mesajlarını doğrudan temiz biçimde döndür
            if (pgEx.SqlState == PostgresErrorCodes.RaiseException)
            {
                return string.IsNullOrWhiteSpace(pgEx.Hint)
                    ? pgEx.MessageText
                    : $"{pgEx.MessageText}\n\nİpucu: {pgEx.Hint}";
            }

            if (pgEx.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return $"Bu kayıt zaten mevcut (benzersiz alan çakışması).\n\nDetay: {pgEx.MessageText}";
            }

            if (pgEx.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                return $"İlişkili kayıt bulunduğu veya geçersiz referans nedeniyle işlem tamamlanamadı.\n\nDetay: {pgEx.MessageText}";
            }

            if (pgEx.SqlState == PostgresErrorCodes.CheckViolation)
            {
                return $"Girilen değer veritabanı kısıtlarına uymuyor.\n\nDetay: {pgEx.MessageText}";
            }

            return pgEx.MessageText;
        }

        return ex.Message;
    }

    /// <summary>
    /// Veritabanı bağlantısını test eder.
    /// </summary>
    public static bool TestConnection(out string? errorMessage)
    {
        const string sql = "SELECT 1;";
        var sw = Stopwatch.StartNew();
        try
        {
            using var conn = GetConnection();
            conn.Open();

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteScalar();

            sw.Stop();
            EmitQueryLog(sql, Array.Empty<NpgsqlParameter>(), sw.ElapsedMilliseconds, 1, null);

            errorMessage = null;
            return true;
        }
        catch (Exception ex)
        {
            sw.Stop();
            EmitQueryLog(sql, Array.Empty<NpgsqlParameter>(), sw.ElapsedMilliseconds, null, FormatDbError(ex));
            errorMessage = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// SELECT sorgusu veya tablo döndüren fonksiyonları çalıştırır ve DataTable döndürür.
    /// </summary>
    public static DataTable ExecuteQuery(string sql, params NpgsqlParameter[] parameters)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var table = new DataTable();

            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);

            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            using var adapter = new NpgsqlDataAdapter(cmd);
            adapter.Fill(table);

            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, table.Rows.Count, null);
            return table;
        }
        catch (Exception ex)
        {
            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, null, FormatDbError(ex));
            throw;
        }
    }

    /// <summary>
    /// INSERT, UPDATE, DELETE veya CALL komutlarını çalıştırır.
    /// </summary>
    public static int ExecuteNonQuery(string sql, params NpgsqlParameter[] parameters)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);

            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            int affected = cmd.ExecuteNonQuery();

            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, affected, null);
            return affected;
        }
        catch (Exception ex)
        {
            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, null, FormatDbError(ex));
            throw;
        }
    }

    /// <summary>
    /// Tek bir skaler değer döndüren SQL sorgularını çalıştırır.
    /// </summary>
    public static object? ExecuteScalar(string sql, params NpgsqlParameter[] parameters)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(sql, conn);

            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            var result = cmd.ExecuteScalar();
            object? normalized = result == DBNull.Value ? null : result;

            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, normalized is null ? 0 : 1, null);
            return normalized;
        }
        catch (Exception ex)
        {
            sw.Stop();
            EmitQueryLog(sql, parameters, sw.ElapsedMilliseconds, null, FormatDbError(ex));
            throw;
        }
    }

    private static void EmitQueryLog(
        string sql,
        NpgsqlParameter[] parameters,
        long sureMs,
        int? satirSayisi,
        string? hata)
    {
        try
        {
            var handler = QueryExecuted;
            if (handler is null)
            {
                return;
            }

            var entry = new SqlLogEntry
            {
                Zaman = DateTime.Now,
                Sql = sql.Trim(),
                Parametreler = FormatParameters(parameters),
                SureMs = sureMs,
                SatirSayisi = satirSayisi,
                Hata = hata
            };

            handler.Invoke(entry);
        }
        catch
        {
            // Loglama sırasında oluşabilecek hatalar ana sorgu akışını etkilemez.
        }
    }

    private static string FormatParameters(NpgsqlParameter[] parameters)
    {
        if (parameters.Length == 0)
        {
            return string.Empty;
        }

        var parts = new string[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            NpgsqlParameter p = parameters[i];
            string name = string.IsNullOrWhiteSpace(p.ParameterName)
                ? $"@p{i}"
                : (p.ParameterName.StartsWith('@') ? p.ParameterName : "@" + p.ParameterName);

            bool hassas = name.Contains("sifre", StringComparison.OrdinalIgnoreCase) ||
                          name.Contains("password", StringComparison.OrdinalIgnoreCase);

            string formattedValue = hassas
                ? "'***'"
                : FormatParameterValue(p.Value);

            parts[i] = $"{name} = {formattedValue}";
        }

        return string.Join(", ", parts);
    }

    private static string FormatParameterValue(object? value)
    {
        if (value is null || value == DBNull.Value)
        {
            return "NULL";
        }

        return value switch
        {
            string s => $"'{s.Replace("'", "''")}'",
            bool b => b ? "TRUE" : "FALSE",
            DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'",
            DateOnly d => $"'{d:yyyy-MM-dd}'",
            IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? "NULL"
        };
    }

    /// <summary>
    /// Süresi dolan abonelikleri PostgreSQL saklı yordamı ile günceller.
    /// </summary>
    public static void SuresiDolanAbonelikleriGuncelle()
    {
        ExecuteNonQuery("CALL sp_suresi_dolan_abonelikleri_guncelle();");
    }

    /// <summary>
    /// Blok bazlı doluluk raporunu PostgreSQL fonksiyonundan çeker.
    /// </summary>
    public static DataTable BlokDolulukRaporuGetir()
    {
        return ExecuteQuery("SELECT * FROM fn_blok_doluluk_raporu();");
    }

    /// <summary>
    /// Abonelik dağılım raporunu PostgreSQL fonksiyonundan çeker.
    /// </summary>
    public static DataTable AbonelikDagilimRaporuGetir()
    {
        return ExecuteQuery("SELECT * FROM fn_abonelik_dagilim_raporu();");
    }

    /// <summary>
    /// Plakadaki baştaki, sondaki ve aradaki tüm boşlukları temizleyip büyük harfe çevirir.
    /// </summary>
    public static string NormalizePlaka(string plaka)
    {
        if (string.IsNullOrWhiteSpace(plaka))
        {
            return string.Empty;
        }

        return Regex.Replace(plaka, @"\s+", string.Empty).ToUpperInvariant();
    }

    /// <summary>
    /// Düz metin şifreyi SHA-256 küçük harfli hex karma değerine dönüştürür.
    /// </summary>
    public static string HashPassword(string plainPassword)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(plainPassword);
        byte[] hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    /// <summary>
    /// Kullanıcının girdiği şifreyi veritabanındaki sifre_hash değeri ile doğrular.
    /// SHA-256 karma değerini sabit zamanlı kontrol eder; ayrıca düz metin tohum (seed) kayıtlarıyla da uyumludur.
    /// </summary>
    public static bool VerifyPassword(string plainPassword, string storedHash)
    {
        if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        string computedHash = HashPassword(plainPassword);
        byte[] computedBytes = Encoding.UTF8.GetBytes(computedHash);
        byte[] storedLowerBytes = Encoding.UTF8.GetBytes(storedHash.Trim().ToLowerInvariant());

        if (computedBytes.Length == storedLowerBytes.Length &&
            CryptographicOperations.FixedTimeEquals(computedBytes, storedLowerBytes))
        {
            return true;
        }

        // Tohum/örnek verilerde düz metin şifre tanımlandıysa doğrudan eşleşme desteği
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainPassword);
        byte[] storedRawBytes = Encoding.UTF8.GetBytes(storedHash);
        return plainBytes.Length == storedRawBytes.Length &&
               CryptographicOperations.FixedTimeEquals(plainBytes, storedRawBytes);
    }
}

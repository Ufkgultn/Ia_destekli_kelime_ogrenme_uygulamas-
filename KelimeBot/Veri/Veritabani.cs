using System;
using System.Collections.Generic;
using System.IO;
using KelimeBot.Modeller;
using Microsoft.Data.Sqlite;

namespace KelimeBot.Veri
{
    /// <summary>SQLite veritabanı dosyasını kurar ve bağlantı açar.</summary>
    public static class Veritabani
    {
        private const int DosyaHasarli = 11, VeritabaniDegil = 26; // SQLite hata kodları

        private const string Sema = @"
CREATE TABLE Kelimeler (
    Id              TEXT    NOT NULL PRIMARY KEY,
    OlusturmaTarihi TEXT    NOT NULL,
    Ingilizce       TEXT    NOT NULL,
    Turkce          TEXT    NOT NULL,
    Tur             TEXT,
    Seviye          TEXT,
    Telaffuz        TEXT,
    OrnekCumle      TEXT,
    OrnekCeviri     TEXT,
    Kutu            INTEGER NOT NULL CHECK (Kutu BETWEEN 1 AND 5),
    DogruSayisi     INTEGER NOT NULL,
    YanlisSayisi    INTEGER NOT NULL,
    SonrakiTekrar   TEXT    NOT NULL
);
CREATE TABLE CalismaKayitlari (
    Id              TEXT    NOT NULL PRIMARY KEY,
    OlusturmaTarihi TEXT    NOT NULL,
    KelimeId        TEXT    REFERENCES Kelimeler (Id) ON DELETE SET NULL,
    DogruMu         INTEGER NOT NULL
);
CREATE INDEX IX_CalismaKayitlari_KelimeId ON CalismaKayitlari (KelimeId);
CREATE TABLE BolumSonuclari (
    Id              TEXT    NOT NULL PRIMARY KEY,
    OlusturmaTarihi TEXT    NOT NULL,
    Bolum           INTEGER NOT NULL,
    EnIyiPuan       INTEGER NOT NULL,
    EnIyiSaniye     REAL    NOT NULL
);
CREATE TABLE Ayarlar (
    Id              INTEGER NOT NULL PRIMARY KEY CHECK (Id = 1),
    AnahtarSifreli  TEXT,
    Model           TEXT,
    KoyuTema        INTEGER NOT NULL,
    OxfordEklendi   INTEGER NOT NULL,
    WidgetAcik      INTEGER NOT NULL,
    WidgetUstte     INTEGER NOT NULL,
    WidgetYeriVar   INTEGER NOT NULL,
    WidgetX         INTEGER NOT NULL,
    WidgetY         INTEGER NOT NULL,
    WidgetSaniye    INTEGER NOT NULL
);
PRAGMA user_version = 1;";

        public static string Dosya { get { return Path.Combine(Ayarlar.Klasor, "wordlet.db"); } }

        public static SqliteConnection Baglan()
        {
            var metin = new SqliteConnectionStringBuilder { DataSource = Dosya, ForeignKeys = true };
            var baglanti = new SqliteConnection(metin.ToString());
            baglanti.Open();
            return baglanti;
        }

        /// <summary>Tablolar yoksa oluşturur. Program açılırken bir kez çağrılır.</summary>
        public static void Hazirla()
        {
            SQLitePCL.Batteries_V2.Init();
            Directory.CreateDirectory(Ayarlar.Klasor);
            try { Kur(); }
            catch (SqliteException hata) when (hata.SqliteErrorCode == DosyaHasarli || hata.SqliteErrorCode == VeritabaniDegil)
            {
                // Bozuk dosya silinmez, yedeğe alınır; program yeni veritabanıyla açılır
                SqliteConnection.ClearAllPools();
                File.Copy(Dosya, Dosya + ".bozuk", true);
                File.Delete(Dosya);
                Kur();
            }
        }

        private static void Kur()
        {
            using (SqliteConnection baglanti = Baglan())
            {
                if (Convert.ToInt32(Komut(baglanti, null, "PRAGMA user_version").ExecuteScalar()) > 0) return;

                // Tablolar ve eski veriler tek işlemde yazılır: ya hepsi olur ya hiçbiri
                using (SqliteTransaction islem = baglanti.BeginTransaction())
                {
                    Komut(baglanti, islem, Sema).ExecuteNonQuery();
                    JsonAktar(baglanti, islem);
                    islem.Commit();
                }
            }
        }

        // Eski sürümün dosyaları okunur ama silinmez
        private static void JsonAktar(SqliteConnection baglanti, SqliteTransaction islem)
        {
            Aktar(new KelimeDeposu(), "kelimeler.json", baglanti, islem);
            Aktar(new CalismaKaydiDeposu(), "calisma.json", baglanti, islem);
            Aktar(new BolumSonucuDeposu(), "kapisma.json", baglanti, islem);

            var ayarlar = JsonDosyasi.Oku<Ayarlar>(Path.Combine(Ayarlar.Klasor, "ayarlar.json"));
            if (ayarlar != null) ayarlar.Yaz(baglanti, islem);
        }

        private static void Aktar<T>(SqliteDepo<T> depo, string dosya, SqliteConnection baglanti, SqliteTransaction islem)
            where T : VarlikTemeli
        {
            var eski = JsonDosyasi.Oku<List<T>>(Path.Combine(Ayarlar.Klasor, dosya));
            if (eski != null) depo.Yaz(eski, baglanti, islem);
        }

        public static SqliteCommand Komut(SqliteConnection baglanti, SqliteTransaction islem, string sql)
        {
            SqliteCommand komut = baglanti.CreateCommand();
            komut.Transaction = islem;
            komut.CommandText = sql;
            return komut;
        }
    }
}

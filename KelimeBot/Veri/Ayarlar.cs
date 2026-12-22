using System;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace KelimeBot.Veri
{
    /// <summary>
    /// Uygulama ayarları. API anahtarı koda yazılmaz; Windows'un DPAPI şifrelemesiyle
    /// yalnızca bu kullanıcının açabileceği şekilde saklanır.
    /// </summary>
    [DataContract]
    public class Ayarlar
    {
        public const string VarsayilanModel = "gemini-3.8-flash";

        [DataMember(Name = "AnahtarSifreli")] private string _anahtarSifreli;
        [DataMember(Name = "Model")] private string _model;

        // Programın ilk adı KelimeBot'tu; kayıtlı kelimeler kaybolmasın diye klasör adı değiştirilmedi
        public static string Klasor
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KelimeBot");
            }
        }

        [DataMember] public bool KoyuTema { get; set; }

        // ---- Masaüstü widget'ı ----
        [DataMember] public bool WidgetAcik { get; set; }
        [DataMember] public bool WidgetUstte { get; set; }
        [DataMember] public bool WidgetYeriVar { get; private set; }
        [DataMember] public int WidgetX { get; private set; }
        [DataMember] public int WidgetY { get; private set; }
        [DataMember(Name = "WidgetSuresi")] private int _widgetSaniye;

        /// <summary>Widget'taki kelimenin kaç saniyede bir değişeceği (en az 5).</summary>
        public int WidgetSaniye
        {
            get { return _widgetSaniye < 5 ? 60 : _widgetSaniye; }
            set { _widgetSaniye = value; }
        }

        public void WidgetYeriKaydet(System.Drawing.Point yer)
        {
            if (WidgetYeriVar && WidgetX == yer.X && WidgetY == yer.Y) return;
            WidgetX = yer.X;
            WidgetY = yer.Y;
            WidgetYeriVar = true;
            Kaydet();
        }

        /// <summary>Oxford kelimeleri listeye bir kez eklenir; kullanıcı silerse geri gelmez.</summary>
        [DataMember] public bool OxfordEklendi { get; set; }

        public string Model
        {
            get { return string.IsNullOrWhiteSpace(_model) ? VarsayilanModel : _model; }
            set { _model = value == null ? null : value.Trim(); }
        }

        public bool AnahtarVar { get { return !string.IsNullOrEmpty(ApiAnahtari); } }

        public string ApiAnahtari
        {
            get
            {
                if (string.IsNullOrEmpty(_anahtarSifreli)) return string.Empty;
                try
                {
                    byte[] acik = ProtectedData.Unprotect(Convert.FromBase64String(_anahtarSifreli), null,
                                                          DataProtectionScope.CurrentUser);
                    return Encoding.UTF8.GetString(acik);
                }
                catch (CryptographicException) { return string.Empty; } // dosya başka bilgisayardan gelmiş
                catch (FormatException) { return string.Empty; }
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) { _anahtarSifreli = null; return; }
                byte[] sifreli = ProtectedData.Protect(Encoding.UTF8.GetBytes(value.Trim()), null,
                                                       DataProtectionScope.CurrentUser);
                _anahtarSifreli = Convert.ToBase64String(sifreli);
            }
        }

        /// <summary>Ayarlar tablosundaki tek satırı okur; satır yoksa varsayılan ayarlar döner.</summary>
        public static Ayarlar Yukle()
        {
            using (SqliteConnection baglanti = Veritabani.Baglan())
            using (SqliteCommand komut = Veritabani.Komut(baglanti, null, "SELECT * FROM Ayarlar"))
            using (SqliteDataReader s = komut.ExecuteReader())
            {
                if (!s.Read()) return new Ayarlar();
                return new Ayarlar
                {
                    _anahtarSifreli = s[1] as string,
                    _model = s[2] as string,
                    KoyuTema = s.GetBoolean(3),
                    OxfordEklendi = s.GetBoolean(4),
                    WidgetAcik = s.GetBoolean(5),
                    WidgetUstte = s.GetBoolean(6),
                    WidgetYeriVar = s.GetBoolean(7),
                    WidgetX = s.GetInt32(8),
                    WidgetY = s.GetInt32(9),
                    _widgetSaniye = s.GetInt32(10)
                };
            }
        }

        public void Kaydet()
        {
            using (SqliteConnection baglanti = Veritabani.Baglan()) Yaz(baglanti, null);
        }

        internal void Yaz(SqliteConnection baglanti, SqliteTransaction islem)
        {
            const string sql = @"
INSERT OR REPLACE INTO Ayarlar (Id, AnahtarSifreli, Model, KoyuTema, OxfordEklendi, WidgetAcik, WidgetUstte,
                                WidgetYeriVar, WidgetX, WidgetY, WidgetSaniye)
VALUES (1, $AnahtarSifreli, $Model, $KoyuTema, $OxfordEklendi, $WidgetAcik, $WidgetUstte,
        $WidgetYeriVar, $WidgetX, $WidgetY, $WidgetSaniye)";
            using (SqliteCommand komut = Veritabani.Komut(baglanti, islem, sql))
            {
                SqliteParameterCollection p = komut.Parameters;
                p.AddWithValue("$AnahtarSifreli", (object)_anahtarSifreli ?? DBNull.Value);
                p.AddWithValue("$Model", (object)_model ?? DBNull.Value);
                p.AddWithValue("$KoyuTema", KoyuTema);
                p.AddWithValue("$OxfordEklendi", OxfordEklendi);
                p.AddWithValue("$WidgetAcik", WidgetAcik);
                p.AddWithValue("$WidgetUstte", WidgetUstte);
                p.AddWithValue("$WidgetYeriVar", WidgetYeriVar);
                p.AddWithValue("$WidgetX", WidgetX);
                p.AddWithValue("$WidgetY", WidgetY);
                p.AddWithValue("$WidgetSaniye", WidgetSaniye);
                komut.ExecuteNonQuery();
            }
        }
    }
}

using System;
using KelimeBot.Modeller;
using Microsoft.Data.Sqlite;

namespace KelimeBot.Veri
{
    /// <summary>Kelimeler tablosu.</summary>
    public class KelimeDeposu : SqliteDepo<Kelime>
    {
        protected override string Tablo { get { return "Kelimeler"; } }

        protected override string KaydetSql
        {
            get
            {
                return @"
INSERT INTO Kelimeler (Id, OlusturmaTarihi, Ingilizce, Turkce, Tur, Seviye, Telaffuz, OrnekCumle, OrnekCeviri,
                       Kutu, DogruSayisi, YanlisSayisi, SonrakiTekrar)
VALUES ($Id, $OlusturmaTarihi, $Ingilizce, $Turkce, $Tur, $Seviye, $Telaffuz, $OrnekCumle, $OrnekCeviri,
        $Kutu, $DogruSayisi, $YanlisSayisi, $SonrakiTekrar)
ON CONFLICT (Id) DO UPDATE SET
    Ingilizce = excluded.Ingilizce, Turkce = excluded.Turkce, Tur = excluded.Tur, Seviye = excluded.Seviye,
    Telaffuz = excluded.Telaffuz, OrnekCumle = excluded.OrnekCumle, OrnekCeviri = excluded.OrnekCeviri,
    Kutu = excluded.Kutu, DogruSayisi = excluded.DogruSayisi, YanlisSayisi = excluded.YanlisSayisi,
    SonrakiTekrar = excluded.SonrakiTekrar";
            }
        }

        protected override void Doldur(SqliteParameterCollection p, Kelime k)
        {
            p.AddWithValue("$Ingilizce", k.Ingilizce);
            p.AddWithValue("$Turkce", k.Turkce);
            p.AddWithValue("$Tur", BosOlabilir(k.Tur));
            p.AddWithValue("$Seviye", BosOlabilir(k.Seviye));
            p.AddWithValue("$Telaffuz", BosOlabilir(k.Telaffuz));
            p.AddWithValue("$OrnekCumle", BosOlabilir(k.OrnekCumle));
            p.AddWithValue("$OrnekCeviri", BosOlabilir(k.OrnekCeviri));
            p.AddWithValue("$Kutu", k.Kutu);
            p.AddWithValue("$DogruSayisi", k.DogruSayisi);
            p.AddWithValue("$YanlisSayisi", k.YanlisSayisi);
            p.AddWithValue("$SonrakiTekrar", k.SonrakiTekrar);
        }

        protected override Kelime Olustur(SqliteDataReader s)
        {
            return new Kelime(s.GetGuid(0), s.GetDateTime(1), s.GetString(2), s.GetString(3),
                              s.GetInt32(9), s.GetInt32(10), s.GetInt32(11), s.GetDateTime(12))
            {
                Tur = s[4] as string,
                Seviye = s[5] as string,
                Telaffuz = s[6] as string,
                OrnekCumle = s[7] as string,
                OrnekCeviri = s[8] as string
            };
        }

        private static object BosOlabilir(string metin) { return (object)metin ?? DBNull.Value; }
    }

    /// <summary>CalismaKayitlari tablosu. Kelime silinirse kaydı kalır, KelimeId boşalır.</summary>
    public class CalismaKaydiDeposu : SqliteDepo<CalismaKaydi>
    {
        protected override string Tablo { get { return "CalismaKayitlari"; } }

        // Quiz sürerken silinen kelimenin cevabı da kaydedilebilsin diye kelimenin varlığına bakılır
        protected override string KaydetSql
        {
            get
            {
                return @"
INSERT INTO CalismaKayitlari (Id, OlusturmaTarihi, KelimeId, DogruMu)
VALUES ($Id, $OlusturmaTarihi, (SELECT Id FROM Kelimeler WHERE Id = $KelimeId), $DogruMu)
ON CONFLICT (Id) DO NOTHING";
            }
        }

        protected override void Doldur(SqliteParameterCollection p, CalismaKaydi k)
        {
            p.AddWithValue("$KelimeId", k.KelimeId);
            p.AddWithValue("$DogruMu", k.DogruMu);
        }

        protected override CalismaKaydi Olustur(SqliteDataReader s)
        {
            return new CalismaKaydi(s.GetGuid(0), s.GetDateTime(1), s.IsDBNull(2) ? Guid.Empty : s.GetGuid(2), s.GetBoolean(3));
        }
    }

    /// <summary>BolumSonuclari tablosu.</summary>
    public class BolumSonucuDeposu : SqliteDepo<BolumSonucu>
    {
        protected override string Tablo { get { return "BolumSonuclari"; } }

        protected override string KaydetSql
        {
            get
            {
                return @"
INSERT INTO BolumSonuclari (Id, OlusturmaTarihi, Bolum, EnIyiPuan, EnIyiSaniye)
VALUES ($Id, $OlusturmaTarihi, $Bolum, $EnIyiPuan, $EnIyiSaniye)
ON CONFLICT (Id) DO UPDATE SET EnIyiPuan = excluded.EnIyiPuan, EnIyiSaniye = excluded.EnIyiSaniye";
            }
        }

        protected override void Doldur(SqliteParameterCollection p, BolumSonucu b)
        {
            p.AddWithValue("$Bolum", b.Bolum);
            p.AddWithValue("$EnIyiPuan", b.EnIyiPuan);
            p.AddWithValue("$EnIyiSaniye", b.EnIyiSaniye);
        }

        protected override BolumSonucu Olustur(SqliteDataReader s)
        {
            return new BolumSonucu(s.GetGuid(0), s.GetDateTime(1), s.GetInt32(2), s.GetInt32(3), s.GetDouble(4));
        }
    }
}

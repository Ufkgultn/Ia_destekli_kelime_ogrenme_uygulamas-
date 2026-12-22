using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>
    /// Kullanıcının bottan istediği iş. Her alt sınıf kendi yapay zeka talimatını (prompt)
    /// ve internet yokken verilecek cevabı kendisi bilir (ÇOK BİÇİMLİLİK).
    /// </summary>
    public abstract class BotKomutu
    {
        protected BotKomutu(string girdi, string seviye)
        {
            Girdi = (girdi ?? string.Empty).Trim();
            Seviye = string.IsNullOrEmpty(seviye) ? "A2" : seviye;
        }

        public string Girdi { get; private set; }
        public string Seviye { get; private set; }

        /// <summary>Yapay zekaya gönderilecek talimat.</summary>
        public abstract string IstemOlustur();

        /// <summary>Yerleşik sözlükten üretilen cevap.</summary>
        public abstract BotYaniti SozluktenYanitla(YerlesikSozluk sozluk);

        protected static BotYaniti Bulunamadi(string girdi)
        {
            return new BotYaniti("\"" + girdi + "\" yerleşik sözlükte yok. Her kelimeyi çevirebilmem için " +
                                 "Ayarlar ekranından ücretsiz Gemini API anahtarını eklemelisin.");
        }
    }

    /// <summary>Yazılan kelimenin karşılığını bulur.</summary>
    public class CeviriKomutu : BotKomutu
    {
        public CeviriKomutu(string girdi, string seviye) : base(girdi, seviye) { }

        public override string IstemOlustur()
        {
            return "Şu ifadeyi çevir: \"" + Girdi + "\". Türkçe ise İngilizcesini, İngilizce ise Türkçesini ver. " +
                   "'mesaj' alanında karşılığını ve kullanım farklarını en fazla 2 kısa cümleyle açıkla. " +
                   "'kelimeler' alanına en yaygın karşılığı, varsa en çok 2 alternatifiyle birlikte ekle. " +
                   "Örnek cümleler " + Seviye + " seviyesinde olsun.";
        }

        public override BotYaniti SozluktenYanitla(YerlesikSozluk sozluk)
        {
            List<Kelime> bulunan = sozluk.Ara(Girdi);
            if (bulunan.Count == 0) return Bulunamadi(Girdi);
            return new BotYaniti(string.Join("\n", bulunan.Select(k => k.Ingilizce + " → " + k.Turkce)), bulunan);
        }
    }

    /// <summary>Verilen konuda yeni kelimeler üretir.</summary>
    public class KelimeUretKomutu : BotKomutu
    {
        public const int Adet = 5;

        public KelimeUretKomutu(string girdi, string seviye) : base(girdi, seviye) { }

        public override string IstemOlustur()
        {
            return "\"" + Girdi + "\" konusunda " + Seviye + " seviyesinde, günlük hayatta işe yarayan " + Adet +
                   " İngilizce kelime üret ve hepsini 'kelimeler' alanına ekle. " +
                   "Bu sohbette daha önce verdiğin kelimeleri tekrar etme. 'mesaj' alanına tek cümlelik bir giriş yaz.";
        }

        public override BotYaniti SozluktenYanitla(YerlesikSozluk sozluk)
        {
            List<Kelime> secilen = sozluk.KonudanSec(Girdi, Adet);
            if (secilen.Count == 0)
                return new BotYaniti("Yerleşik sözlükte bu konu yok. Şunları deneyebilirsin: " +
                                     string.Join(", ", sozluk.Konular) + ".");
            return new BotYaniti("\"" + Girdi + "\" konusundan seçtiğim kelimeler:", secilen);
        }
    }

    /// <summary>Verilen kelimeyle örnek cümleler kurar.</summary>
    public class CumleKurKomutu : BotKomutu
    {
        public CumleKurKomutu(string girdi, string seviye) : base(girdi, seviye) { }

        public override string IstemOlustur()
        {
            return "\"" + Girdi + "\" ile " + Seviye + " seviyesinde 3 farklı İngilizce cümle kur. Girdi Türkçe ise önce " +
                   "İngilizce karşılığını bul. 'mesaj' alanına cümleleri numaralı yaz, her cümlenin altına Türkçe " +
                   "çevirisini ekle. 'kelimeler' alanına yalnızca bu kelimeyi ekle.";
        }

        public override BotYaniti SozluktenYanitla(YerlesikSozluk sozluk)
        {
            List<Kelime> bulunan = sozluk.Ara(Girdi);
            if (bulunan.Count == 0) return Bulunamadi(Girdi);
            if (bulunan.All(k => string.IsNullOrEmpty(k.OrnekCumle)))
                return new BotYaniti("Kelimeyi buldum ama yerleşik sözlükte örnek cümlesi yok. Cümle kurabilmem için " +
                                     "Ayarlar ekranından Gemini API anahtarını eklemelisin.", bulunan);
            return new BotYaniti(string.Join("\n\n", bulunan.Where(k => !string.IsNullOrEmpty(k.OrnekCumle)).Select(k => k.OrnekCumle + "\n" + k.OrnekCeviri)), bulunan);
        }
    }

    /// <summary>Serbest sohbet: gramer sorusu, İngilizce pratik, cümle düzeltme...</summary>
    public class SohbetKomutu : BotKomutu
    {
        public SohbetKomutu(string girdi, string seviye) : base(girdi, seviye) { }

        public override string IstemOlustur()
        {
            return Girdi + "\n\n(Öğrencinin seviyesi: " + Seviye + ". Mesajda öğretmeye değer yeni bir İngilizce kelime " +
                   "geçerse 'kelimeler' alanına ekle, yoksa boş bırak.)";
        }

        public override BotYaniti SozluktenYanitla(YerlesikSozluk sozluk)
        {
            List<Kelime> bulunan = sozluk.Ara(Girdi);
            if (bulunan.Count > 0)
                return new BotYaniti("Sözlükte bunu buldum:", bulunan);
            return new BotYaniti("Şu an yalnızca yerleşik sözlükle çalışıyorum, serbest sohbet için Ayarlar ekranından " +
                                 "Gemini API anahtarını eklemelisin. Çevir, Kelime üret ve Cümle kur düğmelerini şimdi de deneyebilirsin.");
        }
    }
}

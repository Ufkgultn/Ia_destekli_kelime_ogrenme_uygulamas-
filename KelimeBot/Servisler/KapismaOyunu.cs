using System;
using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;

namespace KelimeBot.Servisler
{
    /// <summary>
    /// Botla kapışmanın bir bölümü. 10 kelimeyi ilk bitiren kazanır.
    /// Ekrandan bağımsızdır; saat dışarıdan ZamanGecti ile ilerletilir.
    /// </summary>
    public class KapismaOyunu
    {
        public const int BolumSayisi = 30;
        public const int KelimeSayisi = 10;

        private readonly List<Soru> _sorular;

        public KapismaOyunu(UygulamaServisleri servisler, int bolum)
        {
            if (bolum < 1 || bolum > BolumSayisi) throw new ArgumentOutOfRangeException("bolum");
            Bolum = bolum;
            var rastgele = new Random();

            List<Kelime> havuz = Uygunlar(servisler.Kelimeler.Hepsi());
            if (havuz.Count < KelimeSayisi) havuz = Uygunlar(servisler.Sozluk.OxfordKelimeleri());
            List<string> anlamlar = havuz.Select(k => k.Turkce).ToList();

            _sorular = havuz.OrderBy(k => rastgele.Next()).Take(KelimeSayisi)
                .Select(k => (Soru)SoruFabrikasi.CoktanSecmeli(k, anlamlar, servisler.Sozluk.TurkceAnlamlar, rastgele))
                .ToList();
            Oyuncu = new Oyuncu(KelimeSayisi);
            Bot = new BotRakip(KelimeSayisi, bolum, rastgele);
        }

        public int Bolum { get; private set; }
        public Oyuncu Oyuncu { get; private set; }
        public BotRakip Bot { get; private set; }
        public int GecenSure { get; private set; }
        public bool Bitti { get { return Oyuncu.Bitirdi || Bot.Bitirdi; } }
        public bool OyuncuKazandi { get { return Oyuncu.Bitirdi; } }

        /// <summary>Oyuncunun önündeki soru; doğru bilinene kadar değişmez.</summary>
        public Soru Simdiki { get { return _sorular[Math.Min(Oyuncu.DogruSayisi, KelimeSayisi - 1)]; } }

        public void ZamanGecti(int milisaniye)
        {
            if (Bitti) return;
            GecenSure += milisaniye;
            // İki yarışmacıya da aynı metot çağrılır, her biri kendi davranışını gösterir
            foreach (Yarismaci yarismaci in new Yarismaci[] { Oyuncu, Bot }) yarismaci.ZamanGecti(milisaniye);
        }

        public bool Cevapla(string cevap)
        {
            if (Bitti || Oyuncu.Cezali) return false;
            bool dogruMu = Simdiki.Kontrol(cevap);
            Oyuncu.Cevapla(dogruMu);
            return dogruMu;
        }

        // "-de/-da" gibi ekler tek başına soru olarak anlamsız kalır
        private static List<Kelime> Uygunlar(IEnumerable<Kelime> kelimeler)
        {
            return kelimeler.Where(k => !k.Turkce.StartsWith("-") && !k.Turkce.StartsWith("(")).ToList();
        }
    }
}

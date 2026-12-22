using System;
using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;

namespace KelimeBot.Servisler
{
    /// <summary>Bir quiz oturumunu yönetir: kelimeleri seçer, soruları üretir, puanı tutar.</summary>
    public class QuizYoneticisi
    {
        public const int EnAzKelime = 4;

        private readonly UygulamaServisleri _servisler;
        private readonly Random _rastgele = new Random();
        private readonly List<Soru> _sorular;
        private int _sira;

        public QuizYoneticisi(UygulamaServisleri servisler, int soruSayisi)
        {
            _servisler = servisler;
            IList<Kelime> hepsi = servisler.Kelimeler.Hepsi();
            if (hepsi.Count < EnAzKelime)
                throw new InvalidOperationException("Quiz için listende en az " + EnAzKelime + " kelime olmalı.");

            // Önce tekrar zamanı gelenler, sonra düşük kutudakiler, sonra daha önce yanlış yapılanlar
            _sorular = hepsi.OrderByDescending(k => k.TekrarZamaniGeldi)
                            .ThenBy(k => k.Kutu)
                            .ThenByDescending(k => k.YanlisSayisi > 0)
                            .ThenBy(k => _rastgele.Next())
                            .Take(soruSayisi)
                            .Select((k, i) => SoruUret(k, i, hepsi))
                            .OrderBy(s => _rastgele.Next())
                            .ToList();
        }

        public int Toplam { get { return _sorular.Count; } }
        public int Sira { get { return _sira + 1; } }
        public int Dogru { get; private set; }
        public bool Bitti { get { return _sira >= _sorular.Count; } }
        public Soru Simdiki { get { return _sorular[_sira]; } }

        public bool Cevapla(string cevap)
        {
            bool dogruMu = Simdiki.Kontrol(cevap);
            if (dogruMu) Dogru++;
            _servisler.CevapKaydet(Simdiki.Kelime, dogruMu);
            return dogruMu;
        }

        public void Ilerle() { _sira++; }

        // Üç farklı soru türü üretilir ama hepsi "Soru" olarak kullanılır (ÇOK BİÇİMLİLİK)
        private Soru SoruUret(Kelime kelime, int no, IList<Kelime> hepsi)
        {
            switch (no % 3)
            {
                case 1:
                    return new YazmaSorusu(kelime, hepsi.Where(k => kelime.AyniAnlamda(k.Turkce)).Select(k => k.Ingilizce));
                case 2:
                    if (BoslukDoldurmaSorusu.Uygun(kelime)) return new BoslukDoldurmaSorusu(kelime);
                    break;
            }
            return SoruFabrikasi.CoktanSecmeli(kelime, hepsi.Select(k => k.Turkce), _servisler.Sozluk.TurkceAnlamlar, _rastgele);
        }
    }
}

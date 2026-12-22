using System;
using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;
using KelimeBot.Veri;
using KelimeBot.YapayZeka;

namespace KelimeBot.Servisler
{
    /// <summary>
    /// Ekranların ortak kullandığı nesneleri tek yerde toplar.
    /// Hangi yapay zeka sınıfının kullanılacağına yalnızca burası karar verir.
    /// </summary>
    public class UygulamaServisleri : IDisposable
    {
        public UygulamaServisleri()
        {
            Veritabani.Hazirla();
            Ayarlar = Ayarlar.Yukle();
            Kelimeler = new KelimeDeposu();
            Kayitlar = new CalismaKaydiDeposu();
            Bolumler = new BolumSonucuDeposu();
            Sozluk = new YerlesikSozluk();
            Ses = new SeslendirmeServisi();

            if (!Ayarlar.OxfordEklendi)
            {
                OxfordEkle();
                Ayarlar.OxfordEklendi = true;
                Ayarlar.Kaydet();
            }
        }

        /// <summary>Kelime listesi değişince ekranlara haber verir (OLAY / EVENT).</summary>
        public event EventHandler KelimelerDegisti;

        /// <summary>Widget açılınca, kapanınca veya süresi değişince tetiklenir.</summary>
        public event EventHandler WidgetAyariDegisti;

        public Ayarlar Ayarlar { get; private set; }
        public IDepo<Kelime> Kelimeler { get; private set; }
        public IDepo<CalismaKaydi> Kayitlar { get; private set; }
        public IDepo<BolumSonucu> Bolumler { get; private set; }
        public YerlesikSozluk Sozluk { get; private set; }
        public SeslendirmeServisi Ses { get; private set; }

        public IYapayZekaServisi YapayZeka
        {
            get
            {
                if (Ayarlar.AnahtarVar) return new GeminiServisi(Ayarlar.ApiAnahtari, Ayarlar.Model);
                return new CevrimdisiServis(Sozluk);
            }
        }

        public bool ListedeVar(string ingilizce)
        {
            return Kelimeler.Hepsi().Any(k => string.Equals(k.Ingilizce, ingilizce, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Kelime listede yoksa ekler. Zaten varsa false döner.</summary>
        public bool KelimeEkle(Kelime kelime)
        {
            if (ListedeVar(kelime.Ingilizce)) return false;
            Kelimeler.Ekle(kelime);
            DegisiklikBildir();
            return true;
        }

        /// <summary>Oxford listesinden kullanıcıda eksik olan kelimeler.</summary>
        public List<Kelime> EksikOxfordKelimeleri()
        {
            var mevcut = new HashSet<string>(Kelimeler.Hepsi().Select(k => k.Ingilizce), StringComparer.OrdinalIgnoreCase);
            return Sozluk.OxfordKelimeleri().Where(k => !mevcut.Contains(k.Ingilizce)).ToList();
        }

        public void OxfordEkle()
        {
            Kelimeler.EkleHepsi(EksikOxfordKelimeleri());
            DegisiklikBildir();
        }

        public void OgrenildiIsaretle(Kelime kelime, bool ogrenildi)
        {
            kelime.OgrenildiIsaretle(ogrenildi);
            KelimeGuncelle();
        }

        public void BolumKaydet(int bolum, int puan, double saniye)
        {
            BolumSonucu eski = Bolumler.Hepsi().FirstOrDefault(b => b.Bolum == bolum);
            if (eski == null)
            {
                Bolumler.Ekle(new BolumSonucu(bolum, puan, saniye));
                return;
            }
            eski.Guncelle(puan, saniye);
            Bolumler.Kaydet();
        }

        public void WidgetAyariKaydet(bool acik, int saniye)
        {
            Ayarlar.WidgetAcik = acik;
            Ayarlar.WidgetSaniye = saniye;
            Ayarlar.Kaydet();
            if (WidgetAyariDegisti != null) WidgetAyariDegisti(this, EventArgs.Empty);
        }

        public void KelimeSil(Kelime kelime)
        {
            Kelimeler.Sil(kelime);
            DegisiklikBildir();
        }

        public void KelimeGuncelle()
        {
            Kelimeler.Kaydet();
            DegisiklikBildir();
        }

        public void CevapKaydet(Kelime kelime, bool dogruMu)
        {
            kelime.CevapKaydet(dogruMu);
            Kayitlar.Ekle(new CalismaKaydi(kelime.Id, dogruMu));
            KelimeGuncelle();
        }

        public void Dispose() { Ses.Dispose(); }

        private void DegisiklikBildir()
        {
            EventHandler olay = KelimelerDegisti;
            if (olay != null) olay(this, EventArgs.Empty);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>Kaynaklar klasöründeki sozluk.txt (örnek cümleli) ve oxford1000.txt (kelime ve anlam) dosyalarını okur ve arar.</summary>
    public class YerlesikSozluk
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");
        private readonly List<Satir> _satirlar = new List<Satir>();
        private readonly List<Satir> _oxford = new List<Satir>();
        private readonly Random _rastgele = new Random();

        public YerlesikSozluk()
        {
            foreach (string[] p in DosyaOku("sozluk.txt")) _satirlar.Add(new Satir(p));

            // Örnek cümleli kaydı olan kelimede o kayıt kullanılır, diğerleri yeni satır olarak eklenir
            var mevcut = _satirlar.ToDictionary(s => s.Ingilizce, StringComparer.OrdinalIgnoreCase);
            foreach (string[] p in DosyaOku("oxford1000.txt"))
            {
                Satir satir;
                if (!mevcut.TryGetValue(p[0], out satir))
                {
                    satir = new Satir(new[] { p[0], p[1], p[2], p[3], "oxford", "", "", "" });
                    _satirlar.Add(satir);
                }
                _oxford.Add(satir);
            }
        }

        private static IEnumerable<string[]> DosyaOku(string ad)
        {
            Assembly program = typeof(YerlesikSozluk).Assembly;
            using (var akis = program.GetManifestResourceStream("KelimeBot.Kaynaklar." + ad))
            using (var okuyucu = new StreamReader(akis))
            {
                string satir;
                while ((satir = okuyucu.ReadLine()) != null)
                    if (satir.Contains("|")) yield return satir.Split('|');
            }
        }

        /// <summary>The Oxford 3000 listesinin ilk 1000 kelimesi (A1 ve A2).</summary>
        public List<Kelime> OxfordKelimeleri() { return _oxford.Select(s => s.KelimeOlustur()).ToList(); }

        public IEnumerable<string> Konular { get { return _satirlar.Select(s => s.Konu).Distinct(); } }

        public IEnumerable<string> TurkceAnlamlar { get { return _satirlar.Select(s => s.Turkce); } }

        /// <summary>Türkçe veya İngilizce aramada tam eşleşenleri döndürür.</summary>
        public List<Kelime> Ara(string metin)
        {
            string en = metin.Trim().ToLowerInvariant();
            string tr = metin.Trim().ToLower(Turkce);
            return _satirlar.Where(s => s.Ingilizce.ToLowerInvariant() == en || Kelime.AnlamlariAyir(s.Turkce).Contains(tr))
                            .Select(s => s.KelimeOlustur()).ToList();
        }

        public List<Kelime> KonudanSec(string metin, int adet)
        {
            string aranan = metin.Trim().ToLower(Turkce);
            return _satirlar.Where(s => aranan.Contains(s.Konu) || s.Konu.Contains(aranan))
                            .OrderBy(s => _rastgele.Next()).Take(adet)
                            .Select(s => s.KelimeOlustur()).ToList();
        }

        // Yalnızca bu sınıfın kullandığı iç sınıf
        private class Satir
        {
            private readonly string[] _p;
            public Satir(string[] p) { _p = p; }
            public string Ingilizce { get { return _p[0]; } }
            public string Turkce { get { return _p[1]; } }
            public string Seviye { get { return _p[3]; } }
            public string Konu { get { return _p[4]; } }

            public Kelime KelimeOlustur()
            {
                return new Kelime(_p[0], _p[1])
                {
                    Tur = _p[2], Seviye = _p[3], Telaffuz = _p[5], OrnekCumle = _p[6], OrnekCeviri = _p[7]
                };
            }
        }
    }
}

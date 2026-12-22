using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace KelimeBot.Modeller
{
    /// <summary>
    /// Quiz sorularının soyut atası. Quiz ekranı sorunun türünü bilmez,
    /// yalnızca bu sınıfın üyelerini kullanır (ÇOK BİÇİMLİLİK).
    /// </summary>
    public abstract class Soru
    {
        protected Soru(Kelime kelime)
        {
            if (kelime == null) throw new ArgumentNullException("kelime");
            Kelime = kelime;
        }

        public Kelime Kelime { get; private set; }

        public abstract string Baslik { get; }
        public abstract string Metin { get; }
        public abstract string DogruCevap { get; }

        /// <summary>Şıklı olmayan sorularda boş döner; ekran o zaman yazı kutusu gösterir.</summary>
        public virtual IList<string> Secenekler { get { return new string[0]; } }

        public virtual bool Kontrol(string cevap)
        {
            return Sadelestir(cevap) == Sadelestir(DogruCevap);
        }

        // İngilizce karşılaştırmada InvariantCulture şart: Türkçe Windows'ta "I".ToLower() = "ı" olur.
        protected static string Sadelestir(string metin)
        {
            string s = (metin ?? string.Empty).Trim().ToLowerInvariant();
            if (s.StartsWith("to ", StringComparison.Ordinal)) s = s.Substring(3).Trim();
            return s;
        }
    }

    /// <summary>İngilizcesi verilen kelimenin Türkçesini 4 şıktan seçme.</summary>
    public class CoktanSecmeliSoru : Soru
    {
        private readonly List<string> _secenekler;

        public CoktanSecmeliSoru(Kelime kelime, IEnumerable<string> yanlisSecenekler, Random rastgele)
            : base(kelime)
        {
            _secenekler = yanlisSecenekler.Concat(new[] { kelime.Turkce })
                                          .OrderBy(x => rastgele.Next())
                                          .ToList();
        }

        public override string Baslik { get { return "Bu kelimenin Türkçesi hangisi?"; } }
        public override string Metin { get { return Kelime.Ingilizce; } }
        public override string DogruCevap { get { return Kelime.Turkce; } }
        public override IList<string> Secenekler { get { return _secenekler; } }

        public override bool Kontrol(string cevap)
        {
            return string.Compare(cevap, DogruCevap, true, new CultureInfo("tr-TR")) == 0;
        }
    }

    /// <summary>Türkçesi verilen kelimenin İngilizcesini yazma.</summary>
    public class YazmaSorusu : Soru
    {
        private readonly List<string> _esAnlamlilar;

        public YazmaSorusu(Kelime kelime, IEnumerable<string> esAnlamlilar = null) : base(kelime)
        {
            _esAnlamlilar = (esAnlamlilar ?? new string[0]).ToList();
        }

        /// <summary>Aynı anlama gelen başka bir kelime de doğru sayılır (bye / goodbye gibi).</summary>
        public override bool Kontrol(string cevap)
        {
            return base.Kontrol(cevap) || _esAnlamlilar.Any(e => Sadelestir(e) == Sadelestir(cevap));
        }

        public override string Baslik { get { return "İngilizcesini yaz"; } }
        public override string Metin { get { return Kelime.Turkce; } }
        public override string DogruCevap { get { return Kelime.Ingilizce; } }
    }

    /// <summary>Örnek cümlede boş bırakılan kelimeyi yazma.</summary>
    public class BoslukDoldurmaSorusu : Soru
    {
        private readonly string _bosluklu;

        public BoslukDoldurmaSorusu(Kelime kelime) : base(kelime)
        {
            if (!Uygun(kelime))
                throw new ArgumentException("Bu kelimenin örnek cümlesi boşluk doldurmaya uygun değil.");
            int yer = Yer(kelime);
            _bosluklu = kelime.OrnekCumle.Remove(yer, kelime.Ingilizce.Length).Insert(yer, "______");
        }

        /// <summary>Örnek cümle, kelimeyi ayrı bir sözcük olarak içeriyor mu?</summary>
        public static bool Uygun(Kelime kelime) { return Yer(kelime) >= 0; }

        public override string Baslik { get { return "Boşluğu doldur"; } }

        public override string Metin
        {
            get
            {
                return string.IsNullOrWhiteSpace(Kelime.OrnekCeviri)
                    ? _bosluklu
                    : _bosluklu + Environment.NewLine + "(" + Kelime.OrnekCeviri + ")";
            }
        }

        public override string DogruCevap { get { return Kelime.Ingilizce; } }

        private static int Yer(Kelime k)
        {
            string cumle = k.OrnekCumle;
            if (string.IsNullOrEmpty(cumle)) return -1;
            int yer = cumle.IndexOf(k.Ingilizce, StringComparison.OrdinalIgnoreCase);
            while (yer >= 0)
            {
                int son = yer + k.Ingilizce.Length;
                bool solAcik = yer == 0 || !char.IsLetter(cumle[yer - 1]);
                bool sagAcik = son == cumle.Length || !char.IsLetter(cumle[son]);
                if (solAcik && sagAcik) return yer;
                yer = cumle.IndexOf(k.Ingilizce, yer + 1, StringComparison.OrdinalIgnoreCase);
            }
            return -1;
        }
    }
}

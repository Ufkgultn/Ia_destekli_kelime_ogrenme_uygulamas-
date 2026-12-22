using System;

namespace KelimeBot.Servisler
{
    /// <summary>
    /// Kapışmadaki bir yarışmacı (SOYUTLAMA). Puanlama kuralı burada bir kez yazılır;
    /// zaman geçince ne yapılacağını oyuncu ve bot kendisi belirler (ÇOK BİÇİMLİLİK).
    /// </summary>
    public abstract class Yarismaci
    {
        public const int DogruPuani = 2;
        public const int YanlisPuani = -1;

        private readonly int _hedef;

        protected Yarismaci(int hedef) { _hedef = hedef; }

        public int DogruSayisi { get; private set; }
        public int YanlisSayisi { get; private set; }
        public int Puan { get { return DogruSayisi * DogruPuani + YanlisSayisi * YanlisPuani; } }
        public bool Bitirdi { get { return DogruSayisi >= _hedef; } }

        /// <summary>Oyun saati her ilerlediğinde çağrılır.</summary>
        public abstract void ZamanGecti(int milisaniye);

        protected void DogruYap() { if (!Bitirdi) DogruSayisi++; }

        protected void YanlisYap() { if (!Bitirdi) YanlisSayisi++; }
    }

    /// <summary>Kullanıcı. Yanlıştan sonra kısa süre bekler, rastgele tıklayarak kazanamaz.</summary>
    public class Oyuncu : Yarismaci
    {
        public const int CezaSuresi = 1000;
        private int _ceza;

        public Oyuncu(int hedef) : base(hedef) { }

        public bool Cezali { get { return _ceza > 0; } }

        public void Cevapla(bool dogruMu)
        {
            if (Cezali) return;
            if (dogruMu) { DogruYap(); return; }
            YanlisYap();
            _ceza = CezaSuresi;
        }

        public override void ZamanGecti(int milisaniye) { _ceza = Math.Max(0, _ceza - milisaniye); }
    }

    /// <summary>Bot. Bölüm ilerledikçe hızlanır ve daha az hata yapar.</summary>
    public class BotRakip : Yarismaci
    {
        private const double YavasSure = 6000; // 1. bölümde kelime başına ortalama süre (ms)
        private const double HizliSure = 1600; // son bölümde

        private readonly Random _rastgele;
        private double _kalan;

        public BotRakip(int hedef, int bolum, Random rastgele) : base(hedef)
        {
            _rastgele = rastgele;
            double oran = (bolum - 1) / (double)(KapismaOyunu.BolumSayisi - 1);
            KelimeSuresi = SureHesapla(bolum);
            HataOrani = 0.20 - 0.15 * oran;
            _kalan = YeniSure();
        }

        public double KelimeSuresi { get; private set; }
        public double HataOrani { get; private set; }

        /// <summary>Her bölümde aynı oranda kısalır: 6 saniyeden 1,6 saniyeye.</summary>
        public static double SureHesapla(int bolum)
        {
            double oran = (bolum - 1) / (double)(KapismaOyunu.BolumSayisi - 1);
            return YavasSure * Math.Pow(HizliSure / YavasSure, oran);
        }

        public override void ZamanGecti(int milisaniye)
        {
            _kalan -= milisaniye;
            while (_kalan <= 0 && !Bitirdi)
            {
                if (_rastgele.NextDouble() < HataOrani) YanlisYap();
                else DogruYap();
                _kalan += YeniSure();
            }
        }

        // Makine gibi durmasın diye süre %30 oynar
        private double YeniSure() { return KelimeSuresi * (0.7 + 0.6 * _rastgele.NextDouble()); }
    }
}

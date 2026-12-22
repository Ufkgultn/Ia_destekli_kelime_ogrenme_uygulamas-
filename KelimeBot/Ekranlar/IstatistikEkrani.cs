using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DevExpress.XtraCharts;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>Öğrenme durumunu sayılar ve grafiklerle gösterir.</summary>
    public partial class IstatistikEkrani : EkranTemeli
    {
        private readonly Series _dogru = new Series("Doğru", ViewType.StackedBar);
        private readonly Series _yanlis = new Series("Yanlış", ViewType.StackedBar);
        private readonly Series _kutular = new Series("Kelime sayısı", ViewType.Bar);

        public IstatistikEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            GrafikHazirla(grafikGunler, "Son 7 günde verilen cevaplar", _dogru, _yanlis);
            _dogru.View.Color = Tema.Dogru;
            _yanlis.View.Color = Tema.Yanlis;
            grafikGunler.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            grafikGunler.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
            grafikGunler.Legend.Direction = LegendDirection.LeftToRight;

            GrafikHazirla(grafikKutular, "Kelimelerin kutulara dağılımı", _kutular);
            _kutular.View.Color = Tema.Vurgu;
            _kutular.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            grafikKutular.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        public override void EkranAcildi()
        {
            IList<Kelime> kelimeler = Servisler.Kelimeler.Hepsi();
            IList<CalismaKaydi> kayitlar = Servisler.Kayitlar.Hepsi();

            lblToplam.Text = kelimeler.Count.ToString();
            lblOgrenilen.Text = kelimeler.Count(k => k.Ogrenildi).ToString();
            lblTekrar.Text = kelimeler.Count(k => k.TekrarZamaniGeldi).ToString();
            lblBasari.Text = kayitlar.Count == 0
                ? "-"
                : "%" + kayitlar.Count(k => k.DogruMu) * 100 / kayitlar.Count;

            double enCok = 0;
            _dogru.Points.Clear();
            _yanlis.Points.Clear();
            for (int i = 6; i >= 0; i--)
            {
                DateTime gun = DateTime.Today.AddDays(-i);
                string ad = gun.ToString("d MMM", new CultureInfo("tr-TR"));
                var gunluk = kayitlar.Where(k => k.OlusturmaTarihi.Date == gun).ToList();
                _dogru.Points.Add(new SeriesPoint(ad, gunluk.Count(k => k.DogruMu)));
                _yanlis.Points.Add(new SeriesPoint(ad, gunluk.Count(k => !k.DogruMu)));
                enCok = Math.Max(enCok, gunluk.Count);
            }

            _kutular.Points.Clear();
            for (int kutu = 1; kutu <= Kelime.SonKutu; kutu++)
            {
                string ad = kutu == 1 ? "1 (yeni)" : kutu == Kelime.SonKutu ? "5 (öğrenildi)" : kutu.ToString();
                _kutular.Points.Add(new SeriesPoint(ad, kelimeler.Count(k => k.Kutu == kutu)));
            }

            EkseniAyarla(grafikGunler, enCok);
            EkseniAyarla(grafikKutular, kelimeler.GroupBy(k => k.Kutu).Select(g => g.Count()).DefaultIfEmpty(0).Max());
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            string dosya = PdfDosyasiSor("Wordlet Öğrenme Raporu");
            if (dosya == null) return;
            string[] satirlar =
            {
                "Toplam kelime: " + lblToplam.Text,
                "Öğrenilen kelime: " + lblOgrenilen.Text,
                "Tekrar bekleyen kelime: " + lblTekrar.Text,
                "Quizlerde doğru cevap oranı: " + lblBasari.Text,
                "Botla kapışmada geçilen bölüm: " + Servisler.Bolumler.Hepsi().Count + "/" + KapismaOyunu.BolumSayisi
            };
            PdfKaydet(dosya, () => PdfRaporu.Istatistik(satirlar, new[] { grafikGunler, grafikKutular }, dosya));
        }

        private static void GrafikHazirla(ChartControl grafik, string baslik, params Series[] seriler)
        {
            grafik.Series.AddRange(seriler);
            grafik.Titles.Add(new ChartTitle { Text = baslik, DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 12f) });
            foreach (Series s in seriler) s.ArgumentScaleType = ScaleType.Qualitative;
        }

        // Adet kesirli olamaz: eksen çizgileri tam sayılara denk getirilir
        private static void EkseniAyarla(ChartControl grafik, double enBuyuk)
        {
            AxisY eksen = ((XYDiagram)grafik.Diagram).AxisY;
            eksen.NumericScaleOptions.AutoGrid = false;
            eksen.NumericScaleOptions.GridAlignment = NumericGridAlignment.Ones;
            eksen.NumericScaleOptions.GridSpacing = Math.Max(1, Math.Ceiling(enBuyuk / 6));
            eksen.WholeRange.SetMinMaxValues(0, Math.Max(4, enBuyuk + 1));
        }
    }
}

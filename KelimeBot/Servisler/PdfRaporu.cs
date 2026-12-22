using System;
using System.Drawing;
using System.Globalization;
using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Printing;
using DevExpress.XtraGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;

namespace KelimeBot.Servisler
{
    /// <summary>Kelime listesini ve istatistikleri PDF dosyasına aktarır (DevExpress XtraPrinting).</summary>
    public static class PdfRaporu
    {
        private const float SayfaEni = 650;

        public static void KelimeListesi(GridControl tablo, string altBaslik, string dosya)
        {
            using (var sistem = new PrintingSystem())
            using (var link = new PrintableComponentLink(sistem) { Component = tablo })
            {
                SayfaAyarla(link);
                link.CreateReportHeaderArea += (s, e) => BaslikCiz(e.Graph, "Wordlet - Kelime Listesi", altBaslik);
                link.CreateDocument();
                link.ExportToPdf(dosya);
            }
        }

        public static void Istatistik(string[] satirlar, ChartControl[] grafikler, string dosya)
        {
            using (var sistem = new PrintingSystem())
            using (var rapor = new CompositeLink(sistem))
            {
                SayfaAyarla(rapor);
                var ozet = new Link(sistem);
                ozet.CreateDetailArea += (s, e) =>
                {
                    float y = BaslikCiz(e.Graph, "Wordlet - Öğrenme Raporu", "");
                    e.Graph.Font = new Font("Segoe UI", 11f);
                    foreach (string satir in satirlar)
                    {
                        e.Graph.DrawString(satir, Color.Black, new RectangleF(0, y, SayfaEni, 24), BorderSide.None);
                        y += 24;
                    }
                };
                rapor.Links.Add(ozet);
                foreach (ChartControl g in grafikler)
                {
                    g.OptionsPrint.SizeMode = PrintSizeMode.Zoom;
                    rapor.Links.Add(new PrintableComponentLink(sistem) { Component = g });
                }
                rapor.CreateDocument();
                rapor.ExportToPdf(dosya);
            }
        }

        private static float BaslikCiz(BrickGraphics g, string baslik, string altBaslik)
        {
            g.StringFormat = new BrickStringFormat(StringAlignment.Near);
            g.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            g.DrawString(baslik, Color.FromArgb(31, 79, 216), new RectangleF(0, 0, SayfaEni, 34), BorderSide.None);
            g.Font = new Font("Segoe UI", 9f);
            string tarih = DateTime.Now.ToString("d MMMM yyyy HH:mm", new CultureInfo("tr-TR"));
            string alt = altBaslik.Length > 0 ? altBaslik + "   |   " + tarih : tarih;
            g.DrawString(alt, Color.DimGray, new RectangleF(0, 34, SayfaEni, 28), BorderSide.None);
            return 70;
        }

        private static void SayfaAyarla(LinkBase link)
        {
            link.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
            link.Margins = new System.Drawing.Printing.Margins(80, 80, 70, 70);
        }
    }
}

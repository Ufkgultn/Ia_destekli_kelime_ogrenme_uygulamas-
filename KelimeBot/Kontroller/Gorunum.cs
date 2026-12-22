using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace KelimeBot.Kontroller
{
    /// <summary>Açık/koyu tema ve ortak renkler.</summary>
    public static class Tema
    {
        public static readonly Color Vurgu = Color.FromArgb(0, 103, 192);
        public static readonly Color Dogru = Color.FromArgb(22, 145, 80);
        public static readonly Color Yanlis = Color.FromArgb(206, 53, 53);

        public static void Uygula(bool koyu)
        {
            UserLookAndFeel.Default.SetSkinStyle(koyu ? SkinSvgPalette.WXI.Darkness : SkinSvgPalette.WXI.Default);
        }

        public static Color Zemin { get { return LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.Control); } }
        public static Color Yazi { get { return LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.ControlText); } }

        /// <summary>Zemin ile yazı rengini karıştırır; iki temada da okunur ara tonlar verir.</summary>
        public static Color Ton(double yaziOrani)
        {
            Color z = Zemin, y = Yazi;
            return Color.FromArgb(
                (int)(z.R + (y.R - z.R) * yaziOrani),
                (int)(z.G + (y.G - z.G) * yaziOrani),
                (int)(z.B + (y.B - z.B) * yaziOrani));
        }

        /// <summary>Düğmeyi etkinken de kapalıyken de aynı renkte gösterir (doğru/yanlış şık).</summary>
        public static void Boya(SimpleButton dugme, Color renk)
        {
            dugme.Appearance.BackColor = renk;
            dugme.Appearance.ForeColor = Color.White;
            dugme.AppearanceDisabled.BackColor = renk;
            dugme.AppearanceDisabled.ForeColor = Color.White;
        }

        public static GraphicsPath YuvarlakKutu(Rectangle r, int yaricap)
        {
            int c = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, c, c, 180, 90);
            yol.AddArc(r.Right - c, r.Y, c, c, 270, 90);
            yol.AddArc(r.Right - c, r.Bottom - c, c, c, 0, 90);
            yol.AddArc(r.X, r.Bottom - c, c, c, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }

    /// <summary>Kaynaklar klasöründeki SVG simgeleri yükler.</summary>
    public static class Simge
    {
        private static readonly Dictionary<string, SvgImage> Bellek = new Dictionary<string, SvgImage>();

        public static SvgImage Getir(string ad)
        {
            SvgImage resim;
            if (!Bellek.TryGetValue(ad, out resim))
            {
                using (var akis = typeof(Simge).Assembly.GetManifestResourceStream("KelimeBot.Kaynaklar." + ad + ".svg"))
                    resim = SvgImage.FromStream(akis);
                Bellek[ad] = resim;
            }
            return resim;
        }
    }

    /// <summary>DevExpress mesaj kutusu düğmelerinin Türkçesi.</summary>
    public class TurkceMetinler : Localizer
    {
        public override string GetLocalizedString(StringId id)
        {
            switch (id)
            {
                case StringId.XtraMessageBoxOkButtonText: return "Tamam";
                case StringId.XtraMessageBoxCancelButtonText: return "İptal";
                case StringId.XtraMessageBoxYesButtonText: return "Evet";
                case StringId.XtraMessageBoxNoButtonText: return "Hayır";
                default: return base.GetLocalizedString(id);
            }
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using KelimeBot.Modeller;

namespace KelimeBot.Kontroller
{
    /// <summary>
    /// Sohbet akışında görünen her şeyin soyut atası. Akış, öğenin balon mu kart mı olduğunu
    /// bilmeden yalnızca boyutunu sorar (ÇOK BİÇİMLİLİK).
    /// </summary>
    public abstract class SohbetOgesi : XtraUserControl
    {
        protected const TextFormatFlags YaziBicimi =
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;

        protected SohbetOgesi()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            Font = AppearanceObject.DefaultFont;
        }

        public virtual bool SagaYasli { get { return false; } }

        public abstract Size BoyutHesapla(int genislik);

        protected abstract void Ciz(Graphics g);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Ciz(e.Graphics);
        }

        // Ekran ölçeklemesine (%125, %150) göre piksel
        protected int P(int piksel) { return piksel * DeviceDpi / 96; }
    }

    /// <summary>Kullanıcının veya botun mesaj balonu.</summary>
    public class MesajBalonu : SohbetOgesi
    {
        private readonly Gonderen _gonderen;
        private readonly string _metin;

        public MesajBalonu(Gonderen gonderen, string metin)
        {
            _gonderen = gonderen;
            _metin = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            AccessibleName = _metin;
        }

        public override bool SagaYasli { get { return _gonderen == Gonderen.Kullanici; } }

        public override Size BoyutHesapla(int genislik)
        {
            int enFazla = Math.Max(P(160), genislik * 3 / 4);
            Size yazi = TextRenderer.MeasureText(_metin, Font, new Size(enFazla - P(28), int.MaxValue), YaziBicimi);
            return new Size(Math.Min(enFazla, yazi.Width + P(30)), yazi.Height + P(20));
        }

        protected override void Ciz(Graphics g)
        {
            var kutu = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var yol = Tema.YuvarlakKutu(kutu, P(10)))
            using (var firca = new SolidBrush(SagaYasli ? Tema.Vurgu : Tema.Ton(0.09)))
                g.FillPath(firca, yol);

            var alan = new Rectangle(P(14), P(10), Width - P(28), Height - P(16));
            TextRenderer.DrawText(g, _metin, Font, alan, SagaYasli ? Color.White : Tema.Yazi, YaziBicimi);
        }
    }

    /// <summary>Botun önerdiği kelimeyi gösteren kart: dinle ve listeye ekle düğmeleri vardır.</summary>
    public class KelimeKarti : SohbetOgesi
    {
        private readonly Kelime _kelime;
        private readonly Font _baslikYazisi;
        private readonly SimpleButton _dinle;
        private readonly SimpleButton _ekle;

        public KelimeKarti(Kelime kelime, bool listede)
        {
            _kelime = kelime;
            _baslikYazisi = new Font(Font.FontFamily, Font.Size + 3f, FontStyle.Bold);

            _dinle = new SimpleButton { ToolTip = "Dinle", AccessibleName = "Dinle: " + kelime.Ingilizce };
            _dinle.ImageOptions.SvgImage = Simge.Getir("ses");
            _dinle.ImageOptions.Location = ImageLocation.MiddleCenter;
            _dinle.Click += (s, e) => { if (DinleIstendi != null) DinleIstendi(this, EventArgs.Empty); };

            _ekle = new SimpleButton { Text = "Listeme ekle" };
            _ekle.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            _ekle.Appearance.Options.UseBackColor = true;
            _ekle.Click += (s, e) => { if (EkleIstendi != null) EkleIstendi(this, EventArgs.Empty); };

            Controls.Add(_dinle);
            Controls.Add(_ekle);
            if (listede) EklendiGoster();
        }

        public event EventHandler DinleIstendi;
        public event EventHandler EkleIstendi;

        public Kelime Kelime { get { return _kelime; } }

        public void EklendiGoster()
        {
            _ekle.Text = "Listende";
            _ekle.Enabled = false;
        }

        public override Size BoyutHesapla(int genislik)
        {
            int en = Math.Max(P(320), genislik * 3 / 4);
            int metinEni = MetinEni(en);
            int boy = P(12) + _baslikYazisi.Height + P(4) + Olc(_kelime.Turkce, metinEni);
            if (OrnekVar) boy += P(8) + Olc(_kelime.OrnekCumle, metinEni) + Olc(_kelime.OrnekCeviri, metinEni);
            return new Size(en, Math.Max(boy + P(12), P(92)));
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (_ekle == null) return;
            _ekle.SetBounds(Width - P(12) - P(116), P(12), P(116), P(32));
            _dinle.SetBounds(Width - P(12) - P(116), P(50), P(116), P(30));
        }

        protected override void Ciz(Graphics g)
        {
            var kutu = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var yol = Tema.YuvarlakKutu(kutu, P(10)))
            using (var kalem = new Pen(Tema.Ton(0.22)))
                g.DrawPath(kalem, yol);

            int x = P(14), y = P(12), en = MetinEni(Width);
            TextRenderer.DrawText(g, _kelime.Ingilizce, _baslikYazisi, new Point(x, y), Tema.Yazi, TextFormatFlags.NoPrefix);
            int baslikEni = TextRenderer.MeasureText(_kelime.Ingilizce, _baslikYazisi).Width;
            string bilgi = string.IsNullOrEmpty(_kelime.Telaffuz) ? "" : "/" + _kelime.Telaffuz + "/  ";
            bilgi += (_kelime.Tur + "  " + _kelime.Seviye).Trim();
            var bilgiAlani = new Rectangle(x + baslikEni, y, Math.Max(0, en - baslikEni), _baslikYazisi.Height);
            TextRenderer.DrawText(g, bilgi, Font, bilgiAlani, Tema.Ton(0.62),
                TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            y += _baslikYazisi.Height + P(4);
            y += Yaz(g, _kelime.Turkce, x, y, en, Tema.Yazi);
            if (!OrnekVar) return;
            y += P(8);
            y += Yaz(g, _kelime.OrnekCumle, x, y, en, Tema.Yazi);
            Yaz(g, _kelime.OrnekCeviri, x, y, en, Tema.Ton(0.62));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _baslikYazisi.Dispose();
            base.Dispose(disposing);
        }

        private bool OrnekVar { get { return !string.IsNullOrWhiteSpace(_kelime.OrnekCumle); } }

        private int MetinEni(int kartEni) { return kartEni - P(14) - P(116) - P(28); }

        private int Olc(string metin, int en)
        {
            if (string.IsNullOrEmpty(metin)) return 0;
            return TextRenderer.MeasureText(metin, Font, new Size(en, int.MaxValue), YaziBicimi).Height;
        }

        private int Yaz(Graphics g, string metin, int x, int y, int en, Color renk)
        {
            int boy = Olc(metin, en);
            TextRenderer.DrawText(g, metin, Font, new Rectangle(x, y, en, boy), renk, YaziBicimi);
            return boy;
        }
    }
}

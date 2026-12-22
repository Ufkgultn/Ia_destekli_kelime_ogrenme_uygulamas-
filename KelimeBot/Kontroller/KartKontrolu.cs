using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using KelimeBot.Modeller;

namespace KelimeBot.Kontroller
{
    /// <summary>Kart kaydırıldığında hangi yöne atıldığını taşır.</summary>
    public class KartAtildiEventArgs : EventArgs
    {
        public KartAtildiEventArgs(Kelime kelime, bool saga)
        {
            Kelime = kelime;
            Saga = saga;
        }

        public Kelime Kelime { get; private set; }
        public bool Saga { get; private set; }
    }

    /// <summary>Fareyle sağa/sola atılabilen, tıklayınca arkası dönen kelime kartı.</summary>
    public class KartKontrolu : XtraUserControl
    {
        private readonly Timer _zamanlayici = new Timer { Interval = 15 };
        private Kelime _kelime;
        private bool _anlamAcik;
        private int _kayma;          // kartın ortadan uzaklığı (piksel)
        private int _ucusYonu;       // -1 sola, +1 sağa uçuyor, 0 yerine dönüyor
        private int _farePozisyonu;
        private bool _basili;
        private bool _suruklendi;

        public KartKontrolu()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            _zamanlayici.Tick += Zamanlayici_Tick;
        }

        public event EventHandler<KartAtildiEventArgs> Atildi;

        /// <summary>Yeni kelime verilince kart ortaya ve ön yüzüne döner.</summary>
        public void Goster(Kelime kelime)
        {
            _zamanlayici.Stop();
            _kelime = kelime;
            _anlamAcik = false;
            _basili = false;
            _kayma = 0;
            _ucusYonu = 0;
            Invalidate();
        }

        public void Cevir()
        {
            if (_kelime == null) return;
            _anlamAcik = !_anlamAcik;
            Invalidate();
        }

        /// <summary>Kartı düğme veya klavyeyle atar.</summary>
        public void At(bool saga)
        {
            if (_kelime == null || _ucusYonu != 0) return;
            _ucusYonu = saga ? 1 : -1;
            _zamanlayici.Start();
        }

        private int Esik { get { return Math.Max(P(90), Width / 6); } }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _kelime == null || _ucusYonu != 0 || !KartAlani.Contains(e.Location)) return;
            _zamanlayici.Stop();
            _basili = true;
            _suruklendi = false;
            _farePozisyonu = e.X - _kayma;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = _kelime != null && (_basili || KartAlani.Contains(e.Location)) ? Cursors.Hand : Cursors.Default;
            if (!_basili) return;
            _kayma = e.X - _farePozisyonu;
            if (Math.Abs(_kayma) > P(6)) _suruklendi = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!_basili) return;
            _basili = false;
            if (!_suruklendi) { _kayma = 0; Cevir(); return; }
            if (Math.Abs(_kayma) >= Esik) At(_kayma > 0);
            else _zamanlayici.Start(); // yeterince çekilmedi: yerine döner
        }

        private void Zamanlayici_Tick(object sender, EventArgs e)
        {
            if (_ucusYonu == 0)
            {
                _kayma = _kayma * 6 / 10;
                if (Math.Abs(_kayma) < 3) { _kayma = 0; _zamanlayici.Stop(); }
                Invalidate();
                return;
            }

            _kayma += _ucusYonu * P(75);
            Invalidate();
            if (Math.Abs(_kayma) < Width) return;

            _zamanlayici.Stop();
            var bilgi = new KartAtildiEventArgs(_kelime, _ucusYonu > 0);
            _ucusYonu = 0;
            if (Atildi != null) Atildi(this, bilgi);
        }

        private Rectangle KartAlani
        {
            get
            {
                int en = Math.Min(Width - P(40), P(460)), boy = Math.Min(Height - P(30), P(300));
                return new Rectangle((Width - en) / 2, (Height - boy) / 2, en, boy);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Rectangle r = KartAlani;
            if (_kelime == null || r.Width < 50 || r.Height < 50) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Kart kaydıkça hafifçe eğilir
            g.TranslateTransform(Width / 2f + _kayma, Height / 2f);
            g.RotateTransform(_kayma * 10f / Math.Max(1, Width));
            g.TranslateTransform(-Width / 2f, -Height / 2f);

            bool kayiyor = Math.Abs(_kayma) > P(12);
            Color kenar = !kayiyor ? Tema.Ton(0.25) : _kayma > 0 ? Tema.Dogru : Tema.Yanlis;
            using (var yol = Tema.YuvarlakKutu(r, P(18)))
            using (var firca = new SolidBrush(Tema.Ton(0.06)))
            using (var kalem = new Pen(kenar, P(2)))
            {
                g.FillPath(firca, yol);
                g.DrawPath(kalem, yol);
            }

            string aile = AppearanceObject.DefaultFont.FontFamily.Name;
            int ic = P(24), x = r.X + ic, en = r.Width - 2 * ic;
            if (kayiyor)
                Yaz(g, _kayma > 0 ? "Öğrendim" : "Tekrar çalışacağım", aile, 12f, FontStyle.Bold, kenar, x, r.Y + P(18), en, P(28));
            else
                Yaz(g, (_kelime.Tur + "  " + _kelime.Seviye).Trim(), aile, 10f, FontStyle.Regular, Tema.Ton(0.6), x, r.Y + P(18), en, P(28));

            int ust = r.Y + r.Height / 5, alt = r.Y + r.Height * 52 / 100;
            Yaz(g, _kelime.Ingilizce, aile, 28f, FontStyle.Bold, Tema.Yazi, x, ust, en, P(60));
            if (!string.IsNullOrEmpty(_kelime.Telaffuz))
                Yaz(g, "/" + _kelime.Telaffuz + "/", aile, 11f, FontStyle.Regular, Tema.Ton(0.6), x, ust + P(58), en, P(26));

            if (!_anlamAcik)
            {
                Yaz(g, "Anlamını görmek için tıkla", aile, 11f, FontStyle.Regular, Tema.Ton(0.55), x, alt, en, P(40));
                return;
            }
            Yaz(g, _kelime.Turkce, aile, 17f, FontStyle.Regular, Tema.Yazi, x, alt, en, P(48));
            if (!string.IsNullOrEmpty(_kelime.OrnekCumle))
                Yaz(g, _kelime.OrnekCumle + "\n" + _kelime.OrnekCeviri, aile, 10f, FontStyle.Regular, Tema.Ton(0.7),
                    x, alt + P(50), en, r.Bottom - alt - P(58));
        }

        /// <summary>Metni alana sığana kadar küçülterek ortalar.</summary>
        internal static void Yaz(Graphics g, string metin, string aile, float punto, FontStyle stil, Color renk,
                                 int x, int y, int en, int boy)
        {
            if (string.IsNullOrEmpty(metin) || en <= 0 || boy <= 0) return;
            using (var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            using (var firca = new SolidBrush(renk))
            {
                for (float p = punto; ; p -= 1f)
                {
                    using (var yazi = new Font(aile, p, stil))
                    {
                        if (p > 8f && g.MeasureString(metin, yazi, en, bicim).Height > boy) continue;
                        g.DrawString(metin, yazi, firca, new RectangleF(x, y, en, boy), bicim);
                        return;
                    }
                }
            }
        }

        private int P(int piksel) { return piksel * DeviceDpi / 96; }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _zamanlayici.Dispose();
            base.Dispose(disposing);
        }
    }
}

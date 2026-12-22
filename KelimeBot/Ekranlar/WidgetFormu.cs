using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>
    /// Masaüstünde duran küçük kelime penceresi. Diğer pencerelerin arkasında kalır,
    /// iğne düğmesiyle en üste sabitlenebilir. Fareyle sürüklenip taşınır.
    /// </summary>
    public class WidgetFormu : XtraForm
    {
        private readonly UygulamaServisleri _servisler;
        private readonly Random _rastgele = new Random();
        private readonly Timer _zamanlayici = new Timer();
        private readonly List<SimpleButton> _dugmeler = new List<SimpleButton>();
        private Kelime _kelime;
        private Point _tutulanNokta;

        public WidgetFormu(UygulamaServisleri servisler)
        {
            _servisler = servisler;
            Text = "Wordlet Widget";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;

            DugmeEkle("ses", "Dinle", () => _servisler.Ses.Oku(_kelime.Ingilizce), true);
            DugmeEkle("onay", "Öğrendim", () => _servisler.OgrenildiIsaretle(_kelime, true), true);
            DugmeEkle("ileri", "Sonraki kelime", SonrakiKelime, false);
            DugmeEkle("igne", "En üste sabitle / bırak", SabitlemeyiDegistir, false);
            DugmeEkle("kapat", "Widget'ı kapat", Close, false);

            _zamanlayici.Tick += (s, e) => SonrakiKelime();
            _servisler.KelimelerDegisti += KelimelerDegisti;
            UserLookAndFeel.Default.StyleChanged += TemaDegisti;
            AyarlariUygula();
            SonrakiKelime();
        }

        /// <summary>Widget'a çift tıklanınca ana pencere istenir.</summary>
        public event EventHandler AnaPencereIstendi;

        public void AyarlariUygula()
        {
            _zamanlayici.Stop();
            _zamanlayici.Interval = _servisler.Ayarlar.WidgetSaniye * 1000;
            _zamanlayici.Start();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Size = new Size(P(300), P(150));
            using (var yol = Tema.YuvarlakKutu(new Rectangle(0, 0, Width, Height), P(14))) Region = new Region(yol);

            Rectangle ekran = Screen.PrimaryScreen.WorkingArea;
            var yer = new Point(_servisler.Ayarlar.WidgetX, _servisler.Ayarlar.WidgetY);
            bool ekranda = Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(new Rectangle(yer, Size)));
            Location = _servisler.Ayarlar.WidgetYeriVar && ekranda
                ? yer
                : new Point(ekran.Right - Width - P(24), ekran.Top + P(24));

            int kenar = P(28), x = Width - P(10) - kenar * _dugmeler.Count;
            foreach (SimpleButton dugme in _dugmeler)
            {
                dugme.SetBounds(x, Height - kenar - P(8), kenar, kenar);
                dugme.ImageOptions.SvgImageSize = new Size(P(15), P(15));
                x += kenar;
            }

            // Sahibi masaüstü olan pencere "Masaüstünü göster" ile gizlenmez
            IntPtr masaustu = FindWindow("Progman", null);
            if (masaustu != IntPtr.Zero) SetWindowLongPtr(Handle, SahipDegeri, masaustu);
            TopMost = _servisler.Ayarlar.WidgetUstte;
            if (!TopMost) ArkayaGonder();
        }

        private void SonrakiKelime()
        {
            IList<Kelime> hepsi = _servisler.Kelimeler.Hepsi();
            List<Kelime> adaylar = hepsi.Where(k => !k.Ogrenildi && k != _kelime).ToList();
            if (adaylar.Count > 0) _kelime = adaylar[_rastgele.Next(adaylar.Count)];
            else if (_kelime != null && (_kelime.Ogrenildi || !hepsi.Contains(_kelime))) _kelime = null;
            _zamanlayici.Stop();
            _zamanlayici.Start();
            Invalidate();
        }

        private void KelimelerDegisti(object sender, EventArgs e)
        {
            // Gösterilen kelime öğrenildi ya da silindiyse yenisine geç
            if (_kelime == null || _kelime.Ogrenildi || !_servisler.Kelimeler.Hepsi().Contains(_kelime)) SonrakiKelime();
            else Invalidate();
        }

        private void TemaDegisti(object sender, EventArgs e) { Invalidate(); }

        private void SabitlemeyiDegistir()
        {
            TopMost = !TopMost;
            _servisler.Ayarlar.WidgetUstte = TopMost;
            _servisler.Ayarlar.Kaydet();
            if (!TopMost) ArkayaGonder();
        }

        private void DugmeEkle(string simge, string ipucu, Action islem, bool kelimeGerekir)
        {
            var dugme = new SimpleButton
            {
                AllowFocus = false,
                PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light,
                ToolTip = ipucu,
                AccessibleName = ipucu
            };
            dugme.ImageOptions.SvgImage = Simge.Getir(simge);
            dugme.ImageOptions.Location = ImageLocation.MiddleCenter;
            dugme.Click += (s, e) => { if (!kelimeGerekir || _kelime != null) islem(); };
            _dugmeler.Add(dugme);
            Controls.Add(dugme);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (var firca = new SolidBrush(Tema.Zemin)) g.FillRectangle(firca, ClientRectangle);
            using (var yol = Tema.YuvarlakKutu(new Rectangle(0, 0, Width - 1, Height - 1), P(14)))
            using (var kalem = new Pen(Tema.Ton(0.25))) g.DrawPath(kalem, yol);

            string aile = AppearanceObject.DefaultFont.FontFamily.Name;
            int ic = P(14), en = Width - 2 * ic;
            if (_kelime == null)
            {
                KartKontrolu.Yaz(g, "Öğrenilecek kelime kalmadı", aile, 11f, FontStyle.Regular, Tema.Yazi, ic, P(20), en, P(80));
                return;
            }
            KartKontrolu.Yaz(g, _kelime.Ingilizce, aile, 20f, FontStyle.Bold, Tema.Yazi, ic, P(14), en, P(42));
            KartKontrolu.Yaz(g, _kelime.Turkce, aile, 13f, FontStyle.Regular, Tema.Yazi, ic, P(58), en, P(46));
            KartKontrolu.Yaz(g, (_kelime.Tur + "  " + _kelime.Seviye).Trim(), aile, 9f, FontStyle.Regular, Tema.Ton(0.6),
                             ic, Height - P(34), P(110), P(24));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _tutulanNokta = e.Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left)
                Location = new Point(Left + e.X - _tutulanNokta.X, Top + e.Y - _tutulanNokta.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _servisler.Ayarlar.WidgetYeriKaydet(Location);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (AnaPencereIstendi != null) AnaPencereIstendi(this, EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _servisler.KelimelerDegisti -= KelimelerDegisti;
                UserLookAndFeel.Default.StyleChanged -= TemaDegisti;
                _zamanlayici.Dispose();
            }
            base.Dispose(disposing);
        }

        private int P(int piksel) { return piksel * DeviceDpi / 96; }

        // ---- Windows API: pencereyi masaüstü katmanında tutmak için ----
        private const int SahipDegeri = -8;                    // GWLP_HWNDPARENT
        private static readonly IntPtr EnArka = new IntPtr(1); // HWND_BOTTOM

        // SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE
        private void ArkayaGonder() { SetWindowPos(Handle, EnArka, 0, 0, 0, 0, 0x1 | 0x2 | 0x10); }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!TopMost && IsHandleCreated && !Disposing && !IsDisposed) ArkayaGonder();
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindow(string sinif, string baslik);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr pencere, IntPtr sonra, int x, int y, int en, int boy, uint bayrak);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        private static extern IntPtr SetWindowLongPtr64(IntPtr pencere, int sira, IntPtr deger);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        private static extern IntPtr SetWindowLong32(IntPtr pencere, int sira, IntPtr deger);

        private static void SetWindowLongPtr(IntPtr pencere, int sira, IntPtr deger)
        {
            if (IntPtr.Size == 8) SetWindowLongPtr64(pencere, sira, deger);
            else SetWindowLong32(pencere, sira, deger);
        }
    }
}

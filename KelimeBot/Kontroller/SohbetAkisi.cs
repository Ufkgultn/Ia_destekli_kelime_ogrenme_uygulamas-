using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace KelimeBot.Kontroller
{
    /// <summary>Balon ve kartları alt alta dizen, kaydırılabilir sohbet alanı.</summary>
    public class SohbetAkisi : XtraScrollableControl
    {
        private readonly XtraUserControl _icerik = new XtraUserControl();
        private readonly List<SohbetOgesi> _ogeler = new List<SohbetOgesi>();

        public SohbetAkisi()
        {
            _icerik.Location = Point.Empty;
            Controls.Add(_icerik);
        }

        public void Ekle(params SohbetOgesi[] ogeler)
        {
            foreach (SohbetOgesi oge in ogeler)
            {
                _ogeler.Add(oge);
                _icerik.Controls.Add(oge);
            }
            Yerlestir();
            if (ogeler.Length == 0 || !IsHandleCreated) return;
            // Uzun cevaplarda baştan okunabilsin diye en alta değil, yeni gelen ilk öğeye kaydırılır
            SohbetOgesi ilk = ogeler[0];
            BeginInvoke(new Action(() =>
            {
                if (!ilk.IsDisposed) AutoScrollPosition = new Point(0, Math.Max(0, ilk.Top - 10));
            }));
        }

        public void Kaldir(SohbetOgesi oge)
        {
            _ogeler.Remove(oge);
            _icerik.Controls.Remove(oge);
            oge.Dispose();
            Yerlestir();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Yerlestir();
        }

        private void Yerlestir()
        {
            if (_icerik == null || ClientSize.Width < 50) return;
            int bosluk = 10 * DeviceDpi / 96;
            int en = ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            int kullanilir = en - 2 * bosluk;
            int y = bosluk;

            _icerik.SuspendLayout();
            foreach (SohbetOgesi oge in _ogeler)
            {
                Size boyut = oge.BoyutHesapla(kullanilir);
                int x = oge.SagaYasli ? en - bosluk - boyut.Width : bosluk;
                oge.Bounds = new Rectangle(new Point(x, y), boyut);
                y += boyut.Height + bosluk;
            }
            _icerik.Size = new Size(en, y);
            _icerik.ResumeLayout();
        }
    }
}

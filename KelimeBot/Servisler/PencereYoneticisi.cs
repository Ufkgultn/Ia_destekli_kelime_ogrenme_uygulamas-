using System;
using System.Windows.Forms;
using KelimeBot.Ekranlar;

namespace KelimeBot.Servisler
{
    /// <summary>
    /// Ana pencere ile widget'ın birlikte yaşamasını sağlar: widget açıkken ana pencere kapatılırsa
    /// yalnızca gizlenir, ikisi de kapanınca program biter.
    /// </summary>
    public class PencereYoneticisi : ApplicationContext
    {
        private readonly UygulamaServisleri _servisler;
        private AnaForm _anaForm;
        private WidgetFormu _widget;

        public PencereYoneticisi(UygulamaServisleri servisler, bool yalnizWidget)
        {
            _servisler = servisler;
            _servisler.WidgetAyariDegisti += (s, e) => WidgetiUygula();
            if (yalnizWidget) _servisler.Ayarlar.WidgetAcik = true;
            WidgetiUygula();
            if (!yalnizWidget) AnaPencereyiGoster();
        }

        public void AnaPencereyiGoster()
        {
            if (_anaForm == null)
            {
                _anaForm = new AnaForm(_servisler);
                _anaForm.FormClosing += AnaForm_FormClosing;
                _anaForm.FormClosed += (s, e) => ExitThread();
            }
            _anaForm.Show();
            if (_anaForm.WindowState == FormWindowState.Minimized) _anaForm.WindowState = FormWindowState.Normal;
            _anaForm.Activate();
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_widget == null || e.CloseReason != CloseReason.UserClosing) return;
            e.Cancel = true;
            _anaForm.Hide();
        }

        private void WidgetiUygula()
        {
            if (!_servisler.Ayarlar.WidgetAcik)
            {
                if (_widget != null) _widget.Close();
                return;
            }
            if (_widget != null)
            {
                _widget.AyarlariUygula();
                return;
            }
            _widget = new WidgetFormu(_servisler);
            _widget.AnaPencereIstendi += (s, e) => AnaPencereyiGoster();
            _widget.FormClosed += Widget_FormClosed;
            _widget.Show();
        }

        private void Widget_FormClosed(object sender, FormClosedEventArgs e)
        {
            _widget = null;
            if (e.CloseReason == CloseReason.UserClosing)
            {
                _servisler.Ayarlar.WidgetAcik = false;
                _servisler.Ayarlar.Kaydet();
            }
            if (_anaForm == null || !_anaForm.Visible) ExitThread();
        }
    }
}

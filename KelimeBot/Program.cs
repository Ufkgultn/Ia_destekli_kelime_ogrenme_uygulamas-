using System;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Servisler;

namespace KelimeBot
{
    internal static class Program
    {
        /// <summary>Windows açılışında yalnızca widget'ı göstermek için kullanılan parametre.</summary>
        public const string WidgetParametresi = "/widget";

        [STAThread]
        private static void Main(string[] parametreler)
        {
            // Program ikinci kez açılırsa veriler karışmasın: çalışan kopyanın penceresi öne getirilir
            using (var cagri = new EventWaitHandle(false, EventResetMode.AutoReset, "KelimeBot.PencereyiGoster"))
            {
                bool ilkKopya;
                using (new Mutex(true, "KelimeBot.TekKopya", out ilkKopya))
                {
                    if (ilkKopya) Calistir(parametreler.Contains(WidgetParametresi), cagri);
                    else cagri.Set();
                }
            }
        }

        private static void Calistir(bool yalnizWidget, EventWaitHandle cagri)
        {
            WindowsFormsSettings.SetDPIAware();
            WindowsFormsSettings.EnableFormSkins();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10f);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceMetinler();

            Application.ThreadException += BeklenmeyenHata;

            using (var servisler = new UygulamaServisleri())
            {
                Tema.Uygula(servisler.Ayarlar.KoyuTema);
                var yonetici = new PencereYoneticisi(servisler, yalnizWidget);

                SynchronizationContext arayuz = SynchronizationContext.Current;
                RegisteredWaitHandle dinleyici = ThreadPool.RegisterWaitForSingleObject(cagri,
                    (durum, zamanAsimi) => arayuz.Post(x => yonetici.AnaPencereyiGoster(), null), null, -1, false);

                Application.Run(yonetici);
                dinleyici.Unregister(null);
            }
        }

        private static void BeklenmeyenHata(object sender, ThreadExceptionEventArgs e)
        {
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n" + e.Exception.Message, "Wordlet",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

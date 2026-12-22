using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using KelimeBot.Kontroller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>Ana pencere: soldaki menü ve seçilen ekranın gösterildiği alan.</summary>
    public partial class AnaForm : FluentDesignForm
    {
        private readonly UygulamaServisleri _servisler;
        private readonly Dictionary<AccordionControlElement, EkranTemeli> _ekranlar =
            new Dictionary<AccordionControlElement, EkranTemeli>();

        // Tasarımcı için parametresiz kurucu
        public AnaForm()
        {
            InitializeComponent();
        }

        public AnaForm(UygulamaServisleri servisler) : this()
        {
            _servisler = servisler;
            IconOptions.SvgImage = Simge.Getir("wordlet");

            EkranTanimla(menuSohbet, new SohbetEkrani(), "sohbet");
            EkranTanimla(menuKelimeler, new KelimelerimEkrani(), "liste");
            EkranTanimla(menuKartlar, new KartEkrani(), "kart");
            EkranTanimla(menuQuiz, new QuizEkrani(), "quiz");
            EkranTanimla(menuKapisma, new KapismaEkrani(), "simsek");
            EkranTanimla(menuIstatistik, new IstatistikEkrani(), "grafik");
            EkranTanimla(menuAyarlar, new AyarlarEkrani(), "ayar");
            EkranAc(menuSohbet);
        }

        // Farklı ekranlar aynı listede EkranTemeli olarak tutulur (ÇOK BİÇİMLİLİK)
        private void EkranTanimla(AccordionControlElement menu, EkranTemeli ekran, string simge)
        {
            menu.ImageOptions.SvgImage = Simge.Getir(simge);
            menu.Click += (s, e) => EkranAc(menu);
            ekran.Dock = DockStyle.Fill;
            ekran.Visible = false;
            icerikAlani.Controls.Add(ekran);
            ekran.Baslat(_servisler);
            _ekranlar.Add(menu, ekran);
        }

        private void EkranAc(AccordionControlElement menu)
        {
            foreach (var cift in _ekranlar) cift.Value.Visible = cift.Key == menu;
            anaMenu.SelectedElement = menu;
            _ekranlar[menu].EkranAcildi();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_servisler != null) _ekranlar[menuSohbet].EkranAcildi();
        }
    }
}

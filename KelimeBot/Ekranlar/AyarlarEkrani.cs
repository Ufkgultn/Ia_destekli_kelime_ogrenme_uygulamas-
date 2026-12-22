using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KelimeBot.Kontroller;
using KelimeBot.Servisler;
using KelimeBot.YapayZeka;

namespace KelimeBot.Ekranlar
{
    /// <summary>API anahtarı, model ve tema ayarları.</summary>
    public partial class AyarlarEkrani : EkranTemeli
    {
        // cmbSure listesindeki seçeneklerin saniye karşılığı
        private static readonly int[] Sureler = { 15, 30, 60, 300, 1800 };
        private bool _yukleniyor;

        public AyarlarEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            txtAnahtar.Text = Servisler.Ayarlar.ApiAnahtari;
            cmbModel.Text = Servisler.Ayarlar.Model;
            tglTema.IsOn = Servisler.Ayarlar.KoyuTema;
            tglTema.Toggled += tglTema_Toggled;

            tglBaslangic.IsOn = OtomatikBaslatma.Acik;
            tglBaslangic.Toggled += (s, e) => OtomatikBaslatma.Acik = tglBaslangic.IsOn;
            WidgetAyariniGoster();
            tglWidget.Toggled += WidgetAyariDegisti;
            cmbSure.SelectedIndexChanged += WidgetAyariDegisti;
        }

        // Widget kendi düğmesiyle kapatılmış olabilir, ekran her açıldığında yenilenir
        public override void EkranAcildi() { WidgetAyariniGoster(); }

        private void WidgetAyariniGoster()
        {
            _yukleniyor = true;
            tglWidget.IsOn = Servisler.Ayarlar.WidgetAcik;
            cmbSure.SelectedIndex = Math.Max(0, Array.IndexOf(Sureler, Servisler.Ayarlar.WidgetSaniye));
            _yukleniyor = false;
        }

        private void WidgetAyariDegisti(object sender, EventArgs e)
        {
            if (!_yukleniyor) Servisler.WidgetAyariKaydet(tglWidget.IsOn, Sureler[cmbSure.SelectedIndex]);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Servisler.Ayarlar.ApiAnahtari = txtAnahtar.Text;
            Servisler.Ayarlar.Model = cmbModel.Text;
            Servisler.Ayarlar.Kaydet();
            lblSonuc.Text = "Kaydedildi. Bot şimdi şununla çalışıyor: " + Servisler.YapayZeka.Ad;
        }

        private async void btnDene_Click(object sender, EventArgs e)
        {
            await Calistir(async () =>
            {
                var servis = new GeminiServisi(txtAnahtar.Text, cmbModel.Text);
                await servis.YanitlaAsync(new CeviriKomutu("merhaba", "A1"), null, CancellationToken.None);
                return "Bağlantı çalışıyor. Kaydet düğmesine basmayı unutma.";
            });
        }

        private async void btnModeller_Click(object sender, EventArgs e)
        {
            await Calistir(async () =>
            {
                var servis = new GeminiServisi(txtAnahtar.Text, cmbModel.Text);
                List<string> modeller = await servis.ModelleriGetirAsync(CancellationToken.None);
                cmbModel.Properties.Items.Clear();
                cmbModel.Properties.Items.AddRange(modeller.Cast<object>().ToArray());
                return modeller.Count + " model bulundu. Listeden seçebilirsin.";
            });
        }

        // Metoda "yapılacak iş" parametre olarak verilir (DELEGATE / LAMBDA)
        private async Task Calistir(Func<Task<string>> islem)
        {
            btnDene.Enabled = btnModeller.Enabled = false;
            lblSonuc.Text = "Bağlanılıyor…";
            try { lblSonuc.Text = await islem(); }
            catch (YapayZekaHatasi hata) { lblSonuc.Text = hata.Message; }
            btnDene.Enabled = btnModeller.Enabled = true;
        }

        private void tglTema_Toggled(object sender, EventArgs e)
        {
            Tema.Uygula(tglTema.IsOn);
            Servisler.Ayarlar.KoyuTema = tglTema.IsOn;
            Servisler.Ayarlar.Kaydet();
        }

        private void btnKisayol_Click(object sender, EventArgs e)
        {
            try
            {
                MasaustuKisayolu.Olustur();
                Bilgi("Wordlet kısayolu masaüstüne eklendi.");
            }
            catch (Exception hata) { Bilgi("Kısayol oluşturulamadı: " + hata.Message); }
        }

        private void lnkAnahtar_Click(object sender, EventArgs e)
        {
            Process.Start("https://aistudio.google.com/apikey");
        }
    }
}

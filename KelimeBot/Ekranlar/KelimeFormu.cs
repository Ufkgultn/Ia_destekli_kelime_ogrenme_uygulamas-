using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Modeller;
using KelimeBot.Servisler;
using KelimeBot.YapayZeka;

namespace KelimeBot.Ekranlar
{
    /// <summary>Kelime ekleme/düzenleme penceresi. Boş alanları bota doldurtabilir.</summary>
    public partial class KelimeFormu : XtraForm
    {
        private readonly UygulamaServisleri _servisler;
        private readonly Kelime _kelime;

        public KelimeFormu()
        {
            InitializeComponent();
        }

        /// <param name="kelime">Düzenlenecek kelime; yeni kayıt için null.</param>
        public KelimeFormu(UygulamaServisleri servisler, Kelime kelime) : this()
        {
            _servisler = servisler;
            _kelime = kelime;
            Text = kelime == null ? "Kelime ekle" : "Kelimeyi düzenle";
            if (kelime != null) Doldur(kelime);
        }

        private void Doldur(Kelime k)
        {
            txtIngilizce.Text = k.Ingilizce;
            txtTurkce.Text = k.Turkce;
            cmbTur.Text = k.Tur;
            cmbSeviye.Text = k.Seviye;
            txtTelaffuz.Text = k.Telaffuz;
            txtOrnek.Text = k.OrnekCumle;
            txtCeviri.Text = k.OrnekCeviri;
        }

        private async void btnDoldur_Click(object sender, EventArgs e)
        {
            string girdi = txtIngilizce.Text.Trim().Length > 0 ? txtIngilizce.Text : txtTurkce.Text;
            if (girdi.Trim().Length == 0)
            {
                Uyar("Önce İngilizce veya Türkçe alanına bir kelime yaz.");
                return;
            }

            btnDoldur.Enabled = false;
            btnDoldur.Text = "Dolduruluyor…";
            try
            {
                BotYaniti yanit = await _servisler.YapayZeka.YanitlaAsync(
                    new CeviriKomutu(girdi, cmbSeviye.Text), null, CancellationToken.None);
                if (IsDisposed) return;
                Kelime bulunan = yanit.Kelimeler.FirstOrDefault();
                if (bulunan == null) Uyar(yanit.Mesaj);
                else Doldur(bulunan);
            }
            catch (YapayZekaHatasi hata)
            {
                if (IsDisposed) return;
                Uyar(hata.Message);
            }
            btnDoldur.Text = "Bota doldurt";
            btnDoldur.Enabled = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                bool ayniAd = _kelime != null &&
                    string.Equals(_kelime.Ingilizce, txtIngilizce.Text.Trim(), StringComparison.OrdinalIgnoreCase);
                if (!ayniAd && _servisler.ListedeVar(txtIngilizce.Text.Trim()))
                {
                    Uyar("Bu kelime zaten listende var.");
                    return;
                }

                // Boş alan varsa Kelime sınıfı ArgumentException fırlatır
                var yeni = new Kelime(txtIngilizce.Text, txtTurkce.Text);
                Kelime hedef = _kelime ?? yeni;
                hedef.Ingilizce = yeni.Ingilizce;
                hedef.Turkce = yeni.Turkce;
                hedef.Tur = cmbTur.Text;
                hedef.Seviye = cmbSeviye.Text;
                hedef.Telaffuz = txtTelaffuz.Text.Trim();
                hedef.OrnekCumle = txtOrnek.Text.Trim();
                hedef.OrnekCeviri = txtCeviri.Text.Trim();

                if (_kelime == null) _servisler.KelimeEkle(hedef);
                else _servisler.KelimeGuncelle();
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException hata)
            {
                Uyar(hata.Message);
            }
        }

        private void Uyar(string mesaj)
        {
            XtraMessageBox.Show(this, mesaj, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

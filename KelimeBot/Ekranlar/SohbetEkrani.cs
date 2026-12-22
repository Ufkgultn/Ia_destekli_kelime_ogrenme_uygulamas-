using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.YapayZeka;

namespace KelimeBot.Ekranlar
{
    /// <summary>Yapay zeka botuyla konuşma ekranı.</summary>
    public partial class SohbetEkrani : EkranTemeli
    {
        private readonly List<SohbetMesaji> _gecmis = new List<SohbetMesaji>();
        private readonly CancellationTokenSource _iptal = new CancellationTokenSource();

        public SohbetEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            btnGonder.ImageOptions.SvgImage = Simge.Getir("gonder");
            BotYaz("Merhaba! Aşağıdan ne yapmamı istediğini seç: yazdığın kelimeyi çevirebilir, bir konuda yeni " +
                   "kelimeler üretebilir ya da kelimeyle örnek cümleler kurabilirim. Beğendiğin kelimeleri listene ekle, " +
                   "sonra Quiz bölümünde çalışalım.");
            KomutDegisti(this, EventArgs.Empty);
        }

        public override void EkranAcildi()
        {
            lblDurum.Text = Servisler.YapayZeka.Ad;
            txtMesaj.Focus();
        }

        // Seçili düğmeye göre doğru alt sınıf oluşturulur; geri kalan kod türünü bilmez
        private BotKomutu KomutOlustur()
        {
            string girdi = txtMesaj.Text;
            string seviye = cmbSeviye.Text;
            if (chkCevir.Checked) return new CeviriKomutu(girdi, seviye);
            if (chkKelimeUret.Checked) return new KelimeUretKomutu(girdi, seviye);
            if (chkCumleKur.Checked) return new CumleKurKomutu(girdi, seviye);
            return new SohbetKomutu(girdi, seviye);
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            BotKomutu komut = KomutOlustur();
            if (komut.Girdi.Length == 0) { txtMesaj.Focus(); return; }

            GirisAcik(false);
            txtMesaj.Text = string.Empty;
            var bekleme = new MesajBalonu(Gonderen.Bot, "Düşünüyorum…");
            sohbetAkisi.Ekle(new MesajBalonu(Gonderen.Kullanici, komut.Girdi), bekleme);
            try
            {
                BotYaniti yanit = await Servisler.YapayZeka.YanitlaAsync(komut, _gecmis, _iptal.Token);
                if (IsDisposed) return;
                sohbetAkisi.Kaldir(bekleme);
                BotYaz(yanit.Mesaj, yanit.Kelimeler);

                _gecmis.Add(new SohbetMesaji(Gonderen.Kullanici, komut.Girdi));
                _gecmis.Add(new SohbetMesaji(Gonderen.Bot, GecmisMetni(yanit)));
            }
            catch (YapayZekaHatasi hata)
            {
                if (IsDisposed) return;
                sohbetAkisi.Kaldir(bekleme);
                BotYaz(hata.Message);
                txtMesaj.Text = komut.Girdi; // kullanıcı tekrar yazmak zorunda kalmasın
            }
            catch (OperationCanceledException) { return; } // program kapanıyor
            GirisAcik(true);
        }

        private static string GecmisMetni(BotYaniti yanit)
        {
            if (yanit.Kelimeler.Count == 0) return yanit.Mesaj;
            return yanit.Mesaj + "\nKelimeler: " + string.Join(", ", yanit.Kelimeler.Select(k => k.ToString()));
        }

        private void BotYaz(string mesaj, IEnumerable<Kelime> kelimeler = null)
        {
            var ogeler = new List<SohbetOgesi>();
            if (mesaj.Length > 0) ogeler.Add(new MesajBalonu(Gonderen.Bot, mesaj));
            foreach (Kelime kelime in kelimeler ?? Enumerable.Empty<Kelime>())
            {
                var kart = new KelimeKarti(kelime, Servisler.ListedeVar(kelime.Ingilizce));
                kart.DinleIstendi += (s, e) => Seslendir(((KelimeKarti)s).Kelime.Ingilizce);
                kart.EkleIstendi += Kart_EkleIstendi;
                ogeler.Add(kart);
            }
            sohbetAkisi.Ekle(ogeler.ToArray());
        }

        private void Kart_EkleIstendi(object sender, EventArgs e)
        {
            var kart = (KelimeKarti)sender;
            Servisler.KelimeEkle(kart.Kelime);
            kart.EklendiGoster();
        }

        private void KomutDegisti(object sender, EventArgs e)
        {
            string ipucu = "Mesajını yaz…";
            if (chkCevir.Checked) ipucu = "Türkçe veya İngilizce bir kelime yaz, örneğin: kelebek";
            else if (chkKelimeUret.Checked) ipucu = "Bir konu yaz, örneğin: seyahat";
            else if (chkCumleKur.Checked) ipucu = "Cümlede geçecek kelimeyi yaz, örneğin: apple";
            txtMesaj.Properties.NullValuePrompt = ipucu;
            txtMesaj.Focus();
        }

        private void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (btnGonder.Enabled) btnGonder.PerformClick();
        }

        private void GirisAcik(bool acik)
        {
            btnGonder.Enabled = acik;
            txtMesaj.Enabled = acik;
            if (acik) txtMesaj.Focus();
        }
    }
}

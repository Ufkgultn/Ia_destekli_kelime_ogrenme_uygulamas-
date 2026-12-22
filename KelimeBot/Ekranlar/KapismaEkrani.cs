using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>Botla kelime yarışı: bölüm seçimi, oyun ve sonuç görünümleri.</summary>
    public partial class KapismaEkrani : EkranTemeli
    {
        private const int GeriSayimSuresi = 3000;

        private readonly Stopwatch _saat = new Stopwatch();
        private readonly List<SimpleButton> _bolumDugmeleri = new List<SimpleButton>();
        private SimpleButton[] _siklar;
        private KapismaOyunu _oyun;
        private int _bolum = 1;
        private int _geriSayim;
        private bool _cezaGosteriliyor;

        public KapismaEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            _siklar = new[] { btnSik1, btnSik2, btnSik3, btnSik4 };
            for (int i = 1; i <= KapismaOyunu.BolumSayisi; i++)
            {
                int bolum = i; // lambda her düğmede kendi değerini tutsun
                var dugme = new SimpleButton { Dock = DockStyle.Fill, Margin = new Padding(5) };
                dugme.Click += (s, e) => Baslat(bolum);
                _bolumDugmeleri.Add(dugme);
                tabloBolumler.Controls.Add(dugme, (i - 1) % 6, (i - 1) / 6);
            }
            BolumleriGoster();
        }

        public override void EkranAcildi()
        {
            if (_oyun == null) BolumleriGoster();
        }

        // Oyun sürerken başka ekrana geçilirse bölüm sayılmaz
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible && _oyun != null && !_oyun.Bitti) OyunuBirak();
        }

        private int AcikBolum
        {
            get
            {
                int gecilen = Servisler.Bolumler.Hepsi().Select(b => b.Bolum).DefaultIfEmpty(0).Max();
                return Math.Min(gecilen + 1, KapismaOyunu.BolumSayisi);
            }
        }

        private void PanelGoster(Control panel)
        {
            foreach (Control p in new Control[] { pnlSecim, pnlOyun, pnlSonuc }) p.Visible = p == panel;
        }

        // ---- Bölüm seçimi ----

        private void BolumleriGoster()
        {
            var sonuclar = Servisler.Bolumler.Hepsi().ToDictionary(b => b.Bolum);
            for (int i = 1; i <= KapismaOyunu.BolumSayisi; i++)
            {
                SimpleButton dugme = _bolumDugmeleri[i - 1];
                BolumSonucu sonuc;
                bool gecildi = sonuclar.TryGetValue(i, out sonuc);
                dugme.Appearance.Reset();
                dugme.Text = gecildi ? i + "\n" + sonuc.EnIyiSaniye.ToString("0.0") + " sn" : i.ToString();
                dugme.Enabled = i <= AcikBolum;
                if (gecildi) Tema.Boya(dugme, Tema.Dogru);
                else if (i == AcikBolum) dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            }
            lblSecimBilgi.Text = "Geçilen bölüm: " + sonuclar.Count + "/" + KapismaOyunu.BolumSayisi +
                "     Sıradaki bölümde bot kelime başına yaklaşık " +
                (BotRakip.SureHesapla(AcikBolum) / 1000).ToString("0.0") + " saniye harcıyor";
            PanelGoster(pnlSecim);
        }

        // ---- Oyun ----

        private void Baslat(int bolum)
        {
            _bolum = bolum;
            _oyun = new KapismaOyunu(Servisler, bolum);
            _geriSayim = GeriSayimSuresi;
            _cezaGosteriliyor = false;
            lblBolum.Text = "Bölüm " + bolum;
            lblUyari.Text = "";
            foreach (SimpleButton sik in _siklar) sik.Visible = false;
            PanelGoster(pnlOyun);
            PuanlariYaz();
            lblKelime.Text = "3";
            _saat.Restart();
            zamanlayici.Start();
        }

        private void OyunuBirak()
        {
            zamanlayici.Stop();
            _oyun = null;
            BolumleriGoster();
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            int gecen = (int)_saat.ElapsedMilliseconds;
            _saat.Restart();

            if (_geriSayim > 0)
            {
                _geriSayim -= gecen;
                if (_geriSayim > 0) lblKelime.Text = ((_geriSayim + 999) / 1000).ToString();
                else SoruGoster();
                return;
            }

            _oyun.ZamanGecti(gecen);
            if (_cezaGosteriliyor && !_oyun.Oyuncu.Cezali)
            {
                _cezaGosteriliyor = false;
                lblUyari.Text = "";
                foreach (SimpleButton sik in _siklar) sik.Enabled = sik.Tag == null; // yanlış denenen kapalı kalır
            }
            PuanlariYaz();
            if (_oyun.Bitti) SonucuGoster();
        }

        private void SoruGoster()
        {
            Soru soru = _oyun.Simdiki;
            lblKelime.Text = soru.Metin;
            for (int i = 0; i < _siklar.Length; i++)
            {
                _siklar[i].Appearance.Reset();
                _siklar[i].AppearanceDisabled.Reset();
                _siklar[i].Tag = null;
                _siklar[i].Enabled = _siklar[i].Visible = i < soru.Secenekler.Count;
                if (i < soru.Secenekler.Count) _siklar[i].Text = soru.Secenekler[i];
            }
        }

        private void Sik_Click(object sender, EventArgs e) { Cevapla((SimpleButton)sender); }

        private void Cevapla(SimpleButton sik)
        {
            if (_oyun == null || _oyun.Bitti || _geriSayim > 0 || _oyun.Oyuncu.Cezali || !sik.Enabled || !sik.Visible) return;
            if (_oyun.Cevapla(sik.Text))
            {
                PuanlariYaz();
                if (_oyun.Bitti) SonucuGoster();
                else SoruGoster();
                return;
            }

            _cezaGosteriliyor = true;
            sik.Tag = "yanlis";
            Tema.Boya(sik, Tema.Yanlis);
            foreach (SimpleButton s in _siklar) s.Enabled = false;
            lblUyari.Appearance.ForeColor = Tema.Yanlis;
            lblUyari.Text = "Yanlış, -1 puan. Bir saniye bekle.";
            PuanlariYaz();
        }

        private void PuanlariYaz()
        {
            Yaz(_oyun.Oyuncu, lblOyuncuPuan, lblOyuncuDogru, ilerlemeOyuncu);
            Yaz(_oyun.Bot, lblBotPuan, lblBotDogru, ilerlemeBot);
            lblSure.Text = (_oyun.GecenSure / 1000.0).ToString("0.0") + " sn";
        }

        private static void Yaz(Yarismaci yarismaci, LabelControl puan, LabelControl dogru, ProgressBarControl ilerleme)
        {
            puan.Text = yarismaci.Puan + " puan";
            dogru.Text = yarismaci.DogruSayisi + "/" + KapismaOyunu.KelimeSayisi + " doğru, " + yarismaci.YanlisSayisi + " yanlış";
            ilerleme.EditValue = yarismaci.DogruSayisi;
        }

        // 1-4 tuşlarıyla da cevap verilebilir
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            int sira = keyData >= Keys.D1 && keyData <= Keys.D4 ? keyData - Keys.D1
                     : keyData >= Keys.NumPad1 && keyData <= Keys.NumPad4 ? keyData - Keys.NumPad1 : -1;
            if (sira < 0 || !pnlOyun.Visible) return base.ProcessCmdKey(ref msg, keyData);
            Cevapla(_siklar[sira]);
            return true;
        }

        // ---- Sonuç ----

        private void SonucuGoster()
        {
            zamanlayici.Stop();
            bool kazandi = _oyun.OyuncuKazandi;
            double saniye = _oyun.GecenSure / 1000.0;
            if (kazandi) Servisler.BolumKaydet(_bolum, _oyun.Oyuncu.Puan, saniye);

            bool sonBolum = _bolum == KapismaOyunu.BolumSayisi;
            lblSonuc.Appearance.ForeColor = kazandi ? Tema.Dogru : Tema.Yanlis;
            lblSonuc.Text = !kazandi ? "Bölüm " + _bolum + ": Bot kazandı"
                : sonBolum ? "Tebrikler, 30 bölümün hepsini bitirdin!" : "Bölüm " + _bolum + ": Kazandın!";
            lblSonucAciklama.Text = kazandi
                ? "10 kelimeyi " + saniye.ToString("0.0") + " saniyede, bottan önce bitirdin."
                : "Bot 10 kelimeyi " + saniye.ToString("0.0") + " saniyede bitirdi. Senin " +
                  (KapismaOyunu.KelimeSayisi - _oyun.Oyuncu.DogruSayisi) + " kelimen kalmıştı.";

            SonucYaz(_oyun.Oyuncu, lblSenPuan, lblSenDogru, lblSenYanlis);
            SonucYaz(_oyun.Bot, lblRakipPuan, lblRakipDogru, lblRakipYanlis);
            btnSonraki.Visible = kazandi && !sonBolum;
            PanelGoster(pnlSonuc);
        }

        private static void SonucYaz(Yarismaci yarismaci, LabelControl puan, LabelControl dogru, LabelControl yanlis)
        {
            puan.Text = yarismaci.Puan.ToString();
            dogru.Text = yarismaci.DogruSayisi.ToString();
            yanlis.Text = yarismaci.YanlisSayisi.ToString();
        }

        private void btnSonraki_Click(object sender, EventArgs e) { Baslat(_bolum + 1); }

        private void btnTekrar_Click(object sender, EventArgs e) { Baslat(_bolum); }

        private void btnBolumler_Click(object sender, EventArgs e) { OyunuBirak(); }
    }
}

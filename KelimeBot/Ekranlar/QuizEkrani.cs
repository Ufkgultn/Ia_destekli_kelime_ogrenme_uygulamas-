using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>Quiz ekranı. Sorunun türünü bilmez; Soru sınıfının üyelerine göre çizer.</summary>
    public partial class QuizEkrani : EkranTemeli
    {
        private const int SoruSayisi = 10;

        private SimpleButton[] _sikDugmeleri;
        private QuizYoneticisi _quiz;

        public QuizEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            _sikDugmeleri = new[] { btnSik1, btnSik2, btnSik3, btnSik4 };
            BaslangicGoster("Quiz", "Tekrar zamanı gelen kelimelerinden " + SoruSayisi + " soruya kadar hazırlanır.");
        }

        public override void EkranAcildi()
        {
            if (_quiz == null) BaslangiciGuncelle();
        }

        private void BaslangiciGuncelle()
        {
            int adet = Servisler.Kelimeler.Hepsi().Count;
            btnDevam.Enabled = adet >= QuizYoneticisi.EnAzKelime;
            lblGeriBildirim.Text = btnDevam.Enabled
                ? ""
                : "Başlamak için listende en az " + QuizYoneticisi.EnAzKelime + " kelime olmalı. Şu an: " + adet;
        }

        private void BaslangicGoster(string baslik, string metin)
        {
            _quiz = null;
            ilerleme.Visible = false;
            pnlSiklar.Visible = pnlYazma.Visible = false;
            lblTur.Text = baslik;
            lblSoru.Text = metin;
            lblGeriBildirim.Text = "";
            lblGeriBildirim.Appearance.ForeColor = Color.Empty;
            btnDevam.Text = "Başla";
            btnDevam.Visible = true;
        }

        private void SoruGoster()
        {
            Soru soru = _quiz.Simdiki;
            ilerleme.Visible = true;
            ilerleme.Properties.Maximum = _quiz.Toplam;
            ilerleme.EditValue = _quiz.Sira;
            lblTur.Text = _quiz.Sira + "/" + _quiz.Toplam + "  " + soru.Baslik;
            lblSoru.Text = soru.Metin;
            lblGeriBildirim.Text = "";
            btnDevam.Visible = false;

            IList<string> siklar = soru.Secenekler;
            pnlSiklar.Visible = siklar.Count > 0;
            pnlYazma.Visible = siklar.Count == 0;
            for (int i = 0; i < _sikDugmeleri.Length; i++)
            {
                _sikDugmeleri[i].Visible = i < siklar.Count;
                _sikDugmeleri[i].Enabled = true;
                _sikDugmeleri[i].Appearance.Reset();
                if (i < siklar.Count) _sikDugmeleri[i].Text = siklar[i];
            }
            txtCevap.Text = "";
            txtCevap.Enabled = btnKontrol.Enabled = true;
            if (pnlYazma.Visible) txtCevap.Focus();
        }

        private void Cevapla(string cevap)
        {
            Soru soru = _quiz.Simdiki;
            bool dogruMu = _quiz.Cevapla(cevap);

            foreach (SimpleButton dugme in _sikDugmeleri)
            {
                if (dugme.Visible && soru.Kontrol(dugme.Text)) Tema.Boya(dugme, Tema.Dogru);
                else if (dugme.Visible && dugme.Text == cevap) Tema.Boya(dugme, Tema.Yanlis);
                dugme.Enabled = false;
            }
            txtCevap.Enabled = btnKontrol.Enabled = false;

            lblGeriBildirim.Appearance.ForeColor = dogruMu ? Tema.Dogru : Tema.Yanlis;
            lblGeriBildirim.Text = (dogruMu ? "Doğru!  " : "Yanlış. Doğrusu: ") + soru.Kelime;
            btnDevam.Text = _quiz.Sira == _quiz.Toplam ? "Sonucu gör" : "Sonraki soru";
            btnDevam.Enabled = btnDevam.Visible = true;
            btnDevam.Focus();
        }

        private void btnDevam_Click(object sender, EventArgs e)
        {
            if (_quiz == null)
            {
                try { _quiz = new QuizYoneticisi(Servisler, SoruSayisi); }
                catch (InvalidOperationException hata) { Bilgi(hata.Message); return; }
                SoruGoster();
                return;
            }

            _quiz.Ilerle();
            if (!_quiz.Bitti) { SoruGoster(); return; }

            int yuzde = _quiz.Dogru * 100 / _quiz.Toplam;
            BaslangicGoster("Quiz bitti", _quiz.Toplam + " sorunun " + _quiz.Dogru + " tanesini bildin (%" + yuzde + ")");
            btnDevam.Text = "Yeni quiz";
            BaslangiciGuncelle();
        }

        private void Sik_Click(object sender, EventArgs e) { Cevapla(((SimpleButton)sender).Text); }

        private void btnKontrol_Click(object sender, EventArgs e)
        {
            if (txtCevap.Text.Trim().Length > 0) Cevapla(txtCevap.Text);
        }

        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            btnKontrol_Click(sender, e);
        }
    }
}

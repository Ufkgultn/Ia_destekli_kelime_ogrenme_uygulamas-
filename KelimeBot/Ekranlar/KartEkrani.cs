using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;

namespace KelimeBot.Ekranlar
{
    /// <summary>Kelimeleri kart kart gösterir. Sağa atılan "öğrendim", sola atılan "tekrar" sayılır.</summary>
    public partial class KartEkrani : EkranTemeli
    {
        private readonly Random _rastgele = new Random();
        private readonly Stack<Kelime> _atilanlar = new Stack<Kelime>();
        private List<Kelime> _deste = new List<Kelime>();

        public KartEkrani()
        {
            InitializeComponent();
        }

        protected override void Hazirla()
        {
            btnSola.ImageOptions.SvgImage = Simge.Getir("geri");
            btnSaga.ImageOptions.SvgImage = Simge.Getir("onay");
            btnDinle.ImageOptions.SvgImage = Simge.Getir("ses");
            kart.Atildi += Kart_Atildi;
        }

        public override void EkranAcildi()
        {
            Kelime onceki = _deste.FirstOrDefault();
            List<Kelime> ogrenilecek = Servisler.Kelimeler.Hepsi().Where(k => !k.Ogrenildi).ToList();

            // Destenin sırası korunur; silinen ve öğrenilenler çıkar, yeni kelimeler karışık eklenir
            var kume = new HashSet<Kelime>(ogrenilecek);
            _deste = _deste.Where(kume.Contains).ToList();
            var destedeki = new HashSet<Kelime>(_deste);
            _deste.AddRange(ogrenilecek.Where(k => !destedeki.Contains(k)).OrderBy(k => _rastgele.Next()));

            if (onceki == null || _deste.FirstOrDefault() != onceki) KartiGoster();
            else BilgiyiYaz();
        }

        private void Kart_Atildi(object sender, KartAtildiEventArgs e)
        {
            _deste.Remove(e.Kelime);
            if (e.Saga) Servisler.OgrenildiIsaretle(e.Kelime, true);
            else _deste.Add(e.Kelime); // destenin sonuna gider, sonra yine gelir
            _atilanlar.Push(e.Kelime);
            KartiGoster();
        }

        private void btnGeriAl_Click(object sender, EventArgs e)
        {
            if (_atilanlar.Count == 0) return;
            Kelime son = _atilanlar.Pop();
            if (Servisler.Kelimeler.Hepsi().Contains(son)) // bu arada listeden silinmiş olabilir
            {
                if (son.Ogrenildi) Servisler.OgrenildiIsaretle(son, false);
                _deste.Remove(son);
                _deste.Insert(0, son);
            }
            KartiGoster();
        }

        private void KartiGoster()
        {
            kart.Goster(_deste.FirstOrDefault());
            BilgiyiYaz();
        }

        private void BilgiyiYaz()
        {
            int toplam = Servisler.Kelimeler.Hepsi().Count;
            bool kartVar = _deste.Count > 0;
            lblBilgi.Text = kartVar
                ? "Öğrendiğin: " + (toplam - _deste.Count) + "     Kalan: " + _deste.Count
                : toplam == 0 ? "Listende kelime yok." : "Tebrikler, listendeki bütün kelimeleri öğrendin!";
            btnSola.Enabled = btnSaga.Enabled = btnDinle.Enabled = kartVar;
            btnGeriAl.Enabled = _atilanlar.Count > 0;
        }

        private void btnSola_Click(object sender, EventArgs e) { kart.At(false); }

        private void btnSaga_Click(object sender, EventArgs e) { kart.At(true); }

        private void btnDinle_Click(object sender, EventArgs e)
        {
            if (_deste.Count > 0) Seslendir(_deste[0].Ingilizce);
        }

        // Klavye: sol/sağ ok atar, boşluk kartı çevirir
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left: kart.At(false); return true;
                case Keys.Right: kart.At(true); return true;
                case Keys.Space: kart.Cevir(); return true;
                default: return base.ProcessCmdKey(ref msg, keyData);
            }
        }
    }
}

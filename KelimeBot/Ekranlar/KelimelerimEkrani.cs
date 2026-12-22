using System;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Kontroller;
using KelimeBot.Modeller;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>Kayıtlı kelimelerin tablosu: arama, ekleme, düzenleme, silme.</summary>
    public partial class KelimelerimEkrani : EkranTemeli
    {
        public KelimelerimEkrani()
        {
            InitializeComponent();
        }

        private Kelime Secili { get { return gridView.GetFocusedRow() as Kelime; } }

        protected override void Hazirla()
        {
            btnEkle.ImageOptions.SvgImage = Simge.Getir("ekle");
            btnDuzenle.ImageOptions.SvgImage = Simge.Getir("duzenle");
            btnSil.ImageOptions.SvgImage = Simge.Getir("sil");
            btnDinle.ImageOptions.SvgImage = Simge.Getir("ses");
            Servisler.KelimelerDegisti += (s, e) => Listele();
            Listele();
        }

        private void Listele()
        {
            Kelime onceki = Secili;
            grid.DataSource = Servisler.Kelimeler.Hepsi()
                .Where(k => chkTumu.Checked || k.Ogrenildi == chkOgrenilen.Checked)
                .OrderBy(k => k.Ingilizce).ToList();
            if (onceki != null)
            {
                int satir = gridView.LocateByValue("Id", onceki.Id);
                if (satir >= 0) gridView.FocusedRowHandle = satir;
            }
            btnOrnek.Visible = Servisler.EksikOxfordKelimeleri().Count > 0;
            SeciliyiGoster();
        }

        private void SeciliyiGoster()
        {
            Kelime k = Secili;
            btnDuzenle.Enabled = btnSil.Enabled = btnDinle.Enabled = btnOgrendim.Enabled = k != null;
            if (k == null)
            {
                lblDetay.Text = chkOgrenilen.Checked
                    ? "Henüz öğrendiğin kelime yok. Kartlar bölümünde bir kelimeyi sağa atınca burada görünür."
                    : "Burada kelime yok. Bottan kelime ekleyebilir ya da Oxford kelimelerini yükleyebilirsin.";
                return;
            }
            btnOgrendim.Text = k.Ogrenildi ? "Tekrar çalış" : "Öğrendim";
            string telaffuz = string.IsNullOrEmpty(k.Telaffuz) ? "" : "  /" + Kodla(k.Telaffuz) + "/";
            lblDetay.Text = "<size=+3><b>" + Kodla(k.Ingilizce) + "</b><size=-3>" + telaffuz + "  " + Kodla(k.Turkce) +
                            "<br>" + Kodla(k.OrnekCumle) + "<br><i>" + Kodla(k.OrnekCeviri) + "</i>";
        }

        // Etiket biçim etiketleri (<b>, <i>) kullandığı için metindeki < işareti etiket sanılmasın
        private static string Kodla(string metin) { return (metin ?? "").Replace('<', '‹'); }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            using (var form = new KelimeFormu(Servisler, null))
                form.ShowDialog(this);
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (Secili == null) return;
            using (var form = new KelimeFormu(Servisler, Secili))
                form.ShowDialog(this);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (Secili == null) return;
            DialogResult cevap = XtraMessageBox.Show(this, "\"" + Secili.Ingilizce + "\" listenden silinsin mi?",
                "Kelimeyi sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes) Servisler.KelimeSil(Secili);
        }

        private void btnDinle_Click(object sender, EventArgs e)
        {
            if (Secili == null) return;
            Seslendir(Secili.Ingilizce + ". " + Secili.OrnekCumle);
        }

        private void btnOgrendim_Click(object sender, EventArgs e)
        {
            if (Secili != null) Servisler.OgrenildiIsaretle(Secili, !Secili.Ogrenildi);
        }

        private void SuzgecDegisti(object sender, EventArgs e)
        {
            if (Servisler != null && ((CheckButton)sender).Checked) Listele();
        }

        // Tabloda o an ne görünüyorsa (süzgeç, arama) PDF'e o aktarılır
        private void btnPdf_Click(object sender, EventArgs e)
        {
            string dosya = PdfDosyasiSor("Wordlet Kelime Listesi");
            if (dosya == null) return;
            string liste = chkOgrenilen.Checked ? "Öğrendiklerim" : chkOgrenilecek.Checked ? "Öğreneceğim" : "Tüm kelimeler";
            PdfKaydet(dosya, () => PdfRaporu.KelimeListesi(grid, liste + ": " + gridView.DataRowCount + " kelime", dosya));
        }

        private void btnOrnek_Click(object sender, EventArgs e)
        {
            Servisler.OxfordEkle();
        }

        private void gridView_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            SeciliyiGoster();
        }

        private void gridView_DoubleClick(object sender, EventArgs e) { btnDuzenle_Click(sender, e); }
    }
}

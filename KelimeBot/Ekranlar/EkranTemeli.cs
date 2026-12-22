using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KelimeBot.Servisler;

namespace KelimeBot.Ekranlar
{
    /// <summary>
    /// Tüm ekranların ortak atası (KALITIM). Tasarımcının açabilmesi için abstract değildir;
    /// alt sınıflar ihtiyaç duydukları metotları override eder.
    /// </summary>
    public class EkranTemeli : XtraUserControl
    {
        protected UygulamaServisleri Servisler { get; private set; }

        public void Baslat(UygulamaServisleri servisler)
        {
            Servisler = servisler;
            Hazirla();
        }

        /// <summary>Ekran ilk oluşturulduğunda bir kez çağrılır.</summary>
        protected virtual void Hazirla() { }

        /// <summary>Ekran her açıldığında çağrılır.</summary>
        public virtual void EkranAcildi() { }

        protected void Bilgi(string mesaj)
        {
            XtraMessageBox.Show(this, mesaj, "Wordlet", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Kaydedilecek PDF dosyasını sorar, vazgeçilirse null döner.</summary>
        protected string PdfDosyasiSor(string ad)
        {
            using (var pencere = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = ad + ".pdf" })
                return pencere.ShowDialog(this) == DialogResult.OK ? pencere.FileName : null;
        }

        protected void PdfKaydet(string dosya, Action olustur)
        {
            try
            {
                // Koyu temada da rapor beyaz zeminli çıksın; bitince kullanıcının teması geri gelir
                bool koyu = Servisler.Ayarlar.KoyuTema;
                if (koyu) Kontroller.Tema.Uygula(false);
                try { olustur(); }
                finally { if (koyu) Kontroller.Tema.Uygula(true); }
                Process.Start(dosya); // varsayılan PDF okuyucuda açılır
            }
            catch (IOException) { Bilgi("PDF kaydedilemedi. Dosya başka bir programda açık olabilir."); }
            catch (Win32Exception) { Bilgi("PDF kaydedildi:\n" + dosya); } // PDF okuyucu yok
        }

        protected void Seslendir(string metin)
        {
            if (!Servisler.Ses.Oku(metin))
                Bilgi("Bilgisayarda İngilizce ses paketi bulunamadı.\n" +
                      "Windows Ayarlar > Zaman ve dil > Konuşma bölümünden İngilizce ses ekleyebilirsin.");
        }
    }
}

using System.Collections.Generic;
using KelimeBot.Modeller;

namespace KelimeBot.Veri
{
    /// <summary>
    /// Veri saklama sözleşmesi (ARAYÜZ + GENERIC). Programın geri kalanı verinin
    /// nerede durduğunu bilmez; başka bir veritabanına geçmek için yeni bir sınıf yazmak yeterli.
    /// </summary>
    public interface IDepo<T> where T : VarlikTemeli
    {
        IList<T> Hepsi();
        void Ekle(T varlik);
        void EkleHepsi(IEnumerable<T> varliklar);
        void Sil(T varlik);
        void Kaydet();
    }
}

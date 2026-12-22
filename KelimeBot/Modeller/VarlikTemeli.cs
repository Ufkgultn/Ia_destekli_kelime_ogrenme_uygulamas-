using System;
using System.Runtime.Serialization;

namespace KelimeBot.Modeller
{
    /// <summary>
    /// Veritabanına kaydedilen tüm nesnelerin ortak atası (KALITIM + SOYUTLAMA).
    /// Tek başına anlamı olmadığı için abstract tanımlandı.
    /// </summary>
    [DataContract]
    public abstract class VarlikTemeli
    {
        protected VarlikTemeli()
        {
            Id = Guid.NewGuid();
            OlusturmaTarihi = DateTime.Now;
        }

        /// <summary>Veritabanından okunan kaydın kimliğini ve tarihini korur.</summary>
        protected VarlikTemeli(Guid id, DateTime olusturmaTarihi)
        {
            Id = id;
            OlusturmaTarihi = olusturmaTarihi;
        }

        // private set: kimlik ve tarih dışarıdan değiştirilemez (KAPSÜLLEME)
        [DataMember] public Guid Id { get; private set; }
        [DataMember] public DateTime OlusturmaTarihi { get; private set; }
    }
}

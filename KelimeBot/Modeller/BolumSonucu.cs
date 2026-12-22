using System;
using System.Runtime.Serialization;

namespace KelimeBot.Modeller
{
    /// <summary>Kazanılan bir kapışma bölümünün en iyi sonucu.</summary>
    [DataContract]
    public class BolumSonucu : VarlikTemeli
    {
        public BolumSonucu(int bolum, int puan, double saniye)
        {
            Bolum = bolum;
            EnIyiPuan = puan;
            EnIyiSaniye = saniye;
        }

        internal BolumSonucu(Guid id, DateTime tarih, int bolum, int puan, double saniye) : base(id, tarih)
        {
            Bolum = bolum;
            EnIyiPuan = puan;
            EnIyiSaniye = saniye;
        }

        [DataMember] public int Bolum { get; private set; }
        [DataMember] public int EnIyiPuan { get; private set; }
        [DataMember] public double EnIyiSaniye { get; private set; }

        public void Guncelle(int puan, double saniye)
        {
            EnIyiPuan = Math.Max(EnIyiPuan, puan);
            EnIyiSaniye = Math.Min(EnIyiSaniye, saniye);
        }
    }
}

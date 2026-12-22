using System;
using System.Runtime.Serialization;

namespace KelimeBot.Modeller
{
    /// <summary>Quizde verilen tek bir cevabın kaydı. İstatistik ekranı bunları okur.</summary>
    [DataContract]
    public class CalismaKaydi : VarlikTemeli
    {
        public CalismaKaydi(Guid kelimeId, bool dogruMu)
        {
            KelimeId = kelimeId;
            DogruMu = dogruMu;
        }

        internal CalismaKaydi(Guid id, DateTime tarih, Guid kelimeId, bool dogruMu) : base(id, tarih)
        {
            KelimeId = kelimeId;
            DogruMu = dogruMu;
        }

        [DataMember] public Guid KelimeId { get; private set; }
        [DataMember] public bool DogruMu { get; private set; }
    }
}

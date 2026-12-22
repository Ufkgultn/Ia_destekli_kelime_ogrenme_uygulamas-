using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>Botun arkasındaki motorun sözleşmesi (ARAYÜZ).</summary>
    public interface IYapayZekaServisi
    {
        string Ad { get; }
        Task<BotYaniti> YanitlaAsync(BotKomutu komut, IList<SohbetMesaji> gecmis, CancellationToken iptal);
    }

    /// <summary>Kullanıcıya gösterilebilecek yapay zeka hatası (özel istisna sınıfı).</summary>
    public class YapayZekaHatasi : Exception
    {
        public YapayZekaHatasi(string mesaj, Exception ic = null) : base(mesaj, ic) { }
    }
}

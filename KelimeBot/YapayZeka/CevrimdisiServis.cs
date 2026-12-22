using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>API anahtarı yokken kullanılan, programın içindeki küçük sözlükle çalışan servis.</summary>
    public class CevrimdisiServis : YapayZekaServisi
    {
        private readonly YerlesikSozluk _sozluk;

        public CevrimdisiServis(YerlesikSozluk sozluk) { _sozluk = sozluk; }

        public override string Ad { get { return "Yerleşik sözlük (yapay zeka kapalı)"; } }

        protected override Task<BotYaniti> UretAsync(BotKomutu komut, IList<SohbetMesaji> gecmis, CancellationToken iptal)
        {
            return Task.FromResult(komut.SozluktenYanitla(_sozluk));
        }
    }
}

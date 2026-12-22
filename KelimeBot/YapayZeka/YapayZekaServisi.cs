using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>
    /// Servislerin ortak davranışı (ŞABLON METOT). Denetim ve temizlik burada bir kez yazılır,
    /// cevabı üretme işi alt sınıflara bırakılır.
    /// </summary>
    public abstract class YapayZekaServisi : IYapayZekaServisi
    {
        public abstract string Ad { get; }

        public async Task<BotYaniti> YanitlaAsync(BotKomutu komut, IList<SohbetMesaji> gecmis, CancellationToken iptal)
        {
            if (string.IsNullOrWhiteSpace(komut.Girdi))
                throw new YapayZekaHatasi("Önce bir şey yazmalısın.");

            BotYaniti yanit = await UretAsync(komut, gecmis ?? new SohbetMesaji[0], iptal);

            // Aynı kelime iki kez gelirse tekini bırak
            var tekil = yanit.Kelimeler.GroupBy(k => k.Ingilizce.ToLowerInvariant()).Select(g => g.First());
            return new BotYaniti(yanit.Mesaj.Trim(), tekil);
        }

        protected abstract Task<BotYaniti> UretAsync(BotKomutu komut, IList<SohbetMesaji> gecmis, CancellationToken iptal);
    }
}

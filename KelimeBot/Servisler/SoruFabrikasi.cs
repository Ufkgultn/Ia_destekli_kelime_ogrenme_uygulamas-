using System;
using System.Collections.Generic;
using System.Linq;
using KelimeBot.Modeller;

namespace KelimeBot.Servisler
{
    /// <summary>Quiz ve kapışma oyununun ortak kullandığı şıklı soru üretimi.</summary>
    public static class SoruFabrikasi
    {
        public static CoktanSecmeliSoru CoktanSecmeli(Kelime kelime, IEnumerable<string> anlamlar,
                                                     IEnumerable<string> yedekAnlamlar, Random rastgele)
        {
            var yanlislar = anlamlar.OrderBy(x => rastgele.Next())
                .Concat(yedekAnlamlar.OrderBy(x => rastgele.Next()))
                .Where(t => !kelime.AyniAnlamda(t) && t != kelime.Turkce)
                .Distinct().Take(3);
            return new CoktanSecmeliSoru(kelime, yanlislar, rastgele);
        }
    }
}

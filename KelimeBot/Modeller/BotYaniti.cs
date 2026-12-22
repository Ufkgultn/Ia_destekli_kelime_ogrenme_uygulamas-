using System.Collections.Generic;

namespace KelimeBot.Modeller
{
    /// <summary>Botun cevabı: bir metin ve (varsa) listeye eklenebilecek kelimeler.</summary>
    public class BotYaniti
    {
        public BotYaniti(string mesaj, IEnumerable<Kelime> kelimeler = null)
        {
            Mesaj = mesaj ?? string.Empty;
            Kelimeler = kelimeler == null ? new List<Kelime>() : new List<Kelime>(kelimeler);
        }

        public string Mesaj { get; private set; }
        public List<Kelime> Kelimeler { get; private set; }
    }
}

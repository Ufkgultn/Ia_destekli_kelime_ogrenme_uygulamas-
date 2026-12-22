namespace KelimeBot.Modeller
{
    public enum Gonderen { Kullanici, Bot }

    /// <summary>Sohbet geçmişindeki bir mesaj. Bota önceki konuşmayı hatırlatmak için kullanılır.</summary>
    public class SohbetMesaji
    {
        public SohbetMesaji(Gonderen gonderen, string metin)
        {
            Gonderen = gonderen;
            Metin = metin;
        }

        public Gonderen Gonderen { get; private set; }
        public string Metin { get; private set; }
    }
}

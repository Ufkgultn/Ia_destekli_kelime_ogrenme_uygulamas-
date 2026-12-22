using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;

namespace KelimeBot.Veri
{
    /// <summary>Programın SQLite'tan önceki sürümünün JSON dosyalarını okur (yalnızca ilk aktarımda kullanılır).</summary>
    internal static class JsonDosyasi
    {
        public static TVeri Oku<TVeri>(string dosya) where TVeri : class
        {
            if (!File.Exists(dosya)) return null;
            try
            {
                using (var akis = File.OpenRead(dosya))
                    return (TVeri)new DataContractJsonSerializer(typeof(TVeri)).ReadObject(akis);
            }
            catch (SerializationException) { return null; } // bozuk dosya aktarılmaz, yerinde kalır
        }
    }
}

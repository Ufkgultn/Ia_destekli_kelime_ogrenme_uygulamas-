using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using KelimeBot.Modeller;

namespace KelimeBot.YapayZeka
{
    /// <summary>
    /// Google Gemini API ile konuşan servis. Modelden düz metin yerine belirli bir JSON şeması
    /// istenir; böylece gelen kelimeler doğrudan Kelime nesnesine dönüştürülebilir.
    /// </summary>
    public class GeminiServisi : YapayZekaServisi
    {
        private const string VarsayilanAdres = "https://generativelanguage.googleapis.com/v1beta/";
        private const int HatirlananMesaj = 12;

        // Seçilen model cevap vermezse sırayla denenen ücretsiz modeller
        private static readonly string[] YedekModeller = { "gemini-3.5-flash-lite", "gemini-3.6-flash" };

        private const string SistemTalimati =
            "Senin adın Wordlet: Türkçe konuşan öğrencilere İngilizce kelime öğreten sabırlı bir öğretmensin. " +
            "Açıklamaları kısa ve doğal Türkçe ile yaz. Markdown kullanma. Emin olmadığın bilgiyi uydurma. " +
            "'kelimeler' alanındaki her kayıtta: ingilizce (sözlük biçimi), turkce, tur (isim, fiil, sıfat, zarf, ifade), " +
            "seviye (A1-C2), telaffuz (IPA), ornek_cumle (kelimeyi aynen içeren İngilizce cümle), ornek_ceviri (Türkçesi) olsun. " +
            "İngilizce öğrenmeyle ilgisiz isteklerde kibarca konuya dön.";

        // HttpClient uygulama boyunca tek nesne olarak kullanılır (önerilen kullanım)
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(100) };

        private readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private readonly string _anahtar;
        private readonly string _model;
        private readonly string _adres;
        private readonly TimeSpan _beklemeSuresi;

        public GeminiServisi(string anahtar, string model, string adres = VarsayilanAdres, int beklemeSaniyesi = 20)
        {
            if (string.IsNullOrWhiteSpace(anahtar)) throw new YapayZekaHatasi("Gemini API anahtarı girilmemiş.");
            _anahtar = anahtar.Trim();
            _model = model;
            _adres = adres;
            _beklemeSuresi = TimeSpan.FromSeconds(beklemeSaniyesi);
        }

        public override string Ad { get { return "Gemini (" + _model + ")"; } }

        protected override async Task<BotYaniti> UretAsync(BotKomutu komut, IList<SohbetMesaji> gecmis, CancellationToken iptal)
        {
            YapayZekaHatasi sonHata = null;
            foreach (string model in new[] { _model }.Concat(YedekModeller).Distinct())
            {
                try
                {
                    string govde = _json.Serialize(IstekOlustur(komut, gecmis, model));
                    return Coz(await GonderAsync(HttpMethod.Post, "models/" + model + ":generateContent", govde, iptal));
                }
                catch (GeciciHata hata)
                {
                    // Yavaşlık, yoğunluk veya kota: sıradaki model denenir. Kullanıcıya ilk hata gösterilir.
                    if (sonHata == null) sonHata = hata;
                }
            }
            throw sonHata;
        }

        /// <summary>Hesabın kullanabildiği Gemini metin modellerini listeler.</summary>
        public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal)
        {
            string cevap = await GonderAsync(HttpMethod.Get, "models?pageSize=1000", null, iptal);
            return Liste(Sozluk(_json.DeserializeObject(cevap)), "models")
                .Select(Sozluk)
                .Where(m => Liste(m, "supportedGenerationMethods").Contains("generateContent"))
                .Select(m => Metin(m, "name").Replace("models/", ""))
                .Where(ad => ad.StartsWith("gemini", StringComparison.Ordinal))
                .OrderBy(ad => ad).ToList();
        }

        private static object IstekOlustur(BotKomutu komut, IList<SohbetMesaji> gecmis, string model)
        {
            var mesajlar = gecmis.Skip(Math.Max(0, gecmis.Count - HatirlananMesaj))
                .SkipWhile(m => m.Gonderen == Gonderen.Bot) // konuşma kullanıcı mesajıyla başlamalı
                .Select(m => MesajNesnesi(m.Gonderen == Gonderen.Kullanici ? "user" : "model", m.Metin))
                .ToList();
            mesajlar.Add(MesajNesnesi("user", komut.IstemOlustur()));

            var metin = new { type = "STRING" };
            // Büyük modeller varsayılan olarak uzun düşünür; kelime işlerinde kısa düşünmek yeterli ve hızlıdır.
            // Lite modeller zaten az düşünür, 2.5 modelleri bu ayarı desteklemez.
            var ayar = new Dictionary<string, object>();
            if (!model.Contains("lite") && !model.Contains("2.5"))
                ayar["thinkingConfig"] = new { thinkingLevel = "low" };

            ayar["responseMimeType"] = "application/json";
            ayar["responseSchema"] = new
            {
                type = "OBJECT",
                properties = new
                {
                    mesaj = metin,
                    kelimeler = new
                    {
                        type = "ARRAY",
                        items = new
                        {
                            type = "OBJECT",
                            properties = new
                            {
                                ingilizce = metin, turkce = metin, tur = metin, seviye = metin,
                                telaffuz = metin, ornek_cumle = metin, ornek_ceviri = metin
                            },
                            required = new[] { "ingilizce", "turkce", "ornek_cumle", "ornek_ceviri" }
                        }
                    }
                },
                required = new[] { "mesaj", "kelimeler" }
            };

            return new
            {
                systemInstruction = new { parts = new[] { new { text = SistemTalimati } } },
                contents = mesajlar,
                generationConfig = ayar
            };
        }

        private static object MesajNesnesi(string rol, string metin)
        {
            return new { role = rol, parts = new[] { new { text = metin } } };
        }

        private async Task<string> GonderAsync(HttpMethod yontem, string yol, string govde, CancellationToken iptal)
        {
            using (var sure = CancellationTokenSource.CreateLinkedTokenSource(iptal))
            using (var istek = new HttpRequestMessage(yontem, _adres + yol))
            {
                sure.CancelAfter(_beklemeSuresi);
                istek.Headers.Add("x-goog-api-key", _anahtar);
                istek.Headers.ExpectContinue = false;
                if (govde != null) istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");
                try
                {
                    using (HttpResponseMessage cevap = await Http.SendAsync(istek, sure.Token))
                    {
                        string icerik = await cevap.Content.ReadAsStringAsync();
                        if (cevap.IsSuccessStatusCode) return icerik;

                        int kod = (int)cevap.StatusCode;
                        string aciklama = HataAciklamasi(kod, icerik);
                        if (kod == 404 || kod == 429 || kod >= 500) throw new GeciciHata(aciklama);
                        throw new YapayZekaHatasi(aciklama);
                    }
                }
                catch (HttpRequestException hata)
                {
                    throw new YapayZekaHatasi("İnternete bağlanılamadı. Bağlantını kontrol et.", hata);
                }
                catch (OperationCanceledException hata)
                {
                    if (iptal.IsCancellationRequested) throw;
                    throw new GeciciHata("Yapay zeka zamanında cevap vermedi. Biraz sonra tekrar dene.", hata);
                }
            }
        }

        /// <summary>Başka bir modelle denendiğinde düzelebilecek hata.</summary>
        private class GeciciHata : YapayZekaHatasi
        {
            public GeciciHata(string mesaj, Exception ic = null) : base(mesaj, ic) { }
        }

        private string HataAciklamasi(int kod, string icerik)
        {
            if (kod == 401 || kod == 403 || icerik.Contains("API_KEY_INVALID"))
                return "API anahtarı geçersiz ya da yetkisiz. Ayarlar ekranından kontrol et.";
            if (kod == 404) return "\"" + _model + "\" modeli bulunamadı. Ayarlar ekranından başka bir model seç.";
            if (kod == 429) return "Ücretsiz kullanım sınırına ulaşıldı. Biraz bekle ya da başka bir model seç.";
            if (kod >= 500) return "Google sunucuları şu an yoğun. Birazdan tekrar dene.";
            return "Yapay zeka isteği reddetti (hata " + kod + "): " + HataMetni(icerik);
        }

        // Google'ın gönderdiği hata açıklaması (sorunu bulmayı kolaylaştırır)
        private string HataMetni(string icerik)
        {
            try { return Metin(Sozluk(Deger(Sozluk(_json.DeserializeObject(icerik)), "error")), "message"); }
            catch (ArgumentException) { return ""; }
        }

        private BotYaniti Coz(string cevap)
        {
            try
            {
                var kok = Sozluk(_json.DeserializeObject(cevap));
                var aday = Sozluk(Liste(kok, "candidates").FirstOrDefault());
                var parcalar = Liste(Sozluk(Deger(aday, "content")), "parts").Select(Sozluk)
                    .Where(p => !true.Equals(Deger(p, "thought")));
                string metin = string.Concat(parcalar.Select(p => Metin(p, "text")));
                if (metin.Length == 0)
                    throw new YapayZekaHatasi("Yapay zeka bu mesaja cevap üretmedi. Farklı şekilde yazmayı dene.");

                var veri = Sozluk(_json.DeserializeObject(metin));
                var kelimeler = Liste(veri, "kelimeler").Select(Sozluk)
                    .Where(k => Metin(k, "ingilizce").Trim() != "" && Metin(k, "turkce").Trim() != "")
                    .Select(k => new Kelime(Metin(k, "ingilizce"), Metin(k, "turkce"))
                    {
                        Tur = Metin(k, "tur"),
                        Seviye = Metin(k, "seviye"),
                        Telaffuz = Metin(k, "telaffuz").Trim('/', ' ', '[', ']'),
                        OrnekCumle = Metin(k, "ornek_cumle"),
                        OrnekCeviri = Metin(k, "ornek_ceviri")
                    });
                return new BotYaniti(Metin(veri, "mesaj"), kelimeler);
            }
            catch (ArgumentException hata) // JavaScriptSerializer bozuk JSON'da bunu fırlatır
            {
                throw new YapayZekaHatasi("Yapay zekadan gelen cevap okunamadı. Tekrar dene.", hata);
            }
        }

        // JSON sözlüğünden güvenli okuma yardımcıları
        private static IDictionary<string, object> Sozluk(object o)
        {
            return o as IDictionary<string, object> ?? new Dictionary<string, object>();
        }

        private static object Deger(IDictionary<string, object> s, string ad)
        {
            object d;
            return s.TryGetValue(ad, out d) ? d : null;
        }

        private static string Metin(IDictionary<string, object> s, string ad) { return Deger(s, ad) as string ?? ""; }

        private static IEnumerable<object> Liste(IDictionary<string, object> s, string ad)
        {
            var d = Deger(s, ad) as IEnumerable;
            return d == null || d is string ? Enumerable.Empty<object>() : d.Cast<object>();
        }
    }
}

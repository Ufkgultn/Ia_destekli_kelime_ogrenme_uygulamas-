using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;

namespace KelimeBot.Modeller
{
    /// <summary>
    /// Kullanıcının öğrendiği bir İngilizce kelime.
    /// Tekrar zamanı "Leitner kutusu" yöntemiyle hesaplanır:
    /// doğru cevapta kelime bir üst kutuya çıkar, yanlışta 1. kutuya döner.
    /// </summary>
    [DataContract]
    public class Kelime : VarlikTemeli
    {
        public const int SonKutu = 5;

        // Kutu numarasına göre kaç gün sonra tekrar sorulacağı (1. kutu = hemen)
        private static readonly int[] TekrarGunleri = { 0, 1, 3, 7, 14 };

        [DataMember(Name = "Ingilizce")] private string _ingilizce;
        [DataMember(Name = "Turkce")] private string _turkce;

        public Kelime(string ingilizce, string turkce)
        {
            Ingilizce = ingilizce;
            Turkce = turkce;
            Kutu = 1;
            SonrakiTekrar = DateTime.Now;
        }

        // Veritabanından okurken kullanılır
        internal Kelime(Guid id, DateTime tarih, string ingilizce, string turkce,
                        int kutu, int dogru, int yanlis, DateTime sonrakiTekrar) : base(id, tarih)
        {
            Ingilizce = ingilizce;
            Turkce = turkce;
            Kutu = kutu;
            DogruSayisi = dogru;
            YanlisSayisi = yanlis;
            SonrakiTekrar = sonrakiTekrar;
        }

        // Boş değer atanmasını engelleyen özellikler (KAPSÜLLEME)
        public string Ingilizce
        {
            get { return _ingilizce; }
            set { _ingilizce = BosOlamaz(value, "İngilizce kelime"); }
        }

        public string Turkce
        {
            get { return _turkce; }
            set { _turkce = BosOlamaz(value, "Türkçe anlam"); }
        }

        [DataMember] public string Tur { get; set; }
        [DataMember] public string Seviye { get; set; }
        [DataMember] public string Telaffuz { get; set; }
        [DataMember] public string OrnekCumle { get; set; }
        [DataMember] public string OrnekCeviri { get; set; }

        // Bu değerler yalnızca CevapKaydet metodu ile değişir
        [DataMember] public int Kutu { get; private set; }
        [DataMember] public int DogruSayisi { get; private set; }
        [DataMember] public int YanlisSayisi { get; private set; }
        [DataMember] public DateTime SonrakiTekrar { get; private set; }

        public bool Ogrenildi { get { return Kutu >= SonKutu; } }

        public bool TekrarZamaniGeldi { get { return SonrakiTekrar <= DateTime.Now; } }

        /// <summary>Kartı sağa atınca kelime doğrudan son kutuya geçer; geri alınırsa başa döner.</summary>
        public void OgrenildiIsaretle(bool ogrenildi)
        {
            Kutu = ogrenildi ? SonKutu : 1;
            SonrakiTekrar = DateTime.Now.AddDays(TekrarGunleri[Kutu - 1]);
        }

        public void CevapKaydet(bool dogruMu)
        {
            if (dogruMu)
            {
                DogruSayisi++;
                Kutu = Math.Min(Kutu + 1, SonKutu);
            }
            else
            {
                YanlisSayisi++;
                Kutu = 1;
            }
            SonrakiTekrar = DateTime.Now.AddDays(TekrarGunleri[Kutu - 1]);
        }

        /// <summary>İki kelimenin ortak bir Türkçe anlamı var mı? (örnek: bye ve goodbye)</summary>
        public bool AyniAnlamda(string digerTurkce)
        {
            return AnlamlariAyir(Turkce).Intersect(AnlamlariAyir(digerTurkce)).Any();
        }

        /// <summary>"iş, meslek" metnini tek tek anlamlara böler; parantez içi açıklamaları atar.</summary>
        public static List<string> AnlamlariAyir(string turkce)
        {
            return Regex.Replace(turkce ?? "", @"\(.*?\)", "").ToLower(new CultureInfo("tr-TR"))
                        .Split(',').Select(a => a.Trim()).Where(a => a.Length > 0).ToList();
        }

        public override string ToString()
        {
            return Ingilizce + " = " + Turkce;
        }

        private static string BosOlamaz(string deger, string alan)
        {
            if (string.IsNullOrWhiteSpace(deger))
                throw new ArgumentException(alan + " boş olamaz.");
            return deger.Trim();
        }
    }
}

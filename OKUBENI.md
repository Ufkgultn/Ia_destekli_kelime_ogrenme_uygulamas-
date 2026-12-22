# Wordlet

Yapay zeka destekli İngilizce kelime öğrenme uygulaması. C#, .NET Framework 4.8, DevExpress WinForms 24.1.

## Uygulama olarak açma
Masaüstündeki **Wordlet** kısayoluna çift tıkla. Kurulum yapılmadan da `Wordlet` klasöründeki `Wordlet.exe` ile açılır; yanındaki DevExpress dosyalarıyla birlikte durmalıdır.
Kodda değişiklik yaptıktan sonra güncellemek için Wordlet'i ve widget'ı kapat, Visual Studio'da **Debug** yerine **Release** seçip derle.
Projenin ve kod içindeki ad alanının adı KelimeBot olarak kaldı.

## Visual Studio'da çalıştırma
1. `KelimeBot.sln` dosyasını Visual Studio 2022 ile aç.
2. Üstteki yeşil **Başlat** düğmesine (F5) bas. DevExpress deneme penceresi çıkarsa kapat.
3. Yapay zeka için: **Ayarlar > Ücretsiz anahtarını Google AI Studio'dan al**, anahtarı yapıştır, **Bağlantıyı dene**, **Kaydet**.

Anahtar girilmezse bot, programın içindeki sözlükle çalışır: The Oxford 3000 listesinin ilk 1000 kelimesi (`Kaynaklar/oxford1000.txt`) ve örnek cümleli 48 kelime (`Kaynaklar/sozluk.txt`).
Veriler `%AppData%\KelimeBot\wordlet.db` SQLite veritabanında tutulur. API anahtarı kodda yoktur, şifreli saklanır; projeyi teslim ederken paylaşılmaz.

## Veritabanı (SQLite)
- Tablolar: `Kelimeler`, `CalismaKayitlari` (`KelimeId` ile kelimeye bağlı), `BolumSonuclari`, `Ayarlar`. Oluşturan SQL: `Veri/Veritabani.cs`.
- Ekleme, güncelleme, silme: `Veri/SqliteDepo.cs` ve `Veri/Depolar.cs`. Bütün değerler parametreyle gönderilir.
- Eski sürümün JSON dosyaları ilk açılışta bir kez veritabanına aktarılır, silinmez.
- Kitaplıklar (`Microsoft.Data.Sqlite` ve bağımlılıkları) `Kitapliklar` klasöründedir; projeyle birlikte teslim edilmelidir.
- Dosyayı DB Browser for SQLite gibi bir programla açıp inceleyebilirsin.

## PDF çıktısı ve kurulum
- **Kelime listesi PDF'i:** Kelimelerim > PDF. **Öğrenme raporu PDF'i:** İstatistik > PDF raporu al. Örnekler `Ornek_PDF_Ciktilari` klasöründe.
- **Kurulum:** `Kurulum/Wordlet_Kurulum.exe`. Programı `%LocalAppData%\Programs\Wordlet` klasörüne kurar; masaüstü kısayolu bu kopyayı açar.
- Kod değişip Release derlenince kurulum dosyası kendiliğinden yenilenmez; `Kurulum/Wordlet.nsi` NSIS ile yeniden derlenmelidir.

## Kartlar ve widget
- **Kartlar:** Kart sağa atılırsa kelime "Öğrendiklerim" listesine geçer, sola atılırsa destenin sonuna gider. Ok tuşları ve boşluk da çalışır.
- **Widget:** Ayarlar > Masaüstü widget'ı > Göster. Açıkken ana pencere kapatılırsa program arka planda çalışmaya devam eder.
- Projeyi yeniden derlemeden önce widget'ı kapat, yoksa Visual Studio "dosya kullanımda" hatası verir.

## Botla Kapış
30 bölüm, her bölümde 10 kelime. Doğru +2, yanlış -1 puan. Doğruyu bulmadan sonraki kelimeye geçilmez; 10 kelimeyi ilk bitiren kazanır.
Bot kelime başına 1. bölümde ortalama 6 saniye, 30. bölümde 1,6 saniye harcar. Hızı ve hataları programda hesaplanır, Gemini kullanılmaz. Ayar yeri: `Servisler/Yarismaci.cs` > `BotRakip`.

## Nesne tabanlı programlama kavramları nerede?

| Kavram | Dosya | Açıklama |
|---|---|---|
| Kapsülleme | `Modeller/Kelime.cs` | `Kutu`, `DogruSayisi` dışarıdan değiştirilemez, yalnızca `CevapKaydet()` değiştirir |
| Soyutlama | `Modeller/VarlikTemeli.cs`, `Modeller/Soru.cs` | `abstract` sınıflar |
| Kalıtım | `Soru` → `CoktanSecmeliSoru`, `YazmaSorusu`, `BoslukDoldurmaSorusu` | Ekranlar da `EkranTemeli` sınıfından türer |
| Çok biçimlilik | `YapayZeka/BotKomutu.cs`, `Ekranlar/QuizEkrani.cs` | Her komut kendi `IstemOlustur()` metodunu yazar; quiz ekranı soru türünü bilmez |
| Soyutlama + çok biçimlilik | `Servisler/Yarismaci.cs` | `Oyuncu` ve `BotRakip` aynı `ZamanGecti()` metodunu farklı uygular |
| Arayüz | `YapayZeka/IYapayZekaServisi.cs`, `Veri/IDepo.cs` | Gemini ve sözlük servisi aynı arayüzü uygular |
| Generic + soyut sınıf | `Veri/SqliteDepo.cs`, `Veri/Depolar.cs` | `KelimeDeposu : SqliteDepo<Kelime>`, `CalismaKaydiDeposu`, `BolumSonucuDeposu` |
| Olay (event) | `Servisler/UygulamaServisleri.cs` | `KelimelerDegisti` olayı listeyi yeniler |
| Özel olay verisi | `Kontroller/KartKontrolu.cs` | `KartAtildiEventArgs` kartın hangi yöne atıldığını taşır |
| Özel kontrol yazma | `Kontroller/KartKontrolu.cs` | `XtraUserControl` sınıfından türer, `OnPaint` ve fare metotlarını override eder |
| Özel istisna | `YapayZeka/IYapayZekaServisi.cs` | `YapayZekaHatasi` |
| async/await | `YapayZeka/GeminiServisi.cs` | Cevap beklenirken pencere donmaz |

## DevExpress bileşenleri
FluentDesignForm, AccordionControl, GridControl, ChartControl, SimpleButton, CheckButton, TextEdit, MemoEdit,
ComboBoxEdit, ToggleSwitch, ProgressBarControl, LabelControl, XtraMessageBox, WXI teması.

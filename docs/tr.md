# SaltyProximityVoiceChat · Türkçe

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Kurulum

Modu her oyuncunun bilgisayarına yükleyin. Çapraz oyun kapalıyken Valheim'ın Steam sürümünü kullanın. Modu olmayan oyuncular katılabilir ancak sesli sohbeti kullanamazlar.

Oyunu kapatın. r2modman’da BepInExPack Valheim’i ve modu kurun. Yerel `*-Thunderstore.zip` paketini **Settings → Import local mod** ile içe aktarın, oyunu **Start modded** ile başlatın. Elle kurulum için önce BepInEx’i kurun, sonra `SaltyProximityVoiceChat.zip` dosyasını oyun veya profil kök klasörüne çıkarın.

Yükseltme yaparken öncelikle eski eklentiyi kaldırın. Yapılandırma dosyanızı saklayın: `BepInEx/config/salty.proximitychat.cfg`

**Arayüz oyun dilini takip eder. Mikrofon varsayılan olarak açıktır. Arka plan gürültüsü de dahil olmak üzere tüm sesler, 120 metre mesafedeki yakındaki dinleyicilere otomatik olarak gönderilir.**

## Varsayılan tuşlar

- **F8** — Ses ayarları
- **F9** — Mikrofonun sesini kapat
- **F10** — Diğer oyuncuların sesini kapat
- **V** — Konuşma
- **B** — Dünya çağrısı · Çağrı için tuşu en fazla 10 saniye basılı tutun.

Oyun dünyasında F8’e basın. “Kontroller → Tuş atamaları” bölümünde mevcut tuşa tıklayın ve yeni tuşa basın. “Kaydet ve kapat” seçeneğini seçin.

## Mikrofon modları

- **Bas konuş** — Konuşurken tuşu basılı tutun.
- **Değiştir** — Konuşmak için bir kez, durdurmak için bir kez daha basın.
- **Ses aktivasyonu** — Menzilde dinleyici varsa, ses eşiğe ulaştığında iletim başlar.
- **Her zaman açık** — Tüm sesler dinleyiciler yakındayken gönderilir.

**Mikrofon → Giriş / Testler** · Oklarla giriş cihazınızı seçin. Mikrofonunuzu kulaklıkla test edin ve kazancı ayarlayın. Test, sessiz durumdayken bile mikrofonunuzu kullanır ancak ses bilgisayarınızda kalır.

Otomatik seviye ayarı, alçak sesle konuşmayı güçlendirir ve ani ses yükselmelerini sınırlar. Arka plan gürültüsü çok yüksekse kazancı azaltın.

**F8 → Mikrofon → Gürültü bastırma** · Fan sesi gibi sürekli arka plan gürültülerini azaltır. Varsayılan: %60. Kapatmak için %0 seçin.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Özel** · Ses yalıtımı (deneysel). Kaydı başlat ve sessiz bir yerde 6 saniye sesli oku. Etkinleştirmeden önce dene. **Ses örneği kaydet** → **Mikrofonu test et** → **Yalnızca benim sesim**. Profil bu bilgisayarda kalır. Filtre işlemci yükünü ve gecikmeyi artırır, başka sesleri de geçirebilir. `BepInEx/SaltyVoicePrivate/` · **Profili sil**.

- **Thunderstore** · `speaker-v1.bin` · 0.9.x sürümünden geçiş yaptıktan sonra yeni bir ses örneği kaydet. Filtre aynı anda konuşan kişilerin seslerini ayıramaz.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Yalnızca benim sesim** → **Gürültü bastırma** · **Doğrulama hassasiyeti**: 60%

**F8 → Metin boyutu** · − / + · %90–120

**Eşiği kalibre et** · Sesli aktivasyon için kalibrasyonu başlatın ve 2,5 saniye sessiz kalın. Gerekirse eşiği ve konuşma sonrası gecikmeyi ayarlayın.

## Ses ve oyuncular

İkiniz de 0.9.6 veya daha yeni bir sürüm kullanıyorsanız yeniden doğana kadar mezarınızın yakınındaki oyuncularla konuşabilirsiniz. Açık mikrofon etkin kalır. Susturmak için F9'a basın.

İki ses aralığından kısa olanı geçerlidir. Uzaklaştıkça sesler kaybolur. Dinleme yönünü değiştirmek için kamerayı çevirin. Duvarlar, su ve odalar sesi etkiler.

**Ses → Testler → Mikrofonla stereo testi** · Stereo kulaklık kullanın. Stereo testi sırasında sürekli konuşun. Yön her iki saniyede bir değişir.

**Ses / Oyuncular** · Gelen ses seviyesini %300'e kadar artırın veya her oynatıcıyı ayrı ayrı %200'e kadar ayarlayın. Ses kesilirse arabellek süresini 30'dan 50 milisaniyeye çıkarmayı deneyin.

Aynı dünyaya katılın, birkaç metre uzakta durun ve Steam'in bağlanmasını bekleyin. Sırayla konuşun. Menüyü açmak, sohbete yazmak veya başka bir pencereye geçmek iletimi durdurur.

## Aramalar ve gizlilik

**Dünya çağrısı** · Bağlı tüm mod kullanıcılarıyla 10 saniyeye kadar konuşmak için arama tuşunu basılı tutun. Durdurmak için bırakın. Tekrar basmadan önce aramanın başlangıcından itibaren 60 saniye bekleyin.

Aramalar, konumunuz haritada gizli olsa bile 8 metrelik adımlarla yaklaşık koordinatlarınızı paylaşır. Normal konuşma paketleri koordinat içermez. Mikrofonun sesini kapatmak aynı zamanda aramaları da engeller.

Ses, Steam aracılığıyla doğrudan oyuncular arasında gönderilir. Yerel teşhis, ses kaydetmeden zamanlamaları, seviyeleri ve mesafeleri kaydeder. Yapılandırmanızı gizli tutun çünkü Steam tanımlayıcılarını içerir. Günlüğe kaydetmeyi devre dışı bırakmak için şunu ayarlayın:

```ini
[Diagnostics]
Enabled = false
```

## Özel sunucu (isteğe bağlı, deneysel)

Ortak kuralları belirlemek için BepInEx ile aynı paketi sunucuya yükleyin. Sunucuyu bir kez başlatın, durdurun, yapılandırma dosyasını düzenleyin ve yeniden başlatın. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` normal konuşma menziline 3–240 m arasında üst sınır koyar. `AllowShout = false`, uyumlu istemcilerde dünya çağrılarının gönderilmesini ve alınmasını kapatır.

Uyumlu istemciler, kayıtlı ayarlarını değiştirmeden bu kuralları uygular. Daha eski veya değiştirilmiş istemciler bunları göz ardı edebilir. Sunucu kuralları yalnızca simüle edilmiş bağlantılarla test edilmiştir.

## Yapılandırma ve sorun giderme

Bu dosyayı düzenlemeden önce oyundan çıkın. Aşağıdaki değerler yeni profiller için varsayılan değerlerdir. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Voice]
Mode = Open
Radius = 120
FullVolumeMeters = 3
Volume = 1
Gain = 4
AutoLevel = true
ThresholdDb = -41
TailMs = 250
BufferMs = 30
Walls = true
WallStrength = 1
Reverb = true
RoomMix = 0.8
```

Varsayılan olarak ilk 3 metrede mesafe sesi azaltmaz. İki oyuncunun menzilleri ile sunucu sınırından en kısası geçerlidir. Sınırda ses tamamen kaybolur.

Mikrofon kazancı varsayılan olarak %400'dür. Otomatik seviyelendirme, kodlamadan önce çalışır ve çağrılar için de geçerlidir. Ölçme cihazı ve kalibrasyon, otomatik düzeltmeden önceki seviyeyi kullanır.

Ses arabelleği 10–80 ms arasında 10 ms adımlarla ayarlanır. Yeni değer, yeni oluşturulan ses kaynaklarına uygulanır. Normal konuşma kaynağı bir saniye boyunca paket gelmezse kaldırılır.

Taş, konuşmayı ahşaptan daha çok sönümler. Konuşmaları daha net duymak için duvar etkisini azaltın. %0 değerinde engel denetimi yapılmaz. Katı bir engel, konuşan oyuncunun üzerindeki işareti gizler.

Yansımalar iç mekanda ve yeraltında en güçlüdür. Yansımaları sıfıra ayarlamak çağrılar için ayrı yankıyı devre dışı bırakmaz. Sualtında yüksek frekanslar zayıflatılır.

Karakterinize olan mesafe ölçülür. Stereo testinde her iki taraf da aynı sesi veriyorsa sisteminizde veya kulaklığınızda mono sesin etkin olup olmadığını kontrol edin.

## Yerel teşhis

Aynı mod sürümünü kullanan iki oyuncuyla test edin. On saniye bekleyin, alçak sesle ve normal bir şekilde konuşun, ardından aynı mesafedeki açık bir kapı ile kapalı bir kapıyı karşılaştırın. Kesintilerin zamanını not edin.

Oyundan normal şekilde çıkın ve her bilgisayardaki oturum klasörünün tamamını kaydedin. Son beş oturum saklanır. Özet ve etkinlik dosyalarını şu klasörde arayın: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Klasör eksikse yükleme hataları için aşağıdaki günlüğü kontrol edin. Bu günlük kişisel veriler içerebilir. `BepInEx/LogOutput.log`

Aynı testteki iki oturumu karşılaştırmak için bu komutu kaynak dizinde Python 3.9 veya üzeri ile çalıştırın. Son iki bağımsız değişkeni oturum klasörleriyle değiştirin.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Paket numaraları her 65536 karede bir tekrarlanır. Boşluklar filtreleme veya mesafedeki değişikliklerden kaynaklanabilir. Steam gidiş-dönüş süresini bildiriyor. Ölçümler Unity mikserinde sona eriyor ve mikrofondan kulaklığa olan gecikmenin tamını belirleyemiyor.

## Kaynak koddan derleme

Linux üzerinde aşağıdaki araçları kurun ve aşağıdaki komutları kullanın. Oyununuz ve profiliniz farklı yollar kullanıyorsa iki ortam değişkenini ayarlayın. Testler simüle edilmiş verileri kullanır.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

**Thunderstore**

```sh
./build.sh --thunderstore
dotnet run --project tests/Smoke.csproj -c Release -p:Thunderstore=true
```

**Thunderstore + `SaltyProximityVoiceChat.zip`** · + Zig 0.13.0 · tar

```sh
./build.sh
dotnet run --project tests/Smoke.csproj -c Release
```

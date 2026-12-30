# SaltyProximityVoiceChat · Svenska

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installera moden på varje spelares dator. Använd Steam-versionen av Valheim med crossplay avstängt. Spelare utan mod kan gå med men kan inte använda röstchatt.

Stäng spelet. Installera BepInExPack Valheim och modden i r2modman. Importera en lokal `*-Thunderstore.zip` via **Settings → Import local mod** och starta via **Start modded**. Vid manuell installation, installera först BepInEx och packa sedan upp `SaltyProximityVoiceChat.zip` i spelmappen eller profilens rotmapp.

När du uppgraderar, ta bort det gamla plugin-programmet först. Behåll din konfigurationsfil: `BepInEx/config/salty.proximitychat.cfg`

**Gränssnittet följer spelspråket. Mikrofonen är öppen som standard. Alla ljud, inklusive bakgrundsljud, skickas automatiskt till närliggande lyssnare inom 120 meter.**

## Standardtangenter

- **F8** — Röstinställningar
- **F9** — Tysta mikrofonen
- **F10** — Tysta andra spelare
- **V** — Prata
- **B** — Världsrop · Håll ned tangenten i upp till 10 sekunder.

Tryck på F8 i spelvärlden. Under ”Kontroller → Tangentbindningar” klickar du på den nuvarande tangenten och trycker på den nya. Välj ”Spara och stäng”.

## Mikrofonlägen

- **Håll för att prata** — Håll ned tangenten medan du talar.
- **Växla** — Tryck en gång för att prata och igen för att stoppa.
- **Röstaktivering** — Om det finns lyssnare inom räckvidd börjar sändningen när ljudet når tröskeln.
- **Alltid på** — Allt ljud skickas medan lyssnarna är i närheten.

**Mikrofon → Ingång / Tester** · Välj din inmatningsenhet med pilarna. Testa din mikrofon med hörlurar och justera förstärkningen. Testet använder din mikrofon även när den är avstängd, men ljudet stannar kvar på din dator.

Automatisk volymjustering ökar tyst tal och begränsar toppar. Minska förstärkningen om bakgrundsljudet är för högt.

**F8 → Mikrofon → Brusreducering** · Dämpar jämnt bakgrundsljud från till exempel en fläkt. Standard: 60 %. Välj 0 % för att stänga av.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Special** · Röstisolering (experimentell). Starta inspelningen och läs högt i 6 sekunder i ett tyst rum. Testa innan du aktiverar. **Spela in röstprov** → **Testa mikrofonen** → **Bara min röst**. Profilen sparas på datorn. Filtret belastar processorn, ger fördröjning och kan släppa igenom andras röster. `BepInEx/SaltyVoicePrivate/` · **Ta bort profil**.

- **Thunderstore** · `speaker-v1.bin` · Spela in ett nytt röstprov efter bytet från 0.9.x. Filtret kan inte skilja röster åt när flera talar samtidigt.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Bara min röst** → **Brusreducering** · **Kontrollens strikthet**: 60%

**F8 → Textstorlek** · − / + · 90–120%

**Kalibrera tröskeln** · För röstaktivering, starta kalibreringen och håll tyst i 2,5 sekunder. Justera tröskeln och fördröjningen efter tal om det behövs.

## Ljud och spelare

Om båda har version 0.9.6 eller senare kan du prata med spelare nära din grav tills du återuppstår. En öppen mikrofon förblir aktiv. Stäng av den med F9.

Det kortare av de två röstområdena gäller. Röster bleknar med avståndet. Vrid kameran för att ändra lyssningsriktning. Väggar, vatten och rum påverkar ljudet.

**Ljud → Tester → Stereotest med mikrofon** · Använd stereohörlurar. Tala kontinuerligt under stereotestet. Riktningen ändras varannan sekund.

**Ljud / Spelare** · Öka inkommande volym upp till 300 % eller justera varje spelare separat upp till 200 %. Om ljudet bryts upp, försök att öka bufferten från 30 till 50 millisekunder.

Gå med i samma värld, stå några meter från varandra och vänta på att Steam ska ansluta. Turas om att tala. Genom att öppna menyn, skriva i chatt eller byta till ett annat fönster stoppas överföringen.

## Samtal och integritet

**Världsrop** · Håll ned samtalsknappen för att prata med alla anslutna modanvändare i upp till 10 sekunder. Släpp för att stoppa. Vänta 60 sekunder från början av samtalet innan du trycker igen.

Samtal delar dina ungefärliga koordinater i steg om 8 meter även om din position är dold på kartan. Normala talpaket innehåller inga koordinater. Genom att stänga av mikrofonen blockeras också samtal.

Röst skickas direkt mellan spelare via Steam. Lokal diagnostik loggar tider, nivåer och avstånd utan att spela in ljud. Håll din konfiguration privat eftersom den innehåller Steam-identifierare. För att inaktivera loggning, ställ in:

```ini
[Diagnostics]
Enabled = false
```

## Dedikerad server (valfritt, experimentell)

Installera samma paket med BepInEx på servern för att ställa in vanliga regler. Starta servern en gång, stoppa den, redigera konfigurationsfilen och starta om den. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` sätter en övre gräns på 3–240 m för vanligt tal. `AllowShout = false` stänger av sändning och mottagning av världsrop hos kompatibla klienter.

Kompatibla klienter tillämpar dessa regler utan att ändra sina sparade inställningar. Äldre eller modifierade klienter kan ignorera dem. Serverregler har endast testats med simulerade anslutningar.

## Konfiguration och felsökning

Avsluta spelet innan du redigerar den här filen. Följande värden är standardinställningarna för nya profiler. `BepInEx/config/salty.proximitychat.cfg`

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

Som standard dämpas rösten inte av avstånd inom de första 3 meterna. Den kortaste räckvidden av de två spelarnas inställningar och serverns gräns gäller. Vid gränsen blir rösten helt tyst.

Mikrofonförstärkningen är 400 % som standard. Automatisk utjämning agerar före kodning och gäller även för samtal. Mätaren och kalibreringen använder nivån före automatisk korrigering.

Ljudbufferten kan ställas in från 10 till 80 ms i steg om 10 ms. Ändringen gäller nya röstkällor. En källa för vanligt tal tas bort efter en sekund utan paket.

Sten dämpar röster mer än trä. Minska dämpningen genom väggar för tydligare tal. Vid 0 % kontrolleras inga hinder. Ett massivt hinder döljer markeringen ovanför spelaren som talar.

Reflexer är starkast inomhus och under jord. Att ställa in reflektioner till noll inaktiverar inte det separata ekot för samtal. Under vattnet dämpas höga frekvenser.

Avståndet mäts från din karaktär. Om båda sidor låter likadant i stereotestet, kontrollera om monoljud är aktiverat i ditt system eller headset.

## Lokal diagnostik

Testa med två spelare som använder samma modversion. Vänta tio sekunder, tala tyst och normalt, jämför sedan en öppen dörr och en stängd dörr på samma avstånd. Notera tidpunkten för eventuella avbrott.

Avsluta spelet normalt och spara hela sessionsmappen från varje dator. De senaste fem sessionerna sparas. Leta efter sammanfattningen och händelsefilerna i denna mapp: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Om mappen saknas, kontrollera följande logg för laddningsfel. Denna logg kan innehålla personuppgifter. `BepInEx/LogOutput.log`

För att jämföra två sessioner från samma test, kör det här kommandot i källkatalogen med Python 3.9 eller senare. Ersätt de två sista argumenten med sessionsmapparna.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Paketnummer upprepas var 65536 bildruta. Luckor kan orsakas av filtrering eller förändringar i avstånd. Steam rapporterar tur och retur tid. Mätningarna slutar vid Unity-mixern och kan inte fastställa den exakta fördröjningen från mikrofon till hörlurar.

## Bygga från källkod

På Linux, installera följande verktyg och använd kommandona nedan. Ställ in de två miljövariablerna om ditt spel och din profil använder olika vägar. Testerna använder simulerade data.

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

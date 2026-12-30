# SaltyProximityVoiceChat · Latviešu

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Uzstādīšana

Instalējiet modi katra spēlētāja datorā. Izmantojiet Valheim Steam versiju ar izslēgtu šķērsspēli. Spēlētāji bez modifikācijas var pievienoties, bet nevar izmantot balss tērzēšanu.

Aizveriet spēli. Ar r2modman instalējiet BepInExPack Valheim un modifikāciju. Vietējo `*-Thunderstore.zip` importējiet ar **Settings → Import local mod** un palaidiet spēli ar **Start modded**. Manuāli vispirms instalējiet BepInEx, tad atspiediet `SaltyProximityVoiceChat.zip` spēles mapē vai profila saknes mapē.

Veicot jaunināšanu, vispirms noņemiet veco spraudni. Saglabājiet savu konfigurācijas failu: `BepInEx/config/salty.proximitychat.cfg`

**Interfeiss atbilst spēles valodai. Mikrofons pēc noklusējuma ir atvērts. Visas skaņas, ieskaitot fona troksni, tiek automātiski nosūtītas tuvumā esošajiem klausītājiem 120 metru rādiusā.**

## Noklusējuma taustiņi

- **F8** — Balss iestatījumi
- **F9** — Izslēgt mikrofonu
- **F10** — Izslēdziet skaņu citiem spēlētājiem
- **V** — Runāt / pārslēgt
- **B** — Sauciens visai pasaulei · Turiet nospiestu līdz 10 sekundēm.

Spēles pasaulē nospiediet F8. Sadaļā „Vadība → Taustiņu piesaiste” noklikšķiniet uz pašreizējā taustiņa un nospiediet jauno. Izvēlieties „Saglabājiet un aizveriet”.

## Mikrofona režīmi

- **Turiet, lai runātu** — Runāšanas laikā turiet taustiņu.
- **Pārslēgt** — Nospiediet vienu reizi, lai runātu, un vēlreiz, lai pārtrauktu.
- **Balss aktivizēšana** — Ja tuvumā ir klausītāji, pārraide sākas, kad skaņa sasniedz slieksni.
- **Vienmēr ieslēgts** — Viss audio tiek nosūtīts, kamēr klausītāji atrodas tuvumā.

**Mikrofons → Ievade / Pārbaudes** · Izvēlieties ievades ierīci ar bultiņām. Pārbaudiet savu mikrofonu ar austiņām un noregulējiet pastiprinājumu. Pārbaudē tiek izmantots jūsu mikrofons pat tad, ja tas ir izslēgts, bet skaņa paliek jūsu datorā.

Automātiskā skaļuma regulēšana uzlabo klusu runu un ierobežo maksimumus. Samaziniet pastiprinājumu, ja fona troksnis ir pārāk skaļš.

**F8 → Mikrofons → Trokšņu slāpēšana** · Slāpē pastāvīgu fona troksni, piemēram, ventilatora dūkoņu. Noklusējums: 60 %. Izvēlieties 0 %, lai izslēgtu filtru.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Īpaši** · Balss izolēšana (eksperimentāla). Sāc ierakstu un klusā telpā 6 sekundes lasi balsī. Pirms ieslēgšanas izmēģini. **Ierakstīt paraugu** → **Pārbaudīt mikrofonu** → **Tikai mana balss**. Profils paliek šajā datorā. Filtrs noslogo procesoru, palielina aizkavi un var laist cauri citas balsis. `BepInEx/SaltyVoicePrivate/` · **Dzēst profilu**.

- **Thunderstore** · `speaker-v1.bin` · Pēc pārejas no 0.9.x versijas ieraksti jaunu paraugu. Filtrs nevar nošķirt balsis, ja vairāki cilvēki runā vienlaikus.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Tikai mana balss** → **Trokšņu slāpēšana** · **Pārbaudes stingrība**: 60%

**F8 → Teksta lielums** · − / + · 90–120%

**Kalibrēt slieksni** · Lai aktivizētu balsi, sāciet kalibrēšanu un klusējiet 2,5 sekundes. Ja nepieciešams, pielāgojiet slieksni un aizkavi pēc runas.

## Skaņa un spēlētāji

Ja abi izmantojat versiju 0.9.6 vai jaunāku, līdz atdzimšanai varat sarunāties ar spēlētājiem sava kapa tuvumā. Atvērtais mikrofons paliek ieslēgts. Nospiediet F9, lai to izslēgtu.

Tiek piemērots īsākais no diviem balss diapazoniem. Balsis pazūd līdz ar attālumu. Pagrieziet kameru, lai mainītu klausīšanās virzienu. Sienas, ūdens un telpas ietekmē skaņu.

**Skaņa → Pārbaudes → Stereo tests ar mikrofonu** · Izmantojiet stereo austiņas. Stereo pārbaudes laikā runājiet nepārtraukti. Virziens mainās ik pēc divām sekundēm.

**Skaņa / Spēlētāji** · Palieliniet ienākošo skaļumu līdz 300% vai pielāgojiet katram spēlētājam atsevišķi līdz 200%. Ja skaņa pārtrūkst, mēģiniet palielināt buferi no 30 līdz 50 milisekundēm.

Pievienojieties tai pašai pasaulei, stāviet dažu metru attālumā viens no otra un gaidiet, kamēr Steam izveidos savienojumu. Runājiet pārmaiņus. Atverot izvēlni, ierakstot tērzētavā vai pārslēdzoties uz citu logu, pārraide tiek apturēta.

## Zvani un privātums

**Sauciens visai pasaulei** · Turiet nospiestu zvanīšanas taustiņu, lai runātu ar visiem savienotajiem mod lietotājiem līdz 10 sekundēm. Atlaidiet, lai apturētu. Pagaidiet 60 sekundes no zvana sākuma, pirms nospiediet vēlreiz.

Zvani kopīgo jūsu aptuvenās koordinātas ar 8 metru soļiem, pat ja jūsu atrašanās vieta kartē ir paslēpta. Parastās runas paketēs nav koordinātu. Izslēdzot mikrofonu, tiek bloķēti arī zvani.

Balss tiek sūtīta tieši starp spēlētājiem, izmantojot Steam. Vietējā diagnostika reģistrē laiku, līmeņus un attālumus, neierakstot audio. Saglabājiet savu konfigurāciju privātu, jo tajā ir Steam identifikatori. Lai atspējotu reģistrēšanu, iestatiet:

```ini
[Diagnostics]
Enabled = false
```

## Specializēts serveris (pēc izvēles, eksperimentāls)

Lai iestatītu kopīgus noteikumus, serverī instalējiet to pašu pakotni ar BepInEx. Vienreiz palaidiet serveri, apturiet to, rediģējiet konfigurācijas failu un restartējiet to. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` nosaka parastās sarunas maksimālo rādiusu no 3 līdz 240 m. `AllowShout = false` saderīgajiem klientiem izslēdz saucienu sūtīšanu un saņemšanu.

Saderīgi klienti piemēro šos noteikumus, nemainot savus saglabātos iestatījumus. Vecāki vai pārveidoti klienti var tos ignorēt. Servera noteikumi ir pārbaudīti tikai ar simulētiem savienojumiem.

## Konfigurācija un problēmu novēršana

Pirms šī faila rediģēšanas izejiet no spēles. Tālāk norādītās vērtības ir noklusējuma vērtības jauniem profiliem. `BepInEx/config/salty.proximitychat.cfg`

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

Pēc noklusējuma pirmajos 3 metros attālums skaļumu nesamazina. Tiek izmantots mazākais attālums no abu spēlētāju iestatījumiem un servera ierobežojuma. Pie šīs robežas balss apklust.

Pēc noklusējuma mikrofona pastiprinājums ir 400%. Automātiskā izlīdzināšana darbojas pirms kodēšanas un attiecas arī uz zvaniem. Mērītājs un kalibrēšana izmanto līmeni pirms automātiskās korekcijas.

Audio buferi var iestatīt no 10 līdz 80 ms ar 10 ms soli. Jaunā vērtība attiecas uz jauniem balss avotiem. Parastās sarunas avotu noņem pēc sekundes bez paketēm.

Akmens slāpē balsi vairāk nekā koks. Lai runu dzirdētu skaidrāk, samaziniet sienu slāpēšanu. Pie 0 % šķēršļus nepārbauda. Ciets šķērslis paslēpj marķieri virs spēlētāja, kurš runā.

Atspīdumi visspēcīgākie ir iekštelpās un pazemē. Atspulgu iestatīšana uz nulli neatspējo atsevišķu zvanu atbalsi. Zemūdens augstās frekvences ir vājinātas.

Attālums tiek mērīts no jūsu rakstura. Ja stereo testā abas puses izklausās vienādi, pārbaudiet, vai jūsu sistēmā vai austiņās ir iespējots mono audio.

## Vietējā diagnostika

Testējiet ar diviem spēlētājiem, izmantojot vienu un to pašu mod versiju. Pagaidiet desmit sekundes, runājiet klusi un normāli, tad salīdziniet atvērtas durvis un aizvērtas durvis vienādā attālumā. Ievērojiet pārtraukumu laiku.

Izejiet no spēles kā parasti un saglabājiet visu sesijas mapi no katra datora. Tiek saglabātas pēdējās piecas sesijas. Meklējiet kopsavilkuma un notikumu failus šajā mapē: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ja mapes trūkst, pārbaudiet, vai šajā žurnālā nav ielādes kļūdu. Šajā žurnālā var būt personas dati. `BepInEx/LogOutput.log`

Lai salīdzinātu divas viena testa sesijas, palaidiet šo komandu avota direktorijā ar Python 3.9 vai jaunāku versiju. Aizstāt pēdējos divus argumentus ar sesijas mapēm.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakešu numuri atkārtojas ik pēc 65536 kadriem. Atstarpes var izraisīt filtrēšana vai attāluma izmaiņas. Steam ziņo turp un atpakaļ laiku. Mērījumi beidzas ar Unity mikseri un nevar noteikt precīzu aizkavi no mikrofona līdz austiņām.

## Būvēšana no pirmkoda

Operētājsistēmā Linux instalējiet tālāk norādītos rīkus un izmantojiet tālāk norādītās komandas. Iestatiet divus vides mainīgos, ja jūsu spēle un profils izmanto dažādus ceļus. Pārbaudēs tiek izmantoti simulēti dati.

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

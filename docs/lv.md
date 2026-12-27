# SaltyProximityVoiceChat · Latviešu

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Uzstādīšana

Instalējiet modi katra spēlētāja datorā. Izmantojiet Valheim Steam versiju ar izslēgtu šķērsspēli. Spēlētāji bez modifikācijas var pievienoties, bet nevar izmantot balss tērzēšanu.

Aizveriet spēli. Instalējiet BepInExPack Valheim un šo modi ar r2modman. Manuālai instalēšanai izņemiet šo arhīvu savā spēlē vai profila mapē: `SaltyProximityVoiceChat.zip`

Veicot jaunināšanu, vispirms noņemiet veco spraudni. Saglabājiet savu konfigurācijas failu: `BepInEx/config/salty.proximitychat.cfg`

**Interfeiss atbilst spēles valodai. Mikrofons pēc noklusējuma ir atvērts. Visas skaņas, ieskaitot fona troksni, tiek automātiski nosūtītas tuvumā esošajiem klausītājiem 60 metru rādiusā.**

## Noklusējuma taustiņi

- **F8** — Balss iestatījumi
- **F9** — Izslēgt mikrofonu
- **F10** — Izslēdziet skaņu citiem spēlētājiem
- **V** — Runājiet
- **B** — Zvanīt visiem spēlētājiem (turiet līdz 10 sekundēm)

Nospiediet pašreizējo taustiņu vadības cilnē, pēc tam nospiediet jaunu taustiņu, lai mainītu iesiešanu. Saglabājiet izmaiņas, izmantojot pogu apakšējā labajā stūrī.

## Mikrofona režīmi

- **Turiet, lai runātu** — Runāšanas laikā turiet taustiņu.
- **Pārslēgt** — Nospiediet vienu reizi, lai runātu, un vēlreiz, lai pārtrauktu.
- **Balss aktivizēšana** — Kad spēlētāji atrodas tuvumā, tiek sūtītas tikai skaņas, kas pārsniedz slieksni.
- **Vienmēr ieslēgts** — Viss audio tiek nosūtīts, kamēr klausītāji atrodas tuvumā.

Izvēlieties ievades ierīci ar bultiņām. Pārbaudiet savu mikrofonu ar austiņām un noregulējiet pastiprinājumu. Pārbaudē tiek izmantots jūsu mikrofons pat tad, ja tas ir izslēgts, bet skaņa paliek jūsu datorā.

Automātiskā skaļuma regulēšana uzlabo klusu runu un ierobežo maksimumus. Samaziniet pastiprinājumu, ja fona troksnis ir pārāk skaļš.

**Iestatiet slieksni, izmantojot telpas troksni** · Lai aktivizētu balsi, sāciet kalibrēšanu un klusējiet 2,5 sekundes. Ja nepieciešams, pielāgojiet slieksni un aizkavi pēc runas.

## Skaņa un atskaņotāji

Tiek piemērots īsākais no diviem balss diapazoniem. Balsis pazūd līdz ar attālumu. Pagrieziet kameru, lai mainītu klausīšanās virzienu. Sienas, ūdens un telpas ietekmē skaņu.

**Stereo tests ar mikrofonu** · Izmantojiet stereo austiņas. Stereo pārbaudes laikā runājiet nepārtraukti. Virziens mainās ik pēc divām sekundēm.

Palieliniet ienākošo skaļumu līdz 300% vai pielāgojiet katram atskaņotājam atsevišķi līdz 200%. Ja skaņa pārtrūkst, mēģiniet palielināt buferi no 30 līdz 50 milisekundēm.

Pievienojieties tai pašai pasaulei, stāviet dažu metru attālumā viens no otra un gaidiet, kamēr Steam izveidos savienojumu. Runājiet pārmaiņus. Atverot izvēlni, ierakstot tērzētavā vai pārslēdzoties uz citu logu, pārraide tiek apturēta.

## Zvani un privātums

Turiet nospiestu zvanīšanas taustiņu, lai runātu ar visiem savienotajiem mod lietotājiem līdz 10 sekundēm. Atlaidiet, lai apturētu. Pagaidiet 60 sekundes no zvana sākuma, pirms nospiediet vēlreiz.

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
MaxRadius = 60
AllowShout = true
```

Serveris var ierobežot diapazonu no 3 līdz 60 metriem. Šis iestatījums atspējo zvanus visiem: `AllowShout = false`

Saderīgi klienti piemēro šos noteikumus, nemainot savus saglabātos iestatījumus. Vecāki vai pārveidoti klienti var tos ignorēt. Servera noteikumi ir pārbaudīti tikai ar simulētiem savienojumiem.

## Konfigurācija un problēmu novēršana

Pirms šī faila rediģēšanas izejiet no spēles. Tālāk norādītās vērtības ir noklusējuma vērtības jauniem profiliem. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Voice]
Mode = Open
Radius = 60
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

Pirmie trīs metri ir pilnā skaļumā. Piemērots spēlētāja vai servera izvēlētais īsākais diapazons. Tādā attālumā skaņa pazūd līdz klusumam.

Pēc noklusējuma mikrofona pastiprinājums ir 400%. Automātiskā izlīdzināšana darbojas pirms kodēšanas un attiecas arī uz zvaniem. Mērītājs un kalibrēšana izmanto līmeni pirms automātiskās korekcijas.

Skaņas buferi var iestatīt no 10 līdz 80 milisekundēm ar soļiem pa 10. Izmaiņas stājas spēkā, kad nākamais audio avots sākas pēc vairāk nekā vienas sekundes pauzes.

Akmens bloķē vairāk skaņas nekā koks. Samaziniet sienas trokšņa slāpēšanu, lai skaidrāk dzirdētu balsis. Pie nulles šķēršļu noteikšana ir atspējota. Cieta barjera slēpj marķieri virs skaļruņa.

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

## Ēka no avota

Operētājsistēmā Linux instalējiet tālāk norādītos rīkus un izmantojiet tālāk norādītās komandas. Iestatiet divus vides mainīgos, ja jūsu spēle un profils izmanto dažādus ceļus. Pārbaudēs tiek izmantoti simulēti dati.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

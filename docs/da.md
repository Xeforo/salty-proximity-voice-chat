# SaltyProximityVoiceChat · Dansk

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installer mod'et på hver spillers computer. Brug Steam-versionen af Valheim med krydsspil slået fra. Spillere uden mod kan deltage, men kan ikke bruge voice chat.

Luk spillet. Installer BepInExPack Valheim og moddet i r2modman. Importér et lokalt `*-Thunderstore.zip` via **Settings → Import local mod**, og start med **Start modded**. Ved manuel installation skal du først installere BepInEx og derefter udpakke `SaltyProximityVoiceChat.zip` i spillets mappe eller profilmappens rod.

Når du opgraderer, skal du først fjerne det gamle plugin. Behold din konfigurationsfil: `BepInEx/config/salty.proximitychat.cfg`

**Interfacet følger spilsproget. Mikrofonen er åben som standard. Alle lyde, inklusive baggrundsstøj, sendes automatisk til lyttere i nærheden inden for 120 meter.**

## Standardtaster

- **F8** — Stemmeindstillinger
- **F9** — Slå mikrofon fra
- **F10** — Slå lyden fra for andre spillere
- **V** — Snak
- **B** — Kald til hele verden · Hold nede for at kalde i op til 10 sekunder.

Tryk på F8 i verdenen. Under „Styringer → Tastebindinger“ skal du klikke på den nuværende tast og trykke på den nye. Vælg „Gem og luk“.

## Mikrofontilstande

- **Hold for at tale** — Hold tasten nede, mens du taler.
- **Skift** — Tryk én gang for at tale og igen for at stoppe.
- **Stemmeaktivering** — Lyden sendes fra tærsklen nås, hvis der er lyttere i nærheden.
- **Altid tændt** — Al lyd sendes, mens lytterne er i nærheden.

**Mikrofon → Input / Test** · Vælg din inputenhed med pilene. Test din mikrofon med hovedtelefoner og juster forstærkningen. Testen bruger din mikrofon, selv når den er slået fra, men lyden forbliver på din computer.

Automatisk lydstyrkejustering forstærker svag tale og begrænser lydtoppe. Reducer forstærkningen, hvis baggrundsstøjen er for høj.

**F8 → Mikrofon → Støjreduktion** · Dæmper konstant baggrundsstøj, f.eks. fra en blæser. Standard: 60 %. Vælg 0 % for at slå filteret fra.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Særligt** · Stemmeisolering (forsøg). Start optagelsen, og læs højt i 6 sekunder i et stille rum. Test før aktivering. **Optag stemmeprøve** → **Test mikrofon** → **Kun min stemme**. Profilen bliver på computeren. Filteret belaster processoren, giver forsinkelse og kan lade andre stemmer slippe igennem. `BepInEx/SaltyVoicePrivate/` · **Slet profil**.

- **Thunderstore** · `speaker-v1.bin` · Optag en ny stemmeprøve efter skift fra 0.9.x. Filteret kan ikke adskille stemmer, når flere taler samtidig.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Kun min stemme** → **Støjreduktion** · **Kontrolniveau**: 60%

**F8 → Tekststørrelse** · − / + · 90–120%

**Kalibrer tærskel** · For stemmeaktivering skal du starte kalibreringen og forblive stille i 2,5 sekunder. Juster tærsklen og forsinkelsen efter tale, hvis det er nødvendigt.

## Lyd og spillere

Hvis begge har version 0.9.6 eller nyere, kan du tale med spillere ved din grav, indtil du genopstår. En åben mikrofon forbliver aktiv. Slå den fra med F9.

Det korteste af de to lydområder gælder. Stemmer falmer med afstand. Drej kameraet for at ændre lytteretningen. Vægge, vand og rum påvirker lyden.

**Lyd → Test → Stereo test med mikrofon** · Brug stereohovedtelefoner. Tal kontinuerligt under stereotesten. Retningen skifter hvert andet sekund.

**Lyd / Spillere** · Øg indgående lydstyrke op til 300 % eller juster hver afspiller separat op til 200 %. Hvis lyden bryder op, kan du prøve at øge bufferen fra 30 til 50 millisekunder.

Slut dig til den samme verden, stå et par meter fra hinanden, og vent på, at Steam får forbindelse. Skift til at tale. Åbning af menuen, indtastning i chat eller skift til et andet vindue stopper transmissionen.

## Opkald og privatliv

**Kald til hele verden** · Hold opkaldstasten nede for at tale med alle tilsluttede mod-brugere i op til 10 sekunder. Slip for at stoppe. Vent 60 sekunder fra starten af kaldet, før du trykker igen.

Opkald deler dine omtrentlige koordinater i trin på 8 meter, selvom din position er skjult på kortet. Normale talepakker indeholder ingen koordinater. Slukning af mikrofonen blokerer også opkald.

Stemmen sendes direkte mellem spillere via Steam. Lokal diagnostik logger timings, niveauer og afstande uden optagelse af lyd. Hold din konfiguration privat, fordi den indeholder Steam-id'er. For at deaktivere logning skal du indstille:

```ini
[Diagnostics]
Enabled = false
```

## Dedikeret server (valgfrit, eksperimentel)

Installer den samme pakke med BepInEx på serveren for at sætte fælles regler. Start serveren én gang, stop den, rediger konfigurationsfilen og genstart den. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` sætter en øvre grænse på 3–240 m for almindelig tale. `AllowShout = false` slår afsendelse og modtagelse af kald fra for kompatible klienter.

Kompatible klienter anvender disse regler uden at ændre deres gemte indstillinger. Ældre eller ændrede klienter kan ignorere dem. Serverregler er kun blevet testet med simulerede forbindelser.

## Konfiguration og fejlfinding

Afslut spillet, før du redigerer denne fil. Følgende værdier er standardværdierne for nye profiler. `BepInEx/config/salty.proximitychat.cfg`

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

Som standard dæmpes lyden ikke inden for 3 m. Den korteste rækkevidde fra de to spilleres indstillinger og serverens grænse gælder. Lyden forsvinder ved den grænse.

Mikrofonforstærkningen er som standard 400 %. Automatisk nivellering virker før indkodning og gælder også for opkald. Måleren og kalibreringen bruger niveauet før automatisk korrektion.

Lydbufferen kan indstilles fra 10 til 80 ms i trin på 10 ms. Den nye værdi gælder for nye stemmekilder. En kilde til almindelig tale udløber efter et sekund uden pakker.

Sten dæmper stemmen mere end træ. Skru ned for dæmpning gennem vægge for at høre talen tydeligere. Ved 0 % kontrolleres forhindringer ikke. En tæt barriere skjuler mærket over den spiller, der taler.

Refleksioner er stærkest indendørs og under jorden. Indstilling af refleksioner til nul deaktiverer ikke det separate ekko for opkald. Under vandet dæmpes høje frekvenser.

Afstand måles fra din karakter. Hvis begge sider lyder ens i stereotesten, skal du kontrollere, om monolyd er aktiveret i dit system eller headset.

## Lokal diagnostik

Test med to spillere, der bruger den samme mod-version. Vent ti sekunder, tal stille og normalt, og sammenlign derefter en åben dør og en lukket dør i samme afstand. Bemærk tidspunktet for eventuelle afbrydelser.

Afslut spillet normalt og gem hele sessionsmappen fra hver computer. De sidste fem sessioner holdes. Se efter oversigten og begivenhedsfilerne i denne mappe: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Hvis mappen mangler, skal du kontrollere følgende log for indlæsningsfejl. Denne log kan indeholde personlige data. `BepInEx/LogOutput.log`

For at sammenligne to sessioner fra samme test skal du køre denne kommando i kildebiblioteket med Python 3.9 eller nyere. Erstat de to sidste argumenter med sessionsmapperne.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakkenumre gentages for hver 65536 rammer. Huller kan være forårsaget af filtrering eller ændringer i afstand. Steam rapporterer tur-retur tid. Målingerne slutter ved Unity mixeren og kan ikke bestemme den nøjagtige forsinkelse fra mikrofon til hovedtelefoner.

## Byg fra kildekoden

På Linux skal du installere følgende værktøjer og bruge kommandoerne nedenfor. Indstil de to miljøvariabler, hvis dit spil og din profil bruger forskellige stier. Testene bruger simulerede data.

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

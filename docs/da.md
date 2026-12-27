# SaltyProximityVoiceChat · Dansk

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installer mod'et på hver spillers computer. Brug Steam-versionen af ​​Valheim med krydsspil slået fra. Spillere uden mod kan deltage, men kan ikke bruge voice chat.

Luk spillet. Installer BepInExPack Valheim og denne mod med r2modman. For manuel installation skal du udpakke følgende arkiv i din spil- eller profilmappe: `SaltyProximityVoiceChat.zip`

Når du opgraderer, skal du først fjerne det gamle plugin. Behold din konfigurationsfil: `BepInEx/config/salty.proximitychat.cfg`

**Interfacet følger spilsproget. Mikrofonen er åben som standard. Alle lyde, inklusive baggrundsstøj, sendes automatisk til lyttere i nærheden inden for 60 meter.**

## Standardtaster

- **F8** — Stemmeindstillinger
- **F9** — Slå mikrofon fra
- **F10** — Slå lyden fra for andre spillere
- **V** — Snak
- **B** — Ring til alle spillere (hold i op til 10 sekunder)

Tryk på den aktuelle tast i kontrolfanen, og tryk derefter på en ny tast for at ændre bindingen. Gem dine ændringer med knappen nederst til højre.

## Mikrofontilstande

- **Hold for at tale** — Hold tasten nede, mens du taler.
- **Skift** — Tryk én gang for at tale og igen for at stoppe.
- **Stemmeaktivering** — Når spillere er i nærheden, sendes kun lyde over tærsklen.
- **Altid tændt** — Al lyd sendes, mens lytterne er i nærheden.

Vælg din inputenhed med pilene. Test din mikrofon med hovedtelefoner og juster forstærkningen. Testen bruger din mikrofon, selv når den er slået fra, men lyden forbliver på din computer.

Automatisk lydstyrkejustering øger stille tale og begrænser peaks. Reducer forstærkningen, hvis baggrundsstøjen er for høj.

**Indstil tærskel ved hjælp af rumstøj** · For stemmeaktivering skal du starte kalibreringen og forblive stille i 2,5 sekunder. Juster tærsklen og forsinkelsen efter tale, hvis det er nødvendigt.

## Lyd og afspillere

Det korteste af de to lydområder gælder. Stemmer falmer med afstand. Drej kameraet for at ændre lytteretningen. Vægge, vand og rum påvirker lyden.

**Stereo test med mikrofon** · Brug stereohovedtelefoner. Tal kontinuerligt under stereotesten. Retningen skifter hvert andet sekund.

Øg indgående lydstyrke op til 300 % eller juster hver afspiller separat op til 200 %. Hvis lyden bryder op, kan du prøve at øge bufferen fra 30 til 50 millisekunder.

Slut dig til den samme verden, stå et par meter fra hinanden, og vent på, at Steam får forbindelse. Skift til at tale. Åbning af menuen, indtastning i chat eller skift til et andet vindue stopper transmissionen.

## Opkald og privatliv

Hold opkaldstasten nede for at tale med alle tilsluttede mod-brugere i op til 10 sekunder. Slip for at stoppe. Vent 60 sekunder fra starten af ​​opkaldet, før du trykker igen.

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
MaxRadius = 60
AllowShout = true
```

Serveren kan begrænse rækkevidden til mellem 3 og 60 meter. Følgende indstilling deaktiverer opkald for alle: `AllowShout = false`

Kompatible klienter anvender disse regler uden at ændre deres gemte indstillinger. Ældre eller ændrede klienter kan ignorere dem. Serverregler er kun blevet testet med simulerede forbindelser.

## Konfiguration og fejlfinding

Afslut spillet, før du redigerer denne fil. Følgende værdier er standardværdierne for nye profiler. `BepInEx/config/salty.proximitychat.cfg`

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

De første tre meter er på fuld volumen. Den kortere rækkevidde valgt af enten spilleren eller serveren gælder. Lyden forsvinder til stilhed på den afstand.

Mikrofonforstærkningen er som standard 400 %. Automatisk nivellering virker før indkodning og gælder også for opkald. Måleren og kalibreringen bruger niveauet før automatisk korrektion.

Lydbufferen kan indstilles fra 10 til 80 millisekunder i trin på 10. Ændringer træder i kraft, når den næste lydkilde starter efter en pause på mere end et sekund.

Sten blokerer mere lyd end træ. Reducer vægdæmpning for at høre stemmer tydeligere. Ved nul er forhindringsdetektion deaktiveret. En solid barriere skjuler markøren over højttaleren.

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

## Byg fra kilden

På Linux skal du installere følgende værktøjer og bruge kommandoerne nedenfor. Indstil de to miljøvariabler, hvis dit spil og din profil bruger forskellige stier. Testene bruger simulerede data.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

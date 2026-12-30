# SaltyProximityVoiceChat · Norsk

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installasjon

Installer moden på hver spillers datamaskin. Bruk Steam-versjonen av Valheim med kryssspill slått av. Spillere uten mod kan bli med, men kan ikke bruke talechat.

Lukk spillet. Installer BepInExPack Valheim og modden i r2modman. Importer en lokal `*-Thunderstore.zip` via **Settings → Import local mod**, og start spillet med **Start modded**. Ved manuell installasjon, installer BepInEx først, og pakk ut `SaltyProximityVoiceChat.zip` i spillmappen eller roten av profilmappen.

Når du oppgraderer, fjern den gamle plugin-modulen først. Behold konfigurasjonsfilen din: `BepInEx/config/salty.proximitychat.cfg`

**Grensesnittet følger spillspråket. Mikrofonen er åpen som standard. Alle lyder, inkludert bakgrunnsstøy, sendes automatisk til lyttere i nærheten innen 120 meter.**

## Standardtaster

- **F8** — Stemmeinnstillinger
- **F9** — Demp mikrofonen
- **F10** — Demp andre spillere
- **V** — Snakk
- **B** — Verdensanrop · Hold nede i opptil 10 sekunder.

Trykk F8 i spillverdenen. Under «Styringer → Tastebindinger» klikker du på gjeldende tast og trykker på den nye. Velg «Lagre og lukk».

## Mikrofonmoduser

- **Hold for å snakke** — Hold nede tasten mens du snakker.
- **Veksle** — Trykk én gang for å snakke og igjen for å stoppe.
- **Stemmeaktivering** — Sendingen starter når lyden når terskelen, hvis det er lyttere innen rekkevidde.
- **Alltid på** — All lyd sendes mens lytterne er i nærheten.

**Mikrofon → Inngang / Tester** · Velg inndataenheten med pilene. Test mikrofonen din med hodetelefoner og juster forsterkningen. Testen bruker mikrofonen din selv når den er dempet, men lyden forblir på datamaskinen.

Automatisk volumjustering øker stille tale og begrenser topper. Reduser forsterkningen hvis bakgrunnsstøyen er for høy.

**F8 → Mikrofon → Støyreduksjon** · Demper jevn bakgrunnsstøy, for eksempel fra en vifte. Standard: 60 %. Velg 0 % for å slå av filteret.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Spesielt** · Stemmeisolering (forsøk). Start opptaket og les høyt i 6 sekunder i et stille rom. Test før aktivering. **Ta opp stemmeprøve** → **Test mikrofonen** → **Bare min stemme**. Profilen blir på datamaskinen. Filteret belaster prosessoren, gir forsinkelse og kan slippe gjennom andre stemmer. `BepInEx/SaltyVoicePrivate/` · **Slett profil**.

- **Thunderstore** · `speaker-v1.bin` · Ta opp en ny stemmeprøve etter overgangen fra 0.9.x. Filteret kan ikke skille stemmene til personer som snakker samtidig.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Bare min stemme** → **Støyreduksjon** · **Kontrollnivå**: 60%

**F8 → Tekststørrelse** · − / + · 90–120%

**Kalibrer terskelen** · For stemmeaktivering, start kalibrering og hold deg stille i 2,5 sekunder. Juster terskelen og forsinkelsen etter tale om nødvendig.

## Lyd og spillere

Hvis begge har versjon 0.9.6 eller nyere, kan du snakke med spillere i nærheten av graven din til du gjenoppstår. En åpen mikrofon forblir aktiv. Slå den av med F9.

Det korteste av de to stemmeområdene gjelder. Stemmer blekner med avstand. Vri kameraet for å endre lytteretningen. Vegger, vann og rom påvirker lyden.

**Lyd → Tester → Stereo test med mikrofon** · Bruk stereohodetelefoner. Snakk kontinuerlig under stereotesten. Retningen endres hvert annet sekund.

**Lyd / Spillere** · Øk innkommende volum med opptil 300 % eller juster hver spiller separat opp til 200 %. Hvis lyden bryter opp, kan du prøve å øke bufferen fra 30 til 50 millisekunder.

Bli med i den samme verden, stå noen meter fra hverandre og vent på at Steam skal koble seg til. Bytt på å snakke. Åpne menyen, skrive i chat eller bytte til et annet vindu stopper overføringen.

## Samtaler og personvern

**Verdensanrop** · Hold ringetasten nede for å snakke med alle tilkoblede mod-brukere i opptil 10 sekunder. Slipp for å stoppe. Vent 60 sekunder fra begynnelsen av samtalen før du trykker igjen.

Samtaler deler dine omtrentlige koordinater i trinn på 8 meter selv om posisjonen din er skjult på kartet. Vanlige talepakker inneholder ingen koordinater. Demping av mikrofonen blokkerer også anrop.

Stemmen sendes direkte mellom spillere via Steam. Lokal diagnostikk logger tider, nivåer og avstander uten å ta opp lyd. Hold konfigurasjonen din privat fordi den inneholder Steam-identifikatorer. For å deaktivere logging, sett:

```ini
[Diagnostics]
Enabled = false
```

## Dedikert server (valgfritt, eksperimentell)

Installer den samme pakken med BepInEx på serveren for å angi vanlige regler. Start serveren én gang, stopp den, rediger konfigurasjonsfilen og start den på nytt. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` setter en øvre grense på 3–240 m for vanlig tale. `AllowShout = false` deaktiverer sending og mottak av verdensanrop på kompatible klienter.

Kompatible klienter bruker disse reglene uten å endre de lagrede innstillingene. Eldre eller modifiserte klienter kan ignorere dem. Serverregler har kun blitt testet med simulerte tilkoblinger.

## Konfigurasjon og feilsøking

Avslutt spillet før du redigerer denne filen. Følgende verdier er standardverdiene for nye profiler. `BepInEx/config/salty.proximitychat.cfg`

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

Som standard dempes ikke stemmen av avstand de første 3 meterne. Den korteste rekkevidden av de to spillernes innstillinger og servergrensen gjelder. Ved den grensen blir stemmen helt borte.

Mikrofonforsterkningen er 400 % som standard. Automatisk nivåjustering virker før koding og gjelder også for samtaler. Måleren og kalibreringen bruker nivået før automatisk korreksjon.

Lydbufferen kan settes til 10–80 ms i trinn på 10 ms. Den nye verdien gjelder nye stemmekilder. En kilde for vanlig tale fjernes etter ett sekund uten pakker.

Stein demper tale mer enn tre. Reduser veggdempingen hvis du har problemer med å høre hva som sies. Ved 0 % sjekkes ikke hindringer. En tett barriere skjuler merket over spilleren som snakker.

Refleksjoner er sterkest innendørs og under jorden. Å sette refleksjoner til null deaktiverer ikke det separate ekkoet for samtaler. Under vann blir høye frekvenser dempet.

Avstanden måles fra karakteren din. Hvis begge sider høres likt ut i stereotesten, kontroller om monolyd er aktivert i systemet eller headsettet.

## Lokal diagnostikk

Test med to spillere som bruker samme modversjon. Vent ti sekunder, snakk stille og normalt, og sammenlign deretter en åpen dør og en lukket dør i samme avstand. Legg merke til tidspunktet for eventuelle avbrudd.

Avslutt spillet på vanlig måte og lagre hele øktmappen fra hver datamaskin. De siste fem øktene beholdes. Se etter sammendraget og hendelsesfilene i denne mappen: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Hvis mappen mangler, sjekk følgende logg for lastefeil. Denne loggen kan inneholde personopplysninger. `BepInEx/LogOutput.log`

For å sammenligne to økter fra samme test, kjør denne kommandoen i kildekatalogen med Python 3.9 eller nyere. Erstatt de to siste argumentene med øktmappene.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakkenumre gjentas hver 65536 rammer. Huller kan være forårsaket av filtrering eller endringer i avstand. Steam rapporterer tur-retur tid. Målingene slutter ved Unity-mikseren og kan ikke bestemme den eksakte forsinkelsen fra mikrofon til hodetelefoner.

## Bygging fra kildekoden

På Linux, installer følgende verktøy og bruk kommandoene nedenfor. Angi de to miljøvariablene hvis spillet og profilen din bruker forskjellige baner. Testene bruker simulerte data.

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

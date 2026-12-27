# SaltyProximityVoiceChat · Norsk

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installasjon

Installer moden på hver spillers datamaskin. Bruk Steam-versjonen av Valheim med kryssspill slått av. Spillere uten mod kan bli med, men kan ikke bruke talechat.

Lukk spillet. Installer BepInExPack Valheim og denne modden med r2modman. For manuell installasjon, pakk ut følgende arkiv i spill- eller profilmappen din: `SaltyProximityVoiceChat.zip`

Når du oppgraderer, fjern den gamle plugin-modulen først. Behold konfigurasjonsfilen din: `BepInEx/config/salty.proximitychat.cfg`

**Grensesnittet følger spillspråket. Mikrofonen er åpen som standard. Alle lyder, inkludert bakgrunnsstøy, sendes automatisk til lyttere i nærheten innen 60 meter.**

## Standardnøkler

- **F8** — Stemmeinnstillinger
- **F9** — Demp mikrofonen
- **F10** — Demp andre spillere
- **V** — Snakk
- **B** — Ring alle spillere (hold i opptil 10 sekunder)

Trykk på gjeldende tast i kontrollfanen, og trykk deretter på en ny tast for å endre bindingen. Lagre endringene dine med knappen nederst til høyre.

## Mikrofonmoduser

- **Hold for å snakke** — Hold nede tasten mens du snakker.
- **Veksle** — Trykk én gang for å snakke og igjen for å stoppe.
- **Stemmeaktivering** — Når spillere er i nærheten, sendes kun lyder over terskelen.
- **Alltid på** — All lyd sendes mens lytterne er i nærheten.

Velg inndataenheten med pilene. Test mikrofonen din med hodetelefoner og juster forsterkningen. Testen bruker mikrofonen din selv når den er dempet, men lyden forblir på datamaskinen.

Automatisk volumjustering øker stille tale og begrenser topper. Reduser forsterkningen hvis bakgrunnsstøyen er for høy.

**Still inn terskel ved hjelp av romstøy** · For stemmeaktivering, start kalibrering og hold deg stille i 2,5 sekunder. Juster terskelen og forsinkelsen etter tale om nødvendig.

## Lyd og spillere

Det korteste av de to stemmeområdene gjelder. Stemmer blekner med avstand. Vri kameraet for å endre lytteretningen. Vegger, vann og rom påvirker lyden.

**Stereo test med mikrofon** · Bruk stereohodetelefoner. Snakk kontinuerlig under stereotesten. Retningen endres hvert annet sekund.

Øk innkommende volum med opptil 300 % eller juster hver spiller separat opp til 200 %. Hvis lyden bryter opp, kan du prøve å øke bufferen fra 30 til 50 millisekunder.

Bli med i den samme verden, stå noen meter fra hverandre og vent på at Steam skal koble seg til. Bytt på å snakke. Åpne menyen, skrive i chat eller bytte til et annet vindu stopper overføringen.

## Samtaler og personvern

Hold ringetasten nede for å snakke med alle tilkoblede mod-brukere i opptil 10 sekunder. Slipp for å stoppe. Vent 60 sekunder fra begynnelsen av samtalen før du trykker igjen.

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
MaxRadius = 60
AllowShout = true
```

Serveren kan begrense rekkevidden til mellom 3 og 60 meter. Følgende innstilling deaktiverer samtaler for alle: `AllowShout = false`

Kompatible klienter bruker disse reglene uten å endre de lagrede innstillingene. Eldre eller modifiserte klienter kan ignorere dem. Serverregler har kun blitt testet med simulerte tilkoblinger.

## Konfigurasjon og feilsøking

Avslutt spillet før du redigerer denne filen. Følgende verdier er standardverdiene for nye profiler. `BepInEx/config/salty.proximitychat.cfg`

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

De tre første meterne er på fullt volum. Den kortere rekkevidden valgt av enten spilleren eller serveren gjelder. Lyden blekner til stillhet på den avstanden.

Mikrofonforsterkningen er 400 % som standard. Automatisk nivellering virker før koding og gjelder også for samtaler. Måleren og kalibreringen bruker nivået før automatisk korreksjon.

Lydbufferen kan stilles inn fra 10 til 80 millisekunder i trinn på 10. Endringer trer i kraft når neste lydkilde starter etter en pause på mer enn ett sekund.

Stein blokkerer mer lyd enn tre. Reduser veggdemping for å høre stemmene tydeligere. Ved null er hindringsdeteksjon deaktivert. En solid barriere skjuler markøren over høyttaleren.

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

## Bygger fra kilden

På Linux, installer følgende verktøy og bruk kommandoene nedenfor. Angi de to miljøvariablene hvis spillet og profilen din bruker forskjellige baner. Testene bruker simulerte data.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

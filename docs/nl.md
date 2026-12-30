# SaltyProximityVoiceChat · Nederlands

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installatie

Installeer de mod op de computer van elke speler. Gebruik de Steam-versie van Valheim met crossplay uitgeschakeld. Spelers zonder de mod kunnen meedoen, maar kunnen geen voicechat gebruiken.

Sluit het spel. Installeer BepInExPack Valheim en de mod in r2modman. Importeer een lokale `*-Thunderstore.zip` via **Settings → Import local mod** en start met **Start modded**. Installeer bij handmatige installatie eerst BepInEx en pak dan `SaltyProximityVoiceChat.zip` uit in de gamemap of de hoofdmap van het profiel.

Verwijder bij het upgraden eerst de oude plug-in. Bewaar uw configuratiebestand: `BepInEx/config/salty.proximitychat.cfg`

**De interface volgt de speltaal. De microfoon is standaard geopend. Alle geluiden, inclusief achtergrondgeluiden, worden automatisch naar luisteraars in de buurt binnen een straal van 120 meter gestuurd.**

## Standaardtoetsen

- **F8** — Steminstellingen
- **F9** — Microfoon dempen
- **F10** — Demp andere spelers
- **V** — Praat
- **B** — Oproep aan de hele wereld · Houd de toets maximaal 10 seconden ingedrukt.

Druk in de spelwereld op F8. Klik bij ‘Bediening → Toetstoewijzing’ op de huidige toets en druk op de nieuwe. Kies ‘Opslaan en sluiten’.

## Microfoonmodi

- **Ingedrukt houden** — Houd de toets ingedrukt terwijl u spreekt.
- **Aan/uit schakelen** — Druk één keer om te praten en nogmaals om te stoppen.
- **Stemactivering** — Het zenden begint bij de drempel als er luisteraars in de buurt zijn.
- **Altijd aan** — Alle audio wordt verzonden terwijl luisteraars in de buurt zijn.

**Microfoon → Invoer / Tests** · Kies uw invoerapparaat met de pijlen. Test uw microfoon met een hoofdtelefoon en pas de versterking aan. De test maakt gebruik van uw microfoon, zelfs als deze is gedempt, maar het geluid blijft op uw computer staan.

Automatische volumeaanpassing versterkt zachte spraak en beperkt pieken. Verlaag de versterking als het achtergrondgeluid te luid is.

**F8 → Microfoon → Ruisonderdrukking** · Dempt constant achtergrondgeluid, zoals het gezoem van een ventilator. Standaard: 60%. Kies 0% om het filter uit te schakelen.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Speciaal** · Stemisolatie (experimenteel). Start de opname en lees 6 seconden hardop in een stille ruimte. Test voor gebruik. **Stem opnemen** → **Microfoon testen** → **Alleen mijn stem**. Het profiel blijft op deze computer. Het filter belast de processor, geeft vertraging en kan andere stemmen doorlaten. `BepInEx/SaltyVoicePrivate/` · **Profiel verwijderen**.

- **Thunderstore** · `speaker-v1.bin` · Neem na de overstap van 0.9.x een nieuw stemvoorbeeld op. Het filter kan stemmen van mensen die tegelijk praten niet scheiden.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Alleen mijn stem** → **Ruisonderdrukking** · **Strengheid van controle**: 60%

**F8 → Tekstgrootte** · − / + · 90–120%

**Drempel kalibreren** · Voor stemactivering start u de kalibratie en blijft u 2,5 seconden stil. Pas indien nodig de drempelwaarde en de vertraging na spraak aan.

## Geluid en spelers

Als jullie allebei versie 0.9.6 of hoger gebruiken, kun je tot je weer tot leven komt praten met spelers in de buurt van je graf. Een open microfoon blijft actief. Druk op F9 om hem te dempen.

Het kortste van de twee stembereiken is van toepassing. Stemmen vervagen met de afstand. Draai de camera om de luisterrichting te veranderen. Muren, water en kamers beïnvloeden het geluid.

**Geluid → Tests → Stereotest met microfoon** · Gebruik een stereohoofdtelefoon. Spreek tijdens de stereotest voortdurend. De richting verandert elke twee seconden.

**Geluid / Spelers** · Verhoog het binnenkomende volume tot 300% of pas elke speler afzonderlijk aan tot 200%. Als het geluid wegvalt, probeer dan de buffer te vergroten van 30 naar 50 milliseconden.

Sluit je aan bij dezelfde wereld, ga een paar meter uit elkaar staan en wacht tot Steam verbinding maakt. Spreek om de beurt. Als u het menu opent, in de chat typt of naar een ander venster schakelt, stopt de verzending.

## Bellen en privacy

**Oproep aan de hele wereld** · Houd de beltoets ingedrukt om maximaal 10 seconden met alle aangesloten mod-gebruikers te spreken. Laat los om te stoppen. Wacht 60 seconden vanaf het begin van het gesprek voordat u nogmaals op drukt.

Oproepen delen uw geschatte coördinaten in stappen van 8 meter, zelfs als uw positie op de kaart verborgen is. Normale spraakpakketten bevatten geen coördinaten. Als u de microfoon dempt, worden ook oproepen geblokkeerd.

Stem wordt rechtstreeks tussen spelers verzonden via Steam. Lokale diagnostiek registreert timings, niveaus en afstanden zonder audio op te nemen. Houd uw configuratie privé omdat deze Steam-ID's bevat. Om logboekregistratie uit te schakelen, stelt u het volgende in:

```ini
[Diagnostics]
Enabled = false
```

## Dedicated server (optioneel, experimenteel)

Installeer hetzelfde pakket met BepInEx op de server om gemeenschappelijke regels in te stellen. Start de server een keer, stop hem, bewerk het configuratiebestand en start hem opnieuw op. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` stelt een bovengrens van 3 tot 240 m in voor gewone spraak. `AllowShout = false` schakelt het verzenden en ontvangen van wereldwijde oproepen uit op compatibele clients.

Compatibele clients passen deze regels toe zonder hun opgeslagen instellingen te wijzigen. Oudere of gewijzigde clients kunnen ze negeren. Serverregels zijn alleen getest met gesimuleerde verbindingen.

## Configuratie en probleemoplossing

Sluit het spel af voordat je dit bestand bewerkt. De volgende waarden zijn de standaardwaarden voor nieuwe profielen. `BepInEx/config/salty.proximitychat.cfg`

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

Standaard neemt het volume door afstand niet af binnen 3 m. Het kleinste bereik van beide spelers en de serverlimiet geldt. Op die grens is de stem niet meer te horen.

De microfoonversterking is standaard 400%. Automatische nivellering werkt vóór het coderen en is ook van toepassing op oproepen. De meter en kalibratie gebruiken het niveau vóór de automatische correctie.

De audiobuffer is instelbaar van 10 tot 80 ms in stappen van 10 ms. De nieuwe waarde geldt voor nieuwe spraakbronnen. Een bron voor gewone spraak verdwijnt na één seconde zonder pakketten.

Steen dempt stemmen sterker dan hout. Verlaag de demping door muren om stemmen beter te verstaan. Bij 0% worden obstakels niet gecontroleerd. Een massieve barrière verbergt het pictogram boven de speler die praat.

Reflecties zijn het sterkst binnenshuis en ondergronds. Door reflecties op nul te zetten, wordt de afzonderlijke echo voor oproepen niet uitgeschakeld. Onder water worden hoge frequenties gedempt.

Afstand wordt gemeten vanaf je karakter. Als beide kanten hetzelfde klinken in de stereotest, controleer dan of mono-audio is ingeschakeld in uw systeem of headset.

## Lokale diagnostiek

Test met twee spelers die dezelfde mod-versie gebruiken. Wacht tien seconden, spreek rustig en normaal en vergelijk dan een open deur met een gesloten deur op dezelfde afstand. Noteer het tijdstip van eventuele onderbrekingen.

Sluit het spel normaal af en sla de volledige sessiemap op elke computer op. De laatste vijf sessies worden bewaard. Zoek naar de samenvattings- en gebeurtenisbestanden in deze map: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Als de map ontbreekt, controleer dan het volgende logboek op laadfouten. Dit logbestand kan persoonlijke gegevens bevatten. `BepInEx/LogOutput.log`

Om twee sessies uit dezelfde test te vergelijken, voert u deze opdracht uit in de bronmap met Python 3.9 of hoger. Vervang de laatste twee argumenten door de sessiemappen.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakketnummers worden elke 65536 frames herhaald. Hiaten kunnen worden veroorzaakt door filtering of veranderingen in de afstand. Steam rapporteert de heen- en terugreistijd. De metingen eindigen bij de Unity-mixer en kunnen de exacte vertraging van microfoon naar hoofdtelefoon niet bepalen.

## Bouwen vanuit de broncode

Installeer op Linux de volgende hulpprogramma's en gebruik de onderstaande opdrachten. Stel de twee omgevingsvariabelen in als uw game en profiel verschillende paden gebruiken. Bij de tests wordt gebruik gemaakt van gesimuleerde gegevens.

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

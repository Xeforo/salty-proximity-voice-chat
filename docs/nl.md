# SaltyProximityVoiceChat · Nederlands

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installatie

Installeer de mod op de computer van elke speler. Gebruik de Steam-versie van Valheim met crossplay uitgeschakeld. Spelers zonder de mod kunnen meedoen, maar kunnen geen voicechat gebruiken.

Sluit het spel. Installeer BepInExPack Valheim en deze mod met r2modman. Voor handmatige installatie pak je het volgende archief uit in je game- of profielmap: `SaltyProximityVoiceChat.zip`

Verwijder bij het upgraden eerst de oude plug-in. Bewaar uw configuratiebestand: `BepInEx/config/salty.proximitychat.cfg`

**De interface volgt de speltaal. De microfoon is standaard geopend. Alle geluiden, inclusief achtergrondgeluiden, worden automatisch naar luisteraars in de buurt binnen een straal van 60 meter gestuurd.**

## Standaardsleutels

- **F8** — Steminstellingen
- **F9** — Microfoon dempen
- **F10** — Demp andere spelers
- **V** — Praat
- **B** — Roep alle spelers op (maximaal 10 seconden ingedrukt houden)

Druk op de huidige toets op het tabblad Bediening en druk vervolgens op een nieuwe toets om de binding te wijzigen. Sla uw wijzigingen op met de knop rechtsonder.

## Microfoonmodi

- **Ingedrukt houden** — Houd de toets ingedrukt terwijl u spreekt.
- **Schakel** — Druk één keer om te praten en nogmaals om te stoppen.
- **Stemactivering** — Als spelers in de buurt zijn, worden alleen geluiden boven de drempel verzonden.
- **Altijd aan** — Alle audio wordt verzonden terwijl luisteraars in de buurt zijn.

Kies uw invoerapparaat met de pijlen. Test uw microfoon met een hoofdtelefoon en pas de versterking aan. De test maakt gebruik van uw microfoon, zelfs als deze is gedempt, maar het geluid blijft op uw computer staan.

Automatische volumeaanpassing stimuleert zachte spraak en beperkt pieken. Verlaag de versterking als het achtergrondgeluid te luid is.

**Stel de drempel in met behulp van kamergeluid** · Voor stemactivering start u de kalibratie en blijft u 2,5 seconden stil. Pas indien nodig de drempelwaarde en de vertraging na spraak aan.

## Geluid en spelers

Het kortste van de twee stembereiken is van toepassing. Stemmen vervagen met de afstand. Draai de camera om de luisterrichting te veranderen. Muren, water en kamers beïnvloeden het geluid.

**Stereotest met microfoon** · Gebruik een stereohoofdtelefoon. Spreek tijdens de stereotest voortdurend. De richting verandert elke twee seconden.

Verhoog het binnenkomende volume tot 300% of pas elke speler afzonderlijk aan tot 200%. Als het geluid wegvalt, probeer dan de buffer te vergroten van 30 naar 50 milliseconden.

Sluit je aan bij dezelfde wereld, ga een paar meter uit elkaar staan ​​en wacht tot Steam verbinding maakt. Spreek om de beurt. Als u het menu opent, in de chat typt of naar een ander venster schakelt, stopt de verzending.

## Bellen en privacy

Houd de beltoets ingedrukt om maximaal 10 seconden met alle aangesloten mod-gebruikers te spreken. Laat los om te stoppen. Wacht 60 seconden vanaf het begin van het gesprek voordat u nogmaals op drukt.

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
MaxRadius = 60
AllowShout = true
```

De server kan het bereik beperken tot 3 en 60 meter. Met de volgende instelling worden oproepen voor iedereen uitgeschakeld: `AllowShout = false`

Compatibele clients passen deze regels toe zonder hun opgeslagen instellingen te wijzigen. Oudere of gewijzigde clients kunnen ze negeren. Serverregels zijn alleen getest met gesimuleerde verbindingen.

## Configuratie en probleemoplossing

Sluit het spel af voordat je dit bestand bewerkt. De volgende waarden zijn de standaardwaarden voor nieuwe profielen. `BepInEx/config/salty.proximitychat.cfg`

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

De eerste drie meter staan ​​op vol volume. Het kortere bereik gekozen door de speler of de serveerder is van toepassing. Op die afstand vervaagt het geluid tot stilte.

De microfoonversterking is standaard 400%. Automatische nivellering werkt vóór het coderen en is ook van toepassing op oproepen. De meter en kalibratie gebruiken het niveau vóór de automatische correctie.

De geluidsbuffer is in stappen van 10 in te stellen van 10 tot 80 milliseconden. Wijzigingen worden van kracht zodra na een pauze van meer dan één seconde de volgende audiobron start.

Steen blokkeert meer geluid dan hout. Verminder muurdemping om stemmen duidelijker te horen. Bij nul is de obstakeldetectie uitgeschakeld. Een stevige barrière verbergt de markering boven de luidspreker.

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

## Bouwen vanuit de bron

Installeer op Linux de volgende hulpprogramma's en gebruik de onderstaande opdrachten. Stel de twee omgevingsvariabelen in als uw game en profiel verschillende paden gebruiken. Bij de tests wordt gebruik gemaakt van gesimuleerde gegevens.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

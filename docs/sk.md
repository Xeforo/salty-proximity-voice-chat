# SaltyProximityVoiceChat · Slovenčina

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Inštalácia

Nainštalujte mod na počítač každého hráča. Použite Steam verziu Valheim s vypnutým crossplayom. Hráči bez modu sa môžu pripojiť, ale nemôžu používať hlasový chat.

Zatvorte hru. Nainštalujte BepInExPack Valheim a tento mod pomocou r2modman. Ak chcete vykonať manuálnu inštaláciu, rozbaľte nasledujúci archív do priečinka hry alebo profilu: `SaltyProximityVoiceChat.zip`

Pri inovácii najskôr odstráňte starý doplnok. Ponechajte si konfiguračný súbor: `BepInEx/config/salty.proximitychat.cfg`

**Rozhranie sa riadi jazykom hry. Mikrofón je štandardne otvorený. Všetky zvuky, vrátane hluku na pozadí, sa automaticky odosielajú poslucháčom v okolí do 60 metrov.**

## Predvolené klávesy

- **F8** — Nastavenia hlasu
- **F9** — Stlmiť mikrofón
- **F10** — Stlmiť ostatných hráčov
- **V** — Hovorte
- **B** — Zavolajte všetkým hráčom (podržte až 10 sekúnd)

Stlačte aktuálny kláves na karte ovládacích prvkov a potom stlačením nového klávesu zmeňte väzbu. Uložte zmeny pomocou tlačidla vpravo dole.

## Režimy mikrofónu

- **Podržať** — Počas hovorenia podržte kláves.
- **Prepnúť** — Jedným stlačením hovoríte a ďalším stlačením zastavíte.
- **Hlasová aktivácia** — Keď sú hráči nablízku, odosielajú sa iba zvuky nad prahovou hodnotou.
- **Vždy zapnuté** — Všetok zvuk sa odosiela, keď sú poslucháči nablízku.

Pomocou šípok vyberte svoje vstupné zariadenie. Otestujte svoj mikrofón so slúchadlami a upravte zisk. Test používa váš mikrofón, aj keď je stlmený, ale zvuk zostáva na vašom počítači.

Automatické nastavenie hlasitosti zosilňuje tichú reč a obmedzuje špičky. Znížte zisk, ak je šum pozadia príliš hlasný.

**Nastavte prah pomocou hluku v miestnosti** · Ak chcete aktivovať hlas, spustite kalibráciu a zostaňte ticho na 2,5 sekundy. V prípade potreby upravte prah a oneskorenie po prejave.

## Zvuk a prehrávače

Platí kratší z dvoch hlasových rozsahov. Hlasy slabnú s diaľkou. Otočením fotoaparátu zmeníte smer počúvania. Steny, voda a miestnosti ovplyvňujú zvuk.

**Stereo test s mikrofónom** · Používajte stereo slúchadlá. Počas stereo testu hovorte nepretržite. Smer sa mení každé dve sekundy.

Zvýšte prichádzajúcu hlasitosť až o 300 % alebo upravte každého hráča samostatne až o 200 %. Ak sa zvuk preruší, skúste zvýšiť vyrovnávaciu pamäť z 30 na 50 milisekúnd.

Pripojte sa k rovnakému svetu, postavte sa pár metrov od seba a počkajte, kým sa Steam pripojí. Striedajte sa v rozprávaní. Otvorenie menu, písanie chatu alebo prepnutie do iného okna zastaví prenos.

## Hovory a súkromie

Ak chcete hovoriť so všetkými pripojenými používateľmi modu, podržte tlačidlo hovoru až na 10 sekúnd. Uvoľnením zastavíte. Pred opätovným stlačením počkajte 60 sekúnd od začiatku hovoru.

Hovory zdieľajú vaše približné súradnice v krokoch po 8 metroch, aj keď je vaša poloha na mape skrytá. Normálne rečové pakety neobsahujú žiadne súradnice. Vypnutie mikrofónu blokuje aj hovory.

Hlas sa posiela priamo medzi hráčmi cez Steam. Lokálna diagnostika zaznamenáva časy, úrovne a vzdialenosti bez nahrávania zvuku. Udržujte svoju konfiguráciu súkromnú, pretože obsahuje identifikátory Steam. Ak chcete zakázať protokolovanie, nastavte:

```ini
[Diagnostics]
Enabled = false
```

## Dedikovaný server (voliteľný, experimentálny)

Nainštalujte rovnaký balík s BepInEx na server a nastavte spoločné pravidlá. Spustite server raz, zastavte ho, upravte konfiguračný súbor a reštartujte ho. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Server môže obmedziť dosah na 3 až 60 metrov. Nasledujúce nastavenie zakáže hovory pre všetkých: `AllowShout = false`

Kompatibilní klienti uplatňujú tieto pravidlá bez zmeny svojich uložených nastavení. Starší alebo upravení klienti ich môžu ignorovať. Pravidlá servera boli testované iba so simulovanými pripojeniami.

## Konfigurácia a riešenie problémov

Pred úpravou tohto súboru ukončite hru. Nasledujúce hodnoty sú predvolené hodnoty pre nové profily. `BepInEx/config/salty.proximitychat.cfg`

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

Prvé tri metre sú v plnej hlasitosti. Platí kratší rozsah zvolený hráčom alebo serverom. Zvuk sa v tej diaľke stráca do ticha.

Zosilnenie mikrofónu je predvolene 400 %. Automatické vyrovnávanie funguje pred kódovaním a vzťahuje sa aj na hovory. Merač a kalibrácia používajú úroveň pred automatickou korekciou.

Zvukovú vyrovnávaciu pamäť je možné nastaviť od 10 do 80 milisekúnd v krokoch po 10. Zmeny sa prejavia, keď sa po prestávke dlhšej ako jedna sekunda spustí ďalší zdroj zvuku.

Kameň blokuje viac zvuku ako drevo. Znížte tlmenie steny, aby ste počuli hlasy jasnejšie. Pri nule je detekcia prekážok vypnutá. Pevná bariéra ukrýva fixku nad reproduktorom.

Odrazy sú najsilnejšie v interiéri a pod zemou. Nastavenie odrazov na nulu nevypne samostatnú ozvenu pre hovory. Pod vodou sú vysoké frekvencie tlmené.

Vzdialenosť sa meria od vašej postavy. Ak obe strany znejú pri stereo teste rovnako, skontrolujte, či je vo vašom systéme alebo náhlavnej súprave povolený mono zvuk.

## Lokálna diagnostika

Otestujte s dvoma hráčmi pomocou rovnakej verzie modu. Počkajte desať sekúnd, hovorte potichu a normálne, potom porovnajte otvorené dvere a zatvorené dvere v rovnakej vzdialenosti. Zaznamenajte si čas akýchkoľvek prerušení.

Ukončite hru normálne a uložte celý priečinok relácie z každého počítača. Posledných päť relácií sa ponechá. Vyhľadajte súhrnné súbory a súbory udalostí v tomto priečinku: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ak priečinok chýba, skontrolujte nasledujúci protokol, či neobsahuje chyby pri načítaní. Tento denník môže obsahovať osobné údaje. `BepInEx/LogOutput.log`

Ak chcete porovnať dve relácie z rovnakého testu, spustite tento príkaz v zdrojovom adresári s Pythonom 3.9 alebo novším. Nahraďte posledné dva argumenty priečinkami relácie.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Čísla paketov sa opakujú každých 65 536 snímok. Medzery môžu byť spôsobené filtrovaním alebo zmenami vzdialenosti. Steam hlási čas spiatočnej cesty. Merania končia na mixéri Unity a nedokážu určiť presné oneskorenie medzi mikrofónom a slúchadlami.

## Budovanie od zdroja

V systéme Linux nainštalujte nasledujúce nástroje a použite nižšie uvedené príkazy. Nastavte dve premenné prostredia, ak vaša hra a profil používajú rôzne cesty. Testy využívajú simulované dáta.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

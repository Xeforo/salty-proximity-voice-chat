# SaltyProximityVoiceChat · Slovenčina

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Inštalácia

Nainštalujte mod na počítač každého hráča. Použite Steam verziu Valheim s vypnutým crossplayom. Hráči bez modu sa môžu pripojiť, ale nemôžu používať hlasový chat.

Zatvorte hru. V r2modmane nainštalujte BepInExPack Valheim a mod. Miestny balík `*-Thunderstore.zip` importujte cez **Settings → Import local mod** a hru spustite cez **Start modded**. Pri ručnej inštalácii najprv nainštalujte BepInEx a potom rozbaľte `SaltyProximityVoiceChat.zip` do priečinka hry alebo koreňa profilu.

Pri inovácii najskôr odstráňte starý doplnok. Ponechajte si konfiguračný súbor: `BepInEx/config/salty.proximitychat.cfg`

**Rozhranie sa riadi jazykom hry. Mikrofón je štandardne otvorený. Všetky zvuky, vrátane hluku na pozadí, sa automaticky odosielajú poslucháčom v okolí do 120 metrov.**

## Predvolené klávesy

- **F8** — Nastavenia hlasu
- **F9** — Stlmiť mikrofón
- **F10** — Stlmiť ostatných hráčov
- **V** — Hovorte
- **B** — Volanie do celého sveta · Pri volaní držte kláves až 10 sekúnd.

Vo svete hry stlačte F8. V časti „Ovládanie → Klávesy“ kliknite na aktuálnu klávesu a stlačte novú. Vyberte „Uložiť a zavrieť“.

## Režimy mikrofónu

- **Podržať** — Počas hovorenia podržte kláves.
- **Prepnúť** — Jedným stlačením hovoríte a ďalším stlačením zastavíte.
- **Hlasová aktivácia** — Ak sú nablízku poslucháči, vysielanie sa spustí, keď zvuk dosiahne prah.
- **Vždy zapnuté** — Všetok zvuk sa odosiela, keď sú poslucháči nablízku.

**Mikrofón → Vstup / Skúšky** · Pomocou šípok vyberte svoje vstupné zariadenie. Otestujte svoj mikrofón so slúchadlami a upravte zisk. Test používa váš mikrofón, aj keď je stlmený, ale zvuk zostáva na vašom počítači.

Automatické nastavenie hlasitosti zosilňuje tichú reč a obmedzuje špičky. Znížte zisk, ak je šum pozadia príliš hlasný.

**F8 → Mikrofón → Potlačenie šumu** · Tlmí stály hluk v pozadí, napríklad hučanie ventilátora. Predvolená hodnota: 60 %. Nastavením na 0 % filter vypnete.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Špeciálne** · Izolácia hlasu (experimentálna). Spustite záznam a čítajte nahlas 6 sekúnd v tichej miestnosti. Pred zapnutím vyskúšajte. **Nahrať vzorku** → **Vyskúšať mikrofón** → **Iba môj hlas**. Profil zostáva v tomto počítači. Filter zaťažuje procesor, zvyšuje oneskorenie a môže prepustiť cudzie hlasy. `BepInEx/SaltyVoicePrivate/` · **Odstrániť profil**.

- **Thunderstore** · `speaker-v1.bin` · Po prechode z verzie 0.9.x nahrajte novú vzorku. Filter nedokáže oddeliť hlasy ľudí, ktorí hovoria súčasne.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Iba môj hlas** → **Potlačenie šumu** · **Prísnosť overenia**: 60%

**F8 → Veľkosť textu** · − / + · 90–120%

**Kalibrovať prah** · Ak chcete aktivovať hlas, spustite kalibráciu a zostaňte ticho na 2,5 sekundy. V prípade potreby upravte prah a dobeh po dohovorení.

## Zvuk a hráči

Ak máte obaja verziu 0.9.6 alebo novšiu, až do oživenia sa môžete rozprávať s hráčmi pri svojom hrobe. Otvorený mikrofón zostáva aktívny. Stlmíte ho klávesom F9.

Platí kratší z dvoch hlasových rozsahov. Hlasy slabnú s diaľkou. Otočením kamery zmeníte smer počúvania. Steny, voda a miestnosti ovplyvňujú zvuk.

**Zvuk → Skúšky → Stereo test s mikrofónom** · Používajte stereo slúchadlá. Počas stereo testu hovorte nepretržite. Smer sa mení každé dve sekundy.

**Zvuk / Hráči** · Zvýšte prichádzajúcu hlasitosť až o 300 % alebo upravte každého hráča samostatne až o 200 %. Ak sa zvuk preruší, skúste zvýšiť vyrovnávaciu pamäť z 30 na 50 milisekúnd.

Pripojte sa k rovnakému svetu, postavte sa pár metrov od seba a počkajte, kým sa Steam pripojí. Striedajte sa v rozprávaní. Otvorenie menu, písanie chatu alebo prepnutie do iného okna zastaví prenos.

## Hovory a súkromie

**Volanie do celého sveta** · Ak chcete hovoriť so všetkými pripojenými používateľmi modu, podržte tlačidlo hovoru až na 10 sekúnd. Uvoľnením zastavíte. Pred opätovným stlačením počkajte 60 sekúnd od začiatku hovoru.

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
MaxRadius = 240
AllowShout = true
```

`MaxRadius` nastavuje horný limit 3 až 240 m pre bežný hovor. `AllowShout = false` vypína vysielanie aj príjem volaní do celého sveta na kompatibilných klientoch.

Kompatibilní klienti uplatňujú tieto pravidlá bez zmeny svojich uložených nastavení. Starší alebo upravení klienti ich môžu ignorovať. Pravidlá servera boli testované iba so simulovanými pripojeniami.

## Konfigurácia a riešenie problémov

Pred úpravou tohto súboru ukončite hru. Nasledujúce hodnoty sú predvolené hodnoty pre nové profily. `BepInEx/config/salty.proximitychat.cfg`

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

Predvolene sa hlas v prvých 3 m vzdialenosťou netlmí. Platí najmenší dosah z nastavení oboch hráčov a limitu servera. Na tejto hranici hlas úplne stíchne.

Zosilnenie mikrofónu je predvolene 400 %. Automatické vyrovnávanie funguje pred kódovaním a vzťahuje sa aj na hovory. Merač a kalibrácia používajú úroveň pred automatickou korekciou.

Zvukový buffer možno nastaviť od 10 do 80 ms v krokoch po 10 ms. Nová hodnota sa použije na nové zdroje hlasu. Zdroj bežného hovoru zanikne po sekunde bez paketov.

Kameň tlmí hlas viac než drevo. Pre lepšiu zrozumiteľnosť znížte tlmenie stenami. Pri 0 % sa prekážky nekontrolujú. Pevná prekážka skryje značku nad hovoriacim hráčom.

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

Čísla paketov sa opakujú každých 65 536 snímok. Medzery môžu byť spôsobené filtrovaním alebo zmenami vzdialenosti. Steam hlási čas spiatočnej cesty. Merania končia na mixéri Unity a nedokážu určiť presné oneskorenie medzi mikrofónom a slúchadlami.

## Kompilácia zo zdrojového kódu

V systéme Linux nainštalujte nasledujúce nástroje a použite nižšie uvedené príkazy. Nastavte dve premenné prostredia, ak vaša hra a profil používajú rôzne cesty. Testy využívajú simulované dáta.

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

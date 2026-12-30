# SaltyProximityVoiceChat · Čeština

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalace

Nainstalujte mod na počítač každého hráče. Použijte Steam verzi Valheimu s vypnutým crossplayem. Hráči bez modu se mohou připojit, ale nemohou používat hlasový chat.

Zavřete hru. V r2modmanu nainstalujte BepInExPack Valheim a mod. Místní balíček `*-Thunderstore.zip` importujte přes **Settings → Import local mod**. Hru spusťte přes **Start modded**. Při ruční instalaci nejprve nainstalujte BepInEx a pak rozbalte `SaltyProximityVoiceChat.zip` do složky hry nebo kořene profilu.

Při upgradu nejprve odstraňte starý plugin. Ponechte si konfigurační soubor: `BepInEx/config/salty.proximitychat.cfg`

**Rozhraní se řídí jazykem hry. Mikrofon je ve výchozím nastavení otevřený. Všechny zvuky, včetně hluku na pozadí, jsou automaticky odesílány posluchačům v okolí do 120 metrů.**

## Výchozí klávesy

- **F8** — Nastavení hlasu
- **F9** — Ztlumit mikrofon
- **F10** — Ztlumit ostatní hráče
- **V** — Mluvit / přepnout
- **B** — Volání do celého světa · Pro volání držte klávesu až 10 sekund.

Ve světě stiskněte F8. V části „Ovládání → Klávesy“ klikněte na aktuální přiřazení a stiskněte novou klávesu. Zvolte „Uložit a zavřít“.

## Režimy mikrofonu

- **Podržet** — Při mluvení podržte klávesu.
- **Přepnout** — Stiskněte jednou pro hovor a znovu pro zastavení.
- **Hlasová aktivace** — Vysílání začne při dosažení prahu, pokud jsou poblíž posluchači.
- **Vždy zapnuto** — Veškerý zvuk se odesílá, když jsou posluchači poblíž.

**Mikrofon → Vstup / Zkoušky** · Vyberte své vstupní zařízení pomocí šipek. Otestujte svůj mikrofon se sluchátky a upravte zesílení. Test používá váš mikrofon, i když je ztlumený, ale zvuk zůstává na vašem počítači.

Automatické nastavení hlasitosti zesiluje tichou řeč a omezuje špičky. Pokud je šum pozadí příliš hlasitý, snižte zesílení.

**F8 → Mikrofon → Potlačení šumu** · Tlumí stálý hluk na pozadí, například hučení ventilátoru. Výchozí hodnota: 60 %. Nastavením na 0 % filtr vypnete.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Speciální** · Izolace hlasu (experimentální). Spusťte nahrávání a čtěte nahlas 6 sekund v tiché místnosti. Před zapnutím vyzkoušejte. **Nahrát vzorek** → **Vyzkoušet mikrofon** → **Pouze můj hlas**. Profil zůstává v tomto počítači. Filtr zatěžuje procesor, přidává zpoždění a může propustit cizí hlasy. `BepInEx/SaltyVoicePrivate/` · **Smazat profil**.

- **Thunderstore** · `speaker-v1.bin` · Po přechodu z verze 0.9.x nahrajte nový vzorek. Filtr nedokáže oddělit hlasy, které znějí současně.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Pouze můj hlas** → **Potlačení šumu** · **Přísnost ověření**: 60%

**F8 → Velikost textu** · − / + · 90–120%

**Kalibrovat práh** · Pro aktivaci hlasem spusťte kalibraci a zůstaňte po dobu 2,5 sekundy zticha. V případě potřeby upravte práh a zpoždění po promluvě.

## Zvuk a hráči

Pokud máte oba verzi 0.9.6 nebo novější, můžete až do znovuzrození mluvit s hráči poblíž svého hrobu. Otevřený mikrofon zůstává aktivní. Ztlumíte ho klávesou F9.

Platí kratší z obou hlasových rozsahů. Hlasy s odstupem slábnou. Otočením kamery změňte směr poslechu. Stěny, voda a místnosti ovlivňují zvuk.

**Zvuk → Zkoušky → Stereo test s mikrofonem** · Používejte stereo sluchátka. Během testu sterea mluvte nepřetržitě. Směr se mění každé dvě sekundy.

**Zvuk / Hráči** · Zvyšte příchozí hlasitost až o 300 % nebo upravte každého hráče zvlášť až o 200 %. Pokud se zvuk rozpadne, zkuste zvýšit vyrovnávací paměť z 30 na 50 milisekund.

Připojte se ke stejnému světu, postavte se pár metrů od sebe a počkejte, až se Steam připojí. Střídejte se v mluvení. Otevření nabídky, psaní v chatu nebo přepnutí do jiného okna zastaví přenos.

## Hovory a soukromí

**Volání do celého světa** · Chcete-li mluvit se všemi připojenými uživateli modu, podržte tlačítko volání po dobu až 10 sekund. Uvolněním zastavíte. Před dalším stisknutím počkejte 60 sekund od začátku hovoru.

Hovory sdílejí vaše přibližné souřadnice v krocích po 8 metrech, i když je vaše poloha skrytá na mapě. Normální řečové pakety neobsahují žádné souřadnice. Vypnutí mikrofonu také blokuje hovory.

Hlas je posílán přímo mezi hráči přes Steam. Místní diagnostika zaznamenává časování, úrovně a vzdálenosti bez nahrávání zvuku. Udržujte svou konfiguraci soukromou, protože obsahuje identifikátory Steam. Chcete-li zakázat protokolování, nastavte:

```ini
[Diagnostics]
Enabled = false
```

## Dedikovaný server (volitelný, experimentální)

Nainstalujte na server stejný balíček s BepInEx a nastavte společná pravidla. Spusťte server jednou, zastavte jej, upravte konfigurační soubor a restartujte jej. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` omezuje dosah běžného hovoru na 3–240 m. `AllowShout = false` zakáže odesílání i příjem volání do světa u kompatibilních klientů.

Kompatibilní klienti použijí tato pravidla, aniž by měnili svá uložená nastavení. Starší nebo upravení klienti je mohou ignorovat. Pravidla serveru byla testována pouze se simulovanými připojeními.

## Konfigurace a odstraňování problémů

Před úpravou tohoto souboru ukončete hru. Následující hodnoty jsou výchozí hodnoty pro nové profily. `BepInEx/config/salty.proximitychat.cfg`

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

Ve výchozím nastavení zvuk do 3 m neslábne. Platí nejmenší dosah z nastavení obou hráčů a limitu serveru. Na hranici dosahu hlas úplně ztichne.

Ve výchozím nastavení je zesílení mikrofonu 400 %. Automatické vyrovnávání funguje před kódováním a platí také pro hovory. Měřič a kalibrace používají úroveň před automatickou korekcí.

Zvukový buffer lze nastavit od 10 do 80 ms po 10 ms. Změna platí pro nově vytvořené zdroje hlasu; zdroj běžného hovoru zaniká po sekundě bez paketů.

Kámen tlumí hlas víc než dřevo. Pro lepší srozumitelnost snižte tlumení stěnami. Při 0 % se překážky nekontrolují. Pevná překážka skryje značku nad mluvícím hráčem.

Odrazy jsou nejsilnější uvnitř a pod zemí. Nastavení odrazů na nulu nedeaktivuje samostatnou ozvěnu pro hovory. Pod vodou jsou vysoké frekvence utlumeny.

Vzdálenost se měří od vaší postavy. Pokud obě strany znějí ve stereo testu stejně, zkontrolujte, zda je ve vašem systému nebo náhlavní soupravě povolen monofonní zvuk.

## Lokální diagnostika

Otestujte se dvěma hráči pomocí stejné verze modu. Počkejte deset sekund, mluvte tiše a normálně a poté porovnejte otevřené dveře a zavřené dveře ve stejné vzdálenosti. Poznamenejte si čas případných přerušení.

Normálně ukončete hru a uložte celou složku relace z každého počítače. Posledních pět relací je zachováno. Podívejte se na soubory shrnutí a událostí v této složce: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Pokud složka chybí, zkontrolujte následující protokol, zda neobsahuje chyby při načítání. Tento protokol může obsahovat osobní údaje. `BepInEx/LogOutput.log`

Chcete-li porovnat dvě relace ze stejného testu, spusťte tento příkaz ve zdrojovém adresáři s Pythonem 3.9 nebo novějším. Nahraďte poslední dva argumenty složkami relace.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Čísla paketů se opakují každých 65 536 snímků. Mezery mohou být způsobeny filtrováním nebo změnami vzdálenosti. Steam hlásí čas zpáteční cesty. Měření končí na mixu Unity a nelze určit přesné zpoždění mezi mikrofonem a sluchátky.

## Sestavení ze zdrojového kódu

V systému Linux nainstalujte následující nástroje a použijte níže uvedené příkazy. Nastavte dvě proměnné prostředí, pokud vaše hra a profil používají různé cesty. Testy využívají simulovaná data.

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

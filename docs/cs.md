# SaltyProximityVoiceChat · Čeština

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalace

Nainstalujte mod na počítač každého hráče. Použijte Steam verzi Valheimu s vypnutým crossplayem. Hráči bez modu se mohou připojit, ale nemohou používat hlasový chat.

Zavřete hru. Nainstalujte BepInExPack Valheim a tento mod pomocí r2modman. Pro ruční instalaci rozbalte následující archiv do složky hry nebo profilu: `SaltyProximityVoiceChat.zip`

Při upgradu nejprve odstraňte starý plugin. Ponechte si konfigurační soubor: `BepInEx/config/salty.proximitychat.cfg`

**Rozhraní se řídí jazykem hry. Mikrofon je ve výchozím nastavení otevřený. Všechny zvuky, včetně hluku na pozadí, jsou automaticky odesílány posluchačům v okolí do 60 metrů.**

## Výchozí klíče

- **F8** — Nastavení hlasu
- **F9** — Ztlumit mikrofon
- **F10** — Ztlumit ostatní hráče
- **V** — Mluvte
- **B** — Zavolejte všem hráčům (podržte až 10 sekund)

Stiskněte aktuální klávesu na kartě ovládacích prvků a poté stisknutím nové klávesy změňte vazbu. Uložte změny pomocí tlačítka vpravo dole.

## Režimy mikrofonu

- **Podržet** — Při mluvení podržte klávesu.
- **Přepnout** — Stiskněte jednou pro hovor a znovu pro zastavení.
- **Hlasová aktivace** — Když jsou hráči poblíž, vysílají se pouze zvuky nad prahem.
- **Vždy zapnuto** — Veškerý zvuk se odesílá, když jsou posluchači poblíž.

Vyberte své vstupní zařízení pomocí šipek. Otestujte svůj mikrofon se sluchátky a upravte zisk. Test používá váš mikrofon, i když je ztlumený, ale zvuk zůstává na vašem počítači.

Automatické nastavení hlasitosti zesiluje tichou řeč a omezuje špičky. Pokud je šum pozadí příliš hlasitý, snižte zisk.

**Nastavte práh pomocí hluku v místnosti** · Pro aktivaci hlasem spusťte kalibraci a zůstaňte po dobu 2,5 sekundy zticha. V případě potřeby upravte práh a zpoždění po promluvě.

## Zvuk a přehrávače

Platí kratší z obou hlasových rozsahů. Hlasy s odstupem slábnou. Otočením fotoaparátu změňte směr poslechu. Stěny, voda a místnosti ovlivňují zvuk.

**Stereo test s mikrofonem** · Používejte stereo sluchátka. Během testu sterea mluvte nepřetržitě. Směr se mění každé dvě sekundy.

Zvyšte příchozí hlasitost až o 300 % nebo upravte každého hráče zvlášť až o 200 %. Pokud se zvuk rozpadne, zkuste zvýšit vyrovnávací paměť z 30 na 50 milisekund.

Připojte se ke stejnému světu, postavte se pár metrů od sebe a počkejte, až se Steam připojí. Střídejte se v mluvení. Otevření nabídky, psaní v chatu nebo přepnutí do jiného okna zastaví přenos.

## Hovory a soukromí

Chcete-li mluvit se všemi připojenými uživateli modu, podržte tlačítko volání po dobu až 10 sekund. Uvolněním zastavíte. Před dalším stisknutím počkejte 60 sekund od začátku hovoru.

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
MaxRadius = 60
AllowShout = true
```

Server může omezit dosah na 3 až 60 metrů. Následující nastavení zakáže hovory pro všechny: `AllowShout = false`

Kompatibilní klienti použijí tato pravidla, aniž by měnili svá uložená nastavení. Starší nebo upravení klienti je mohou ignorovat. Pravidla serveru byla testována pouze se simulovanými připojeními.

## Konfigurace a odstraňování problémů

Před úpravou tohoto souboru ukončete hru. Následující hodnoty jsou výchozí hodnoty pro nové profily. `BepInEx/config/salty.proximitychat.cfg`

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

První tři metry jsou na plný objem. Platí kratší rozsah zvolený buď hráčem nebo serverem. Zvuk na tu vzdálenost utichne.

Ve výchozím nastavení je zesílení mikrofonu 400 %. Automatické vyrovnávání funguje před kódováním a platí také pro hovory. Měřič a kalibrace používají úroveň před automatickou korekcí.

Zvukovou vyrovnávací paměť lze nastavit od 10 do 80 milisekund v krocích po 10. Změny se projeví, když se další zdroj zvuku spustí po pauze delší než jedna sekunda.

Kámen blokuje více zvuku než dřevo. Snižte tlumení stěn, abyste slyšeli hlasy jasněji. Při nule je detekce překážek deaktivována. Pevná bariéra skrývá značku nad reproduktorem.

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

Čísla paketů se opakují každých 65 536 snímků. Mezery mohou být způsobeny filtrováním nebo změnami vzdálenosti. Steam hlásí čas zpáteční cesty. Měření končí na mixu Unity a nelze určit přesné zpoždění mezi mikrofonem a sluchátky.

## Stavba ze zdroje

V systému Linux nainstalujte následující nástroje a použijte níže uvedené příkazy. Nastavte dvě proměnné prostředí, pokud vaše hra a profil používají různé cesty. Testy využívají simulovaná data.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

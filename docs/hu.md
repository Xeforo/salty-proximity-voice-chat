# SaltyProximityVoiceChat · Magyar

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Telepítés

Telepítse a modot minden játékos számítógépére. Használd a Valheim Steam verzióját kikapcsolt keresztjáték mellett. A mod nélküli játékosok csatlakozhatnak, de nem használhatják a hangcsevegést.

Zárd be a játékot. Telepítse a BepInExPack Valheimet és ezt a modot az r2modman segítségével. Kézi telepítéshez bontsa ki a következő archívumot a játékba vagy a profilmappába: `SaltyProximityVoiceChat.zip`

Frissítéskor először távolítsa el a régi bővítményt. Tartsa meg konfigurációs fájlját: `BepInEx/config/salty.proximitychat.cfg`

**A felület a játék nyelvét követi. A mikrofon alapértelmezés szerint nyitva van. Minden hang, beleértve a háttérzajt is, automatikusan elküldésre kerül a közeli hallgatóknak 60 méteren belül.**

## Alapértelmezett billentyűk

- **F8** — Hangbeállítások
- **F9** — Mikrofon némítása
- **F10** — Más játékosok némítása
- **V** — Beszélj
- **B** — Hívja az összes játékost (tartsa lenyomva 10 másodpercig)

Nyomja meg az aktuális gombot a vezérlők lapon, majd egy új billentyűt a kötés módosításához. Mentse el a változtatásokat a jobb alsó sarokban található gombbal.

## Mikrofon módok

- **Nyomva tartás** — Beszéd közben tartsa lenyomva a gombot.
- **Váltás** — Nyomja meg egyszer a beszélgetéshez és még egyszer a leállításhoz.
- **Hangaktiválás** — Ha a játékosok a közelben vannak, csak a küszöb feletti hangok kerülnek elküldésre.
- **Mindig bekapcsolva** — Az összes hangot akkor küldi el, amikor a hallgatók a közelben vannak.

Válassza ki a beviteli eszközt a nyilakkal. Tesztelje a mikrofont fejhallgatóval, és állítsa be az erősítést. A teszt némítva is használja a mikrofont, de a hang a számítógépen marad.

Az automatikus hangerő-beállítás növeli a halk beszédet és korlátozza a csúcsokat. Csökkentse az erősítést, ha a háttérzaj túl erős.

**Állítsa be a küszöböt a szobazaj segítségével** · Hangos aktiváláshoz indítsa el a kalibrálást, és maradjon csendben 2,5 másodpercig. Ha szükséges, állítsa be a küszöböt és a beszéd utáni késleltetést.

## Hang és lejátszók

A két hangtartomány közül a rövidebb érvényes. A hangok elhalkulnak a távolságtól. Fordítsa el a kamerát a hallgatási irány megváltoztatásához. A falak, a víz és a helyiségek befolyásolják a hangot.

**Sztereó teszt mikrofonnal** · Használjon sztereó fejhallgatót. A sztereó teszt alatt folyamatosan beszéljen. Az irány két másodpercenként változik.

Növelje a bejövő hangerőt 300%-ra, vagy állítsa be az egyes lejátszókat külön 200%-ig. Ha a hang megszakad, próbálja meg növelni a puffert 30-ról 50 ezredmásodpercre.

Csatlakozz ugyanahhoz a világhoz, állj néhány méterre egymástól, és várd meg, amíg a Steam csatlakozik. Felváltva beszéljen. A menü megnyitása, a chatbe való beírás vagy másik ablakra váltás leállítja az átvitelt.

## Hívások és magánélet

Tartsa lenyomva a hívás gombot, hogy akár 10 másodpercig beszélhessen az összes csatlakoztatott mod-felhasználóval. Engedje el a leállításhoz. Várjon 60 másodpercet a hívás kezdetétől, mielőtt újra megnyomja.

A hívások 8 méteres lépésekben osztják meg hozzávetőleges koordinátáit, még akkor is, ha pozíciója rejtve van a térképen. A normál beszédcsomagok nem tartalmaznak koordinátákat. A mikrofon elnémítása a hívásokat is blokkolja.

A hang közvetlenül a Steamen keresztül történik a játékosok között. A helyi diagnosztika hangfelvétel nélkül rögzíti az időzítéseket, szinteket és távolságokat. Tartsa titokban konfigurációját, mert Steam-azonosítókat tartalmaz. A naplózás letiltásához állítsa be:

```ini
[Diagnostics]
Enabled = false
```

## Dedikált szerver (opcionális, kísérleti)

Telepítse ugyanazt a csomagot a BepInEx-el a kiszolgálón a közös szabályok beállításához. Indítsa el egyszer a szervert, állítsa le, szerkessze a konfigurációs fájlt és indítsa újra. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

A szerver a hatótávolságot 3 és 60 méter közé tudja korlátozni. A következő beállítás mindenki számára letiltja a hívásokat: `AllowShout = false`

A kompatibilis ügyfelek a mentett beállítások módosítása nélkül alkalmazzák ezeket a szabályokat. A régebbi vagy módosított ügyfelek figyelmen kívül hagyhatják őket. A szerverszabályokat csak szimulált kapcsolatokkal tesztelték.

## Konfiguráció és hibaelhárítás

A fájl szerkesztése előtt lépjen ki a játékból. A következő értékek az új profilok alapértelmezett értékei. `BepInEx/config/salty.proximitychat.cfg`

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

Az első három méter teljes hangerőn van. A játékos vagy a szerver által választott rövidebb tartomány érvényes. A hang ekkora távolságban elnémul.

A mikrofon erősítése alapértelmezés szerint 400%. Az automatikus szintezés a kódolás előtt működik, és a hívásokra is vonatkozik. A mérő és a kalibrálás az automatikus korrekció előtti szintet használja.

A hangpuffer 10 és 80 milliszekundum között állítható be 10-es lépésekben. A változtatások akkor lépnek érvénybe, amikor a következő hangforrás egy másodpercnél hosszabb szünet után elindul.

A kő több hangot blokkol, mint a fa. Csökkentse a fal tompítását, hogy tisztábban hallja a hangokat. Nullánál az akadályérzékelés le van tiltva. Szilárd sorompó elrejti a jelzőt a hangszóró felett.

A tükröződések a legerősebbek bent és a föld alatt. A visszaverődések nullára állítása nem tiltja le a hívások külön visszhangját. Víz alatt a magas frekvenciák csillapodnak.

A távolságot a karakteredtől mérik. Ha mindkét oldal azonos hangzású a sztereó tesztben, ellenőrizze, hogy a monó hang engedélyezve van-e a rendszerben vagy a fejhallgatóban.

## Helyi diagnosztika

Tesztelj két játékossal, ugyanazt a mod verziót használva. Várjon tíz másodpercet, beszéljen halkan és normálisan, majd hasonlítson össze egy nyitott ajtót és egy zárt ajtót azonos távolságra. Jegyezze fel az esetleges megszakítások idejét.

Lépjen ki a játékból a szokásos módon, és mentse el a munkamenet teljes mappáját minden számítógépről. Az utolsó öt ülés megmarad. Keresse az összefoglaló és eseményfájlokat ebben a mappában: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ha a mappa hiányzik, ellenőrizze a következő naplót a betöltési hibákért. Ez a napló személyes adatokat tartalmazhat. `BepInEx/LogOutput.log`

Ha két munkamenetet szeretne összehasonlítani ugyanabból a tesztből, futtassa ezt a parancsot a forráskönyvtárban a Python 3.9 vagy újabb verziójával. Cserélje le az utolsó két argumentumot a session mappákra.

```sh
python3 analyze.py SESSION_A SESSION_B
```

A csomagszámok 65536 képkockánként ismétlődnek. A hézagokat szűrés vagy a távolság változása okozhatja. A Steam jelenti az oda-vissza út idejét. A mérések a Unity keverőnél érnek véget, és nem tudják meghatározni a pontos késleltetést a mikrofontól a fejhallgatóig.

## Építés a forrásból

Linux rendszeren telepítse a következő eszközöket, és használja az alábbi parancsokat. Állítsa be a két környezeti változót, ha a játék és a profil különböző útvonalakat használ. A tesztek szimulált adatokat használnak.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

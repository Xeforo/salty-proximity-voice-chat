# SaltyProximityVoiceChat · Magyar

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Telepítés

Telepítse a modot minden játékos számítógépére. Használd a Valheim Steam verzióját kikapcsolt keresztjáték mellett. A mod nélküli játékosok csatlakozhatnak, de nem használhatják a hangcsevegést.

Zárd be a játékot. Az r2modmanban telepítse a BepInExPack Valheim csomagot és a modot. A helyi `*-Thunderstore.zip` csomaghoz válassza a **Settings → Import local mod** lehetőséget, majd indítsa a játékot a **Start modded** gombbal. Kézi telepítésnél előbb telepítse a BepInExet, majd bontsa ki a `SaltyProximityVoiceChat.zip` fájlt a játék vagy a profil gyökérmappájába.

Frissítéskor először távolítsa el a régi bővítményt. Tartsa meg konfigurációs fájlját: `BepInEx/config/salty.proximitychat.cfg`

**A felület a játék nyelvét követi. A mikrofon alapértelmezés szerint nyitva van. Minden hang, beleértve a háttérzajt is, automatikusan elküldésre kerül a közeli hallgatóknak 120 méteren belül.**

## Alapértelmezett billentyűk

- **F8** — Hangbeállítások
- **F9** — Mikrofon némítása
- **F10** — Más játékosok némítása
- **V** — Beszélj
- **B** — Világhívás · A híváshoz tartsd lenyomva legfeljebb 10 másodpercig.

A játékvilágban nyomja meg az F8 billentyűt. A „Irányítás → Billentyűkiosztás” alatt kattintson a jelenlegi hozzárendelésre, majd nyomja meg az új billentyűt. Válassza a „Mentés és bezárás” gombot.

## Mikrofon módok

- **Nyomva tartás** — Beszéd közben tartsa lenyomva a gombot.
- **Váltás** — Nyomja meg egyszer a beszélgetéshez és még egyszer a leállításhoz.
- **Hangaktiválás** — Ha hallótávolságon belül vannak hallgatók, az adás a küszöb elérésekor indul.
- **Mindig bekapcsolva** — Az összes hangot akkor küldi el, amikor a hallgatók a közelben vannak.

**Mikrofon → Bemenet / Tesztek** · Válassza ki a beviteli eszközt a nyilakkal. Tesztelje a mikrofont fejhallgatóval, és állítsa be az erősítést. A teszt némítva is használja a mikrofont, de a hang a számítógépen marad.

Az automatikus hangerő-beállítás növeli a halk beszédet és korlátozza a csúcsokat. Csökkentse az erősítést, ha a háttérzaj túl erős.

**F8 → Mikrofon → Zajszűrés** · Csökkenti az állandó háttérzajt, például a ventilátor zúgását. Alapérték: 60%. A kikapcsoláshoz állítsd 0%-ra.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Speciális** · Hang elkülönítése (kísérleti). Indítsd el a felvételt, és olvass fel hangosan 6 másodpercig csendes helyen. Bekapcsolás előtt teszteld. **Hangminta felvétele** → **Mikrofon kipróbálása** → **Csak a saját hangom**. A profil ezen a gépen marad. A szűrő terheli a processzort, növeli a késést, és mások hangját is átengedheti. `BepInEx/SaltyVoicePrivate/` · **Profil törlése**.

- **Thunderstore** · `speaker-v1.bin` · A 0.9.x verzióról váltva rögzíts új hangmintát. A szűrő nem tudja szétválasztani az egyszerre beszélők hangját.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Csak a saját hangom** → **Zajszűrés** · **Ellenőrzés szigorúsága**: 60%

**F8 → Szövegméret** · − / + · 90–120%

**Küszöb kalibrálása** · Hangos aktiváláshoz indítsa el a kalibrálást, és maradjon csendben 2,5 másodpercig. Ha szükséges, állítsa be a küszöböt és a beszéd utáni késleltetést.

## Hang és játékosok

Ha mindketten a 0.9.6-os vagy újabb verziót használjátok, az újjáéledésig beszélgethetsz a sírod közelében lévő játékosokkal. A nyitott mikrofon aktív marad. Az F9 gombbal némíthatod el.

A két hangtartomány közül a rövidebb érvényes. A hangok elhalkulnak a távolságtól. Fordítsa el a kamerát a hallgatási irány megváltoztatásához. A falak, a víz és a helyiségek befolyásolják a hangot.

**Hang → Tesztek → Sztereó teszt mikrofonnal** · Használjon sztereó fejhallgatót. A sztereó teszt alatt folyamatosan beszéljen. Az irány két másodpercenként változik.

**Hang / Játékosok** · Növelje a bejövő hangerőt 300%-ra, vagy állítsa be az egyes lejátszókat külön 200%-ig. Ha a hang megszakad, próbálja meg növelni a puffert 30-ról 50 ezredmásodpercre.

Csatlakozz ugyanahhoz a világhoz, állj néhány méterre egymástól, és várd meg, amíg a Steam csatlakozik. Felváltva beszéljen. A menü megnyitása, a chatbe való beírás vagy másik ablakra váltás leállítja az átvitelt.

## Hívások és magánélet

**Világhívás** · Tartsa lenyomva a hívás gombot, hogy akár 10 másodpercig beszélhessen az összes csatlakoztatott mod-felhasználóval. Engedje el a leállításhoz. Várjon 60 másodpercet a hívás kezdetétől, mielőtt újra megnyomja.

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
MaxRadius = 240
AllowShout = true
```

A `MaxRadius` a normál beszéd hatótávjának felső határát adja meg 3–240 m között. Az `AllowShout = false` letiltja a világhívások küldését és fogadását a kompatibilis klienseken.

A kompatibilis ügyfelek a mentett beállítások módosítása nélkül alkalmazzák ezeket a szabályokat. A régebbi vagy módosított kliensek figyelmen kívül hagyhatják őket. A szerverszabályokat csak szimulált kapcsolatokkal tesztelték.

## Konfiguráció és hibaelhárítás

A fájl szerkesztése előtt lépjen ki a játékból. A következő értékek az új profilok alapértelmezett értékei. `BepInEx/config/salty.proximitychat.cfg`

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

Alapértelmezés szerint az első 3 méteren a távolság nem halkítja a hangot. A két játékos hatótávja és a szerverkorlát közül a legkisebb érvényes. Ezen a határon a hang elnémul.

A mikrofon erősítése alapértelmezés szerint 400%. Az automatikus szintezés a kódolás előtt működik, és a hívásokra is vonatkozik. A mérő és a kalibrálás az automatikus korrekció előtti szintet használja.

A hangpuffer 10 és 80 ms között, 10 ms-os lépésekben állítható. A változás az új hangforrásokra érvényes. A normál beszéd hangforrása egy másodpercnyi csomaghiány után megszűnik.

A kő jobban tompítja a beszédet, mint a fa. Az érthetőségért csökkentse a falak tompítását. 0%-nál a mod nem ellenőrzi az akadályokat. Egy tömör akadály eltakarja a beszélő játékos fölötti jelölőt.

A tükröződések a legerősebbek bent és a föld alatt. A visszaverődések nullára állítása nem tiltja le a hívások külön visszhangját. Víz alatt a magas frekvenciák csillapodnak.

A távolságot a karakteredtől mérik. Ha mindkét oldal azonos hangzású a sztereó tesztben, ellenőrizze, hogy a monó hang engedélyezve van-e a rendszerben vagy a fejhallgatóban.

## Helyi diagnosztika

Tesztelj két játékossal, ugyanazt a mod verziót használva. Várjon tíz másodpercet, beszéljen halkan és normálisan, majd hasonlítson össze egy nyitott ajtót és egy zárt ajtót azonos távolságra. Jegyezze fel az esetleges megszakítások idejét.

Lépjen ki a játékból a szokásos módon, és mentse el a munkamenet teljes mappáját minden számítógépről. Az utolsó öt munkamenet naplója marad meg. Keresse az összefoglaló és eseményfájlokat ebben a mappában: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ha a mappa hiányzik, ellenőrizze a következő naplót a betöltési hibákért. Ez a napló személyes adatokat tartalmazhat. `BepInEx/LogOutput.log`

Ha két munkamenetet szeretne összehasonlítani ugyanabból a tesztből, futtassa ezt a parancsot a forráskönyvtárban a Python 3.9 vagy újabb verziójával. Cserélje le az utolsó két argumentumot a session mappákra.

```sh
python3 analyze.py SESSION_A SESSION_B
```

A csomagszámok 65536 képkockánként ismétlődnek. A hézagokat szűrés vagy a távolság változása okozhatja. A Steam jelenti az oda-vissza út idejét. A mérések a Unity keverőnél érnek véget, és nem tudják meghatározni a pontos késleltetést a mikrofontól a fejhallgatóig.

## Fordítás forráskódból

Linux rendszeren telepítse a következő eszközöket, és használja az alábbi parancsokat. Állítsa be a két környezeti változót, ha a játék és a profil különböző útvonalakat használ. A tesztek szimulált adatokat használnak.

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

# SaltyProximityVoiceChat · Lietuvių

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Montavimas

Įdiekite modą kiekvieno žaidėjo kompiuteryje. Naudokite „Steam“ „Valheim“ versiją išjungę kryžminį žaidimą. Žaidėjai be modifikacijos gali prisijungti, bet negali naudotis balso pokalbiais.

Uždarykite žaidimą. Per r2modman įdiekite BepInExPack Valheim ir modą. Vietinį `*-Thunderstore.zip` įkelkite per **Settings → Import local mod** ir paleiskite žaidimą per **Start modded**. Diegdami rankiniu būdu, pirmiausia įdiekite BepInEx, tada išskleiskite `SaltyProximityVoiceChat.zip` žaidimo arba profilio pagrindiniame aplanke.

Atnaujindami pirmiausia pašalinkite seną papildinį. Išsaugokite konfigūracijos failą: `BepInEx/config/salty.proximitychat.cfg`

**Sąsaja atitinka žaidimo kalbą. Mikrofonas atidarytas pagal numatytuosius nustatymus. Visi garsai, įskaitant foninį triukšmą, automatiškai siunčiami netoliese esantiems klausytojams 120 metrų atstumu.**

## Numatytieji klavišai

- **F8** — Balso nustatymai
- **F9** — Nutildyti mikrofoną
- **F10** — Nutildyti kitus žaidėjus
- **V** — Kalbėtis
- **B** — Šauksmas visam pasauliui · Šaukdami laikykite klavišą iki 10 sekundžių.

Žaidimo pasaulyje paspauskite F8. Skiltyje „Valdymas → Klavišų priskyrimas“ spustelėkite esamą priskyrimą, tada paspauskite naują klavišą. Pasirinkite „Išsaugokite ir uždarykite“.

## Mikrofono režimai

- **Laikyti nuspaudus** — Kalbėdami laikykite klavišą.
- **Perjungti** — Paspauskite vieną kartą norėdami kalbėti ir dar kartą, kad sustabdytumėte.
- **Balso aktyvinimas** — Jei netoliese yra klausytojų, garsas pradedamas siųsti pasiekus slenkstį.
- **Visada įjungta** — Visas garsas siunčiamas, kol klausytojai yra netoliese.

**Mikrofonas → Įvestis / Bandymai** · Rodyklėmis pasirinkite įvesties įrenginį. Išbandykite savo mikrofoną su ausinėmis ir sureguliuokite stiprinimą. Bandymas naudoja jūsų mikrofoną, net kai jis nutildytas, tačiau garsas lieka jūsų kompiuteryje.

Automatinis garsumo reguliavimas sustiprina tylią kalbą ir apriboja garsumo šuolius. Sumažinkite stiprinimą, jei foninis triukšmas per stiprus.

**F8 → Mikrofonas → Triukšmo slopinimas** · Slopina nuolatinį foninį triukšmą, pvz., ventiliatoriaus ūžesį. Numatytoji vertė – 60 %. Norėdami išjungti, pasirinkite 0 %.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Specialūs** · Balso išskyrimas (bandomasis). Pradėk įrašymą ir tylioje patalpoje garsiai skaityk 6 sekundes. Prieš įjungdamas išbandyk. **Įrašyti pavyzdį** → **Išbandyti mikrofoną** → **Tik mano balsas**. Profilis lieka šiame kompiuteryje. Filtras apkrauna procesorių, didina delsą ir gali praleisti kitų žmonių balsus. `BepInEx/SaltyVoicePrivate/` · **Ištrinti profilį**.

- **Thunderstore** · `speaker-v1.bin` · Pereidamas iš 0.9.x versijos įrašyk naują balso pavyzdį. Filtras negali atskirti vienu metu kalbančių žmonių balsų.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Tik mano balsas** → **Triukšmo slopinimas** · **Patikros griežtumas**: 60%

**F8 → Teksto dydis** · − / + · 90–120%

**Kalibruoti slenkstį** · Norėdami suaktyvinti balsu, pradėkite kalibravimą ir tylėkite 2,5 sekundės. Jei reikia, pakoreguokite slenkstį ir delsą po kalbos.

## Garsas ir žaidėjai

Jei abu naudojate 0.9.6 ar naujesnę versiją, iki atgimimo galite kalbėtis su žaidėjais šalia savo kapo. Atviras mikrofonas lieka įjungtas. Paspauskite F9, kad jį nutildytumėte.

Taikomas trumpesnis iš dviejų balso diapazonų. Balsai gęsta nuo atstumo. Pasukite fotoaparatą, kad pakeistumėte klausymosi kryptį. Sienos, vanduo ir patalpos veikia garsą.

**Garsas → Bandymai → Stereo testas su mikrofonu** · Naudokite stereo ausines. Stereofono testo metu nepertraukiamai kalbėkite. Kryptis keičiasi kas dvi sekundes.

**Garsas / Žaidėjai** · Padidinkite kitų žaidėjų garsumą iki 300% arba sureguliuokite kiekvieno žaidėjo garsumą atskirai iki 200%. Jei garsas nutrūksta, pabandykite padidinti buferį nuo 30 iki 50 milisekundžių.

Prisijunkite prie to paties pasaulio, atsistokite kelių metrų atstumu vienas nuo kito ir palaukite, kol „Steam“ prisijungs. Kalbėkite pakaitomis. Atidarius meniu, įvedus tekstą pokalbyje arba perjungus į kitą langą, perdavimas sustabdomas.

## Skambučiai ir privatumas

**Šauksmas visam pasauliui** · Laikykite nuspaudę skambinimo klavišą, kad galėtumėte kalbėti su visais prisijungusiais modo naudotojais iki 10 sekundžių. Atleiskite, kad sustabdytumėte. Prieš paspausdami dar kartą, palaukite 60 sekundžių nuo skambučio pradžios.

Skambučiai bendrina jūsų apytiksles koordinates 8 metrų žingsniais, net jei jūsų padėtis žemėlapyje paslėpta. Įprastuose kalbos paketuose nėra koordinačių. Mikrofono nutildymas taip pat blokuoja skambučius.

Balsas siunčiamas tiesiai tarp žaidėjų per „Steam“. Vietinė diagnostika registruoja laiką, lygius ir atstumus neįrašydama garso. Laikykite savo konfigūraciją privačią, nes joje yra „Steam“ identifikatorių. Norėdami išjungti registravimą, nustatykite:

```ini
[Diagnostics]
Enabled = false
```

## Dedikuotas serveris (pasirinktinai, eksperimentinis)

Įdiekite tą patį paketą su BepInEx serveryje, kad nustatytumėte bendras taisykles. Vieną kartą paleiskite serverį, sustabdykite jį, redaguokite konfigūracijos failą ir paleiskite jį iš naujo. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` nustato didžiausią įprasto pokalbio atstumą nuo 3 iki 240 m. `AllowShout = false` išjungia pasaulio šauksmų siuntimą ir gavimą suderinamuose klientuose.

Suderinami klientai taiko šias taisykles nekeisdami išsaugotų nustatymų. Senesni arba modifikuoti klientai gali jų nepaisyti. Serverio taisyklės buvo išbandytos tik naudojant imituotus ryšius.

## Konfigūravimas ir trikčių šalinimas

Išeikite iš žaidimo prieš redaguodami šį failą. Šios vertės yra numatytosios naujų profilių reikšmės. `BepInEx/config/salty.proximitychat.cfg`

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

Pagal numatytuosius nustatymus iki 3 m atstumas balso neslopina. Taikomas mažiausias atstumas iš abiejų žaidėjų pasirinktų ir serverio ribos. Ties šia riba balsas nutyla.

Pagal numatytuosius nustatymus mikrofono stiprinimas yra 400%. Automatinis niveliavimas veikia prieš kodavimą ir taip pat taikomas skambučiams. Matuoklis ir kalibravimas naudoja lygį prieš automatinę korekciją.

Garso buferį galima nustatyti nuo 10 iki 80 ms, 10 ms žingsniu. Nauja reikšmė taikoma naujiems balso šaltiniams. Įprasto balso šaltinis pašalinamas po sekundės be paketų.

Akmuo balsą slopina labiau nei mediena. Sumažinkite slopinimą už sienų, jei sunku suprasti kalbą. Esant 0 %, kliūtys netikrinamos. Tvirta kliūtis paslepia žymeklį virš kalbančio žaidėjo.

Atspindžiai stipriausi viduje ir po žeme. Nustačius atspindžius į nulį, atskiras skambučių aidas neišjungiamas. Povandeniniai aukšti dažniai yra slopinami.

Atstumas matuojamas nuo jūsų charakterio. Jei atliekant stereofoninį testą abi pusės skamba vienodai, patikrinkite, ar jūsų sistemoje arba ausinėse įjungtas mono garsas.

## Vietinė diagnostika

Išbandykite su dviem žaidėjais naudodami tą pačią modifikacijos versiją. Palaukite dešimt sekundžių, kalbėkite tyliai ir normaliai, tada palyginkite atidarytas duris ir uždarytas duris tuo pačiu atstumu. Atkreipkite dėmesį į bet kokių pertraukų laiką.

Išeikite iš žaidimo įprastai ir išsaugokite visą seanso aplanką iš kiekvieno kompiuterio. Saugomi paskutiniai penki seansai. Suvestinių ir įvykių failų ieškokite šiame aplanke: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Jei aplanko nėra, patikrinkite šį žurnalą, ar nėra įkėlimo klaidų. Šiame žurnale gali būti asmens duomenų. `BepInEx/LogOutput.log`

Norėdami palyginti dvi seansus iš to paties testo, paleiskite šią komandą šaltinio kataloge naudodami Python 3.9 arba naujesnę versiją. Paskutinius du argumentus pakeiskite seanso aplankais.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Paketų numeriai kartojasi kas 65536 kadrus. Spragas gali sukelti filtravimas arba atstumo pokyčiai. Steam praneša kelionės pirmyn ir atgal laiką. Matavimai baigiasi Unity maišytuvu ir negali nustatyti tikslaus delsos nuo mikrofono iki ausinių.

## Kompiliavimas iš pirminio kodo

Linux sistemoje įdiekite šiuos įrankius ir naudokite toliau pateiktas komandas. Jei žaidime ir profilyje naudojami skirtingi keliai, nustatykite du aplinkos kintamuosius. Testuose naudojami imituoti duomenys.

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

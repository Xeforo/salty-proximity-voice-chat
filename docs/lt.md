# SaltyProximityVoiceChat · Lietuvių

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Montavimas

Įdiekite modą kiekvieno žaidėjo kompiuteryje. Naudokite „Steam“ „Valheim“ versiją išjungę kryžminį žaidimą. Žaidėjai be modifikacijos gali prisijungti, bet negali naudotis balso pokalbiais.

Uždarykite žaidimą. Įdiekite BepInExPack Valheim ir šį modą su r2modman. Norėdami įdiegti rankiniu būdu, ištraukite šį archyvą į savo žaidimo arba profilio aplanką: `SaltyProximityVoiceChat.zip`

Atnaujindami pirmiausia pašalinkite seną papildinį. Išsaugokite konfigūracijos failą: `BepInEx/config/salty.proximitychat.cfg`

**Sąsaja atitinka žaidimo kalbą. Mikrofonas atidarytas pagal numatytuosius nustatymus. Visi garsai, įskaitant foninį triukšmą, automatiškai siunčiami netoliese esantiems klausytojams 60 metrų atstumu.**

## Numatytieji klavišai

- **F8** — Balso nustatymai
- **F9** — Nutildyti mikrofoną
- **F10** — Nutildyti kitus žaidėjus
- **V** — Kalbėtis
- **B** — Skambinkite visiems žaidėjams (palaikykite iki 10 sekundžių)

Paspauskite dabartinį klavišą valdiklių skirtuke, tada paspauskite naują klavišą, kad pakeistumėte susiejimą. Išsaugokite pakeitimus naudodami mygtuką apačioje dešinėje.

## Mikrofono režimai

- **Laikyti nuspaudus** — Kalbėdami laikykite klavišą.
- **Perjungti** — Paspauskite vieną kartą norėdami kalbėti ir dar kartą, kad sustabdytumėte.
- **Balso aktyvinimas** — Kai žaidėjai yra šalia, siunčiami tik garsai, viršijantys slenkstį.
- **Visada įjungta** — Visas garsas siunčiamas, kol klausytojai yra netoliese.

Rodyklėmis pasirinkite įvesties įrenginį. Išbandykite savo mikrofoną su ausinėmis ir sureguliuokite stiprinimą. Bandymas naudoja jūsų mikrofoną, net kai jis nutildytas, tačiau garsas lieka jūsų kompiuteryje.

Automatinis garsumo reguliavimas sustiprina tylų kalbą ir apriboja piko garsus. Sumažinkite stiprinimą, jei foninis triukšmas per stiprus.

**Nustatykite slenkstį naudodami kambario triukšmą** · Norėdami suaktyvinti balsu, pradėkite kalibravimą ir tylėkite 2,5 sekundės. Jei reikia, pakoreguokite slenkstį ir delsą po kalbos.

## Garsas ir grotuvai

Taikomas trumpesnis iš dviejų balso diapazonų. Balsai gęsta nuo atstumo. Pasukite fotoaparatą, kad pakeistumėte klausymosi kryptį. Sienos, vanduo ir patalpos veikia garsą.

**Stereo testas su mikrofonu** · Naudokite stereo ausines. Stereofono testo metu nepertraukiamai kalbėkite. Kryptis keičiasi kas dvi sekundes.

Padidinkite įeinantį garsumą iki 300% arba sureguliuokite kiekvieną grotuvą atskirai iki 200%. Jei garsas nutrūksta, pabandykite padidinti buferį nuo 30 iki 50 milisekundžių.

Prisijunkite prie to paties pasaulio, atsistokite kelių metrų atstumu vienas nuo kito ir palaukite, kol „Steam“ prisijungs. Kalbėkite pakaitomis. Atidarius meniu, įvedus tekstą pokalbyje arba perjungus į kitą langą, perdavimas sustabdomas.

## Skambučiai ir privatumas

Laikykite nuspaudę skambinimo klavišą, kad galėtumėte kalbėti su visais prisijungusiais modo naudotojais iki 10 sekundžių. Atleiskite, kad sustabdytumėte. Prieš paspausdami dar kartą, palaukite 60 sekundžių nuo skambučio pradžios.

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
MaxRadius = 60
AllowShout = true
```

Serveris gali apriboti diapazoną nuo 3 iki 60 metrų. Šis nustatymas išjungia skambučius visiems: `AllowShout = false`

Suderinami klientai taiko šias taisykles nekeisdami išsaugotų nustatymų. Senesni arba modifikuoti klientai gali jų nepaisyti. Serverio taisyklės buvo išbandytos tik naudojant imituotus ryšius.

## Konfigūravimas ir trikčių šalinimas

Išeikite iš žaidimo prieš redaguodami šį failą. Šios vertės yra numatytosios naujų profilių reikšmės. `BepInEx/config/salty.proximitychat.cfg`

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

Pirmieji trys metrai veikia visu garsu. Taikomas žaidėjo arba serverio pasirinktas trumpesnis diapazonas. Tokiu atstumu garsas nutyla.

Pagal numatytuosius nustatymus mikrofono stiprinimas yra 400%. Automatinis niveliavimas veikia prieš kodavimą ir taip pat taikomas skambučiams. Matuoklis ir kalibravimas naudoja lygį prieš automatinę korekciją.

Garso buferis gali būti nustatytas nuo 10 iki 80 milisekundžių 10 žingsniais. Pakeitimai įsigalioja, kai po ilgesnės nei vienos sekundės pauzės paleidžiamas kitas garso šaltinis.

Akmuo blokuoja daugiau garso nei medis. Sumažinkite sienos slopinimą, kad garsai girdėtumėte aiškiau. Esant nuliui, kliūčių aptikimas išjungtas. Tvirtas barjeras slepia žymeklį virš garsiakalbio.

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

## Statymas iš šaltinio

Linux sistemoje įdiekite šiuos įrankius ir naudokite toliau pateiktas komandas. Jei žaidime ir profilyje naudojami skirtingi keliai, nustatykite du aplinkos kintamuosius. Testuose naudojami imituoti duomenys.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

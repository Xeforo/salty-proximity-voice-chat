# SaltyProximityVoiceChat · Íslenska

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Uppsetning

Settu upp modið á tölvu hvers leikmanns. Notaðu Steam útgáfuna af Valheim með slökkt á krossspilun. Spilarar án mótsins geta tekið þátt en geta ekki notað raddspjall.

Lokaðu leiknum. Settu upp BepInExPack Valheim og viðbótina í r2modman. Flyttu inn staðbundna `*-Thunderstore.zip` skrá með **Settings → Import local mod** og ræstu með **Start modded**. Við handvirka uppsetningu skaltu fyrst setja upp BepInEx og afþjappa `SaltyProximityVoiceChat.zip` í leikjamöppuna eða rót prófílsins.

Þegar þú uppfærir skaltu fjarlægja gamla viðbótina fyrst. Haltu stillingarskránni þinni: `BepInEx/config/salty.proximitychat.cfg`

**Viðmótið fylgir leiktungumálinu. Hljóðneminn er sjálfgefið opinn. Öll hljóð, þar á meðal bakgrunnshljóð, eru send sjálfkrafa til nálægra hlustenda innan 120 metra.**

## Sjálfgefnir takkar

- **F8** — Raddstillingar
- **F9** — Slökkva á hljóðnema
- **F10** — Þagga niður í öðrum leikmönnum
- **V** — Talaðu
- **B** — Heimskall · Haltu takkanum inni í allt að 10 sekúndur.

Ýttu á F8 í leikheiminum. Undir „Stýringar → Lyklastillingar“ skaltu smella á núverandi takka og ýta á þann nýja. Veldu „Vista og loka“.

## Hljóðnemastillingar

- **Haltu til að tala** — Haltu takkanum inni á meðan þú talar.
- **Skipta** — Ýttu einu sinni til að tala og aftur til að hætta.
- **Raddvirkjun** — Ef hlustendur eru innan sviðs hefst sending þegar hljóðið nær þröskuldinum.
- **Alltaf á** — Allt hljóð er sent á meðan hlustendur eru nálægt.

**Hljóðnemi → Inntak / Prófanir** · Veldu innsláttartækið þitt með örvunum. Prófaðu hljóðnemann þinn með heyrnartólum og stilltu styrkinn. Prófið notar hljóðnemann þinn jafnvel þegar hann er slökktur, en hljóðið er áfram í tölvunni þinni.

Sjálfvirk hljóðstyrksstilling eykur hljóðlátt tal og takmarkar toppa. Dragðu úr styrkingu ef bakgrunnshljóð er of hátt.

**F8 → Hljóðnemi → Suðdeyfing** · Dregur úr stöðugum bakgrunnshljóðum, til dæmis frá viftu. Sjálfgefið: 60%. Veldu 0% til að slökkva á síunni.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Sérstakt** · Raddsíun (tilraun). Byrjaðu upptöku og lestu upphátt í 6 sekúndur í kyrrð. Prófaðu áður en þú virkjar síuna. **Taka upp raddsýni** → **Prófa hljóðnema** → **Aðeins mín rödd**. Raddsniðið er á þessari tölvu. Sían eykur álag á örgjörva og töf og getur hleypt öðrum röddum í gegn. `BepInEx/SaltyVoicePrivate/` · **Eyða raddsniði**.

- **Thunderstore** · `speaker-v1.bin` · Taktu upp nýtt raddsýni eftir uppfærslu úr 0.9.x. Sían getur ekki aðskilið raddir þegar fleiri en einn tala í einu.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Aðeins mín rödd** → **Suðdeyfing** · **Nákvæmni greiningar**: 60%

**F8 → Textastærð** · − / + · 90–120%

**Kvarða þröskuld** · Fyrir raddvirkjun, byrjaðu kvörðun og vertu hljóður í 2,5 sekúndur. Stilltu þröskuldinn og seinkun eftir ræðu ef þörf krefur.

## Hljóð og leikmenn

Ef báðir leikmenn eru með útgáfu 0.9.6 eða nýrri geturðu talað við leikmenn nálægt gröfinni þinni þar til þú lifnar við. Opinn hljóðnemi er áfram virkur. Ýttu á F9 til að slökkva á honum.

Stærsta raddsviðið af tveimur á við. Raddir dofna með fjarlægð. Snúðu myndavélinni til að breyta hlustunarstefnu. Veggir, vatn og herbergi hafa áhrif á hljóðið.

**Hljóð → Prófanir → Stereo próf með hljóðnema** · Notaðu steríó heyrnartól. Talaðu stöðugt meðan á hljómtæki prófinu stendur. Stefnan breytist á tveggja sekúndna fresti.

**Hljóð / Leikmenn** · Auktu hljóðstyrk innkomna um allt að 300% eða stilltu hvern leikmann fyrir sig allt að 200%. Ef hljóð rofnar, reyndu að auka biðminni úr 30 í 50 millisekúndur.

Vertu með í sama heiminum, stattu með nokkurra metra millibili og bíddu eftir að Steam tengist. Skiptist á að tala. Með því að opna valmyndina, slá inn spjall eða skipta yfir í annan glugga stöðvast sending.

## Símtöl og næði

**Heimskall** · Haltu hringitakkanum inni til að tala við alla tengda modnotendur í allt að 10 sekúndur. Slepptu til að stoppa. Bíddu í 60 sekúndur frá upphafi símtals áður en þú ýtir aftur á.

Símtöl deila áætluðum hnitum þínum í 8 metra skrefum, jafnvel þótt staðsetning þín sé falin á kortinu. Venjulegir talpakkar innihalda engin hnit. Að slökkva á hljóðnemanum lokar einnig á símtöl.

Rödd er send beint á milli leikmanna í gegnum Steam. Staðbundnar greiningarskrár tímasetningar, stig og vegalengdir án hljóðupptöku. Haltu stillingunum þínum persónulegum vegna þess að þær innihalda Steam auðkenni. Til að slökkva á skráningu skaltu stilla:

```ini
[Diagnostics]
Enabled = false
```

## Sérstakur netþjónn (valfrjálst, tilraunastarfsemi)

Settu upp sama pakka með BepInEx á þjóninum til að setja algengar reglur. Ræstu netþjóninn einu sinni, stöðvaðu hann, breyttu stillingarskránni og endurræstu hana. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` setur hámarksdrægi venjulegs tals, 3–240 m. `AllowShout = false` slekkur á sendingu og móttöku heimskalla í samhæfum biðlurum.

Samhæfðir viðskiptavinir nota þessar reglur án þess að breyta vistuðum stillingum þeirra. Eldri eða breyttir viðskiptavinir geta hunsað þá. Netþjónareglur hafa aðeins verið prófaðar með hermuðum tengingum.

## Stillingar og bilanaleit

Lokaðu leiknum áður en þú breytir þessari skrá. Eftirfarandi gildi eru sjálfgefið fyrir ný snið. `BepInEx/config/salty.proximitychat.cfg`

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

Sjálfgefið dregur fjarlægð ekki úr hljóðstyrk fyrstu 3 metrana. Minnsta taldrægið í stillingum beggja leikmanna og mörkum netþjónsins gildir. Við þau mörk hverfur röddin.

Hljóðnemaaukningin er sjálfgefið 400%. Sjálfvirk jöfnun virkar fyrir kóðun og á einnig við um símtöl. Mælirinn og kvörðunin nota stigið fyrir sjálfvirka leiðréttingu.

Hljóðbiðminni má stilla frá 10 til 80 ms í 10 ms skrefum. Nýja gildið gildir um nýja hljóðgjafa. Hljóðgjafi venjulegs tals er fjarlægður eftir eina sekúndu án pakka.

Steinn deyfir tal meira en viður. Minnkaðu deyfingu í gegnum veggi til að heyra tal skýrar. Við 0% er ekki leitað að hindrunum. Heil hindrun felur merkið yfir leikmanninum sem talar.

Endurskin eru sterkust innandyra og neðanjarðar. Að stilla endurkast á núll slekkur ekki á sérstöku bergmálinu fyrir símtöl. Neðansjávar er há tíðni deyfð.

Fjarlægð er mæld frá karakternum þínum. Ef báðar hliðar hljóma eins í steríóprófinu skaltu athuga hvort einhljóðhljóð sé virkt í kerfinu þínu eða höfuðtólinu.

## Staðbundin greining

Prófaðu með tveimur spilurum með sömu mod útgáfa. Bíddu í tíu sekúndur, talaðu rólega og venjulega, berðu svo saman opna hurð og lokuð hurð í sömu fjarlægð. Athugaðu hvenær truflanir verða.

Farðu venjulega úr leiknum og vistaðu alla setu möppuna úr hverri tölvu. Skrár síðustu fimm lota eru geymdar. Leitaðu að samantektinni og viðburðaskrám í þessari möppu: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ef möppuna vantar skaltu athuga eftirfarandi annál fyrir hleðsluvillur. Þessi annál getur innihaldið persónulegar upplýsingar. `BepInEx/LogOutput.log`

Til að bera saman tvær lotur úr sama prófinu skaltu keyra þessa skipun í upprunaskránni með Python 3.9 eða nýrri. Skiptu út síðustu tveimur rökunum fyrir setu möppurnar.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakkanúmer endurtaka hverja 65536 ramma. Bil geta stafað af síun eða breytingum á fjarlægð. Steam tilkynnir um tíma fram og til baka. Mælingarnar enda á Unity hrærivélinni og geta ekki ákvarðað nákvæma töf frá hljóðnema yfir í heyrnartól.

## Smíði úr frumkóða

Í Linux skaltu setja upp eftirfarandi verkfæri og nota skipanirnar hér að neðan. Stilltu umhverfisbreyturnar tvær ef leikurinn þinn og prófíllinn nota mismunandi leiðir. Prófin nota hermagögn.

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

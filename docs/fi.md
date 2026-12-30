# SaltyProximityVoiceChat · Suomi

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Asennus

Asenna mod jokaisen pelaajan tietokoneelle. Käytä Valheimin Steam-versiota crossplay pois päältä. Pelaajat ilman modia voivat liittyä, mutta eivät voi käyttää äänichattia.

Sulje peli. Asenna BepInExPack Valheim ja modi r2modmanilla. Tuo paikallinen `*-Thunderstore.zip` kohdasta **Settings → Import local mod** ja käynnistä **Start modded** -painikkeella. Käsin asennettaessa asenna ensin BepInEx ja pura `SaltyProximityVoiceChat.zip` pelin kansioon tai profiilin juureen.

Kun päivität, poista ensin vanha laajennus. Säilytä määritystiedostosi: `BepInEx/config/salty.proximitychat.cfg`

**Käyttöliittymä noudattaa pelin kieltä. Mikrofoni on oletuksena auki. Kaikki äänet, mukaan lukien taustamelu, lähetetään automaattisesti läheisille kuuntelijoille 120 metrin säteellä.**

## Oletusnäppäimet

- **F8** — Ääniasetukset
- **F9** — Mykistä mikrofoni
- **F10** — Mykistä muut pelaajat
- **V** — Puhu
- **B** — Kutsu koko maailmaan · Pidä näppäintä painettuna enintään 10 sekuntia.

Avaa asetukset maailmassa F8-näppäimellä. Napsauta kohdassa ”Näppäinasetukset → Näppäimet” nykyistä näppäintä ja paina uutta. Valitse ”Tallenna ja sulje”.

## Mikrofonitilat

- **Pidä painettuna** — Pidä näppäintä painettuna puhuessasi.
- **Vaihda** — Paina kerran puhuaksesi ja uudelleen lopettaaksesi.
- **Ääniaktivointi** — Lähetys alkaa, kun ääni saavuttaa kynnyksen ja lähistöllä on kuulijoita.
- **Aina päällä** — Kaikki ääni lähetetään, kun kuuntelijat ovat lähellä.

**Mikrofoni → Äänitulo / Testit** · Valitse syöttölaitteesi nuolilla. Testaa mikrofoniasi kuulokkeilla ja säädä vahvistusta. Testi käyttää mikrofoniasi, vaikka se olisi mykistetty, mutta ääni jää tietokoneellesi.

Automaattinen äänenvoimakkuuden säätö lisää hiljaista puhetta ja rajoittaa huippuja. Pienennä vahvistusta, jos taustamelu on liian kovaa.

**F8 → Mikrofoni → Kohinanvaimennus** · Vaimentaa tasaista taustamelua, kuten tuulettimen huminaa. Oletus: 60 %. Poista käytöstä valitsemalla 0 %.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Erikoiset** · Äänen eristys (kokeellinen). Aloita tallennus ja lue ääneen 6 sekuntia hiljaisessa tilassa. Testaa ennen käyttöönottoa. **Tallenna ääninäyte** → **Testaa mikrofonia** → **Vain oma ääneni**. Profiili säilyy tällä tietokoneella. Suodatin lisää suorittimen kuormaa ja viivettä ja voi päästää muita ääniä läpi. `BepInEx/SaltyVoicePrivate/` · **Poista profiili**.

- **Thunderstore** · `speaker-v1.bin` · Tallenna uusi ääninäyte, kun siirryt versiosta 0.9.x. Suodatin ei voi erottaa samanaikaisesti puhuvien ihmisten ääniä.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Vain oma ääneni** → **Kohinanvaimennus** · **Tunnistuksen tiukkuus**: 60%

**F8 → Tekstin koko** · − / + · 90–120%

**Kalibroi kynnys** · Ääniaktivointia varten käynnistä kalibrointi ja ole hiljaa 2,5 sekuntia. Säädä kynnystä ja viivettä puheen jälkeen tarvittaessa.

## Ääni ja pelaajat

Kun molemmilla on versio 0.9.6 tai uudempi, voit jutella hautasi lähellä olevien pelaajien kanssa, kunnes palaat henkiin. Avoin mikrofoni pysyy päällä. Mykistä se painamalla F9.

Lyhyempi kahdesta äänialueesta on voimassa. Äänet haalistuvat etäisyyden myötä. Käännä kameraa vaihtaaksesi kuuntelusuuntaa. Seinät, vesi ja huoneet vaikuttavat ääneen.

**Äänet → Testit → Stereotesti mikrofonilla** · Käytä stereokuulokkeita. Puhu jatkuvasti stereotestin aikana. Suunta vaihtuu kahden sekunnin välein.

**Äänet / Pelaajat** · Lisää saapuvan äänenvoimakkuutta 300 %:iin tai säädä jokaista pelaajaa erikseen jopa 200 %:iin. Jos ääni katkeaa, yritä lisätä puskuria 30 millisekunnista 50 millisekuntiin.

Liity samaan maailmaan, seiso muutaman metrin päässä toisistaan ja odota, että Steam muodostaa yhteyden. Puhu vuorotellen. Valikon avaaminen, chatissa kirjoittaminen tai toiseen ikkunaan vaihtaminen pysäyttää lähetyksen.

## Puhelut ja yksityisyys

**Kutsu koko maailmaan** · Pidä soittonäppäintä painettuna puhuaksesi kaikille yhdistetyille mod-käyttäjille jopa 10 sekunnin ajan. Vapauta lopettaaksesi. Odota 60 sekuntia puhelun alusta ennen kuin painat uudelleen.

Puhelut jakavat likimääräiset koordinaatit 8 metrin välein, vaikka sijaintisi olisi piilotettu kartalla. Normaalit puhepaketit eivät sisällä koordinaatteja. Mikrofonin mykistäminen estää myös puhelut.

Ääni lähetetään suoraan pelaajien välillä Steamin kautta. Paikallinen diagnostiikka kirjaa ajoitukset, tasot ja etäisyydet tallentamatta ääntä. Pidä asetuksesi yksityisenä, koska se sisältää Steam-tunnisteita. Jos haluat poistaa kirjaamisen käytöstä, aseta:

```ini
[Diagnostics]
Enabled = false
```

## Oma palvelin (valinnainen, kokeellinen)

Asenna sama paketti BepInExin kanssa palvelimelle yhteisten sääntöjen määrittämiseksi. Käynnistä palvelin kerran, pysäytä se, muokkaa asetustiedostoa ja käynnistä se uudelleen. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` asettaa tavallisen puheen enimmäiskantaman välille 3–240 m. `AllowShout = false` estää kutsujen lähettämisen ja vastaanottamisen yhteensopivilla asiakkailla.

Yhteensopivat asiakkaat soveltavat näitä sääntöjä muuttamatta tallennettuja asetuksiaan. Vanhemmat tai muokatut asiakkaat voivat jättää ne huomiotta. Palvelinsääntöjä on testattu vain simuloiduilla yhteyksillä.

## Konfigurointi ja vianetsintä

Poistu pelistä ennen tämän tiedoston muokkaamista. Seuraavat arvot ovat oletusarvoja uusille profiileille. `BepInEx/config/salty.proximitychat.cfg`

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

Oletuksena etäisyys ei vaimenna ääntä ensimmäisten 3 metrin matkalla. Käytössä on pienin kantama kahden pelaajan asetuksista ja palvelimen rajasta. Ääni vaimenee kokonaan tällä rajalla.

Mikrofonin vahvistus on oletusarvoisesti 400 %. Automaattinen tasonsäätö toimii ennen koodausta ja koskee myös puheluita. Mittari ja kalibrointi käyttävät tasoa ennen automaattista korjausta.

Äänipuskurin voi asettaa välille 10–80 ms 10 ms:n välein. Muutos koskee uusia äänilähteitä. Tavallisen puheen äänilähde poistuu, kun paketteja ei ole saatu sekuntiin.

Kivi vaimentaa puhetta enemmän kuin puu. Vähennä seinien vaimennusta, jos puheesta on vaikea saada selvää. Arvolla 0 % esteitä ei tarkisteta. Kiinteä este piilottaa puhuvan pelaajan merkin.

Heijastukset ovat voimakkaimpia sisällä ja maan alla. Heijastuksen asettaminen nollaan ei poista maailmankutsun erillistä kaikua. Vedenalaiset korkeat taajuudet vaimentuvat.

Etäisyys mitataan hahmostasi. Jos molemmat puolet kuulostavat samalta stereotestissä, tarkista, onko monoääni käytössä järjestelmässäsi tai kuulokkeissasi.

## Paikallinen diagnostiikka

Testaa kahdella pelaajalla, jotka käyttävät samaa mod-versiota. Odota kymmenen sekuntia, puhu hiljaa ja normaalisti ja vertaa sitten avointa ovea ja suljettua ovea samalla etäisyydellä. Merkitse muistiin mahdollisten keskeytysten aika.

Poistu pelistä normaalisti ja tallenna koko istuntokansio jokaiselta tietokoneelta. Viimeiset viisi istuntoa säilytetään. Etsi yhteenveto- ja tapahtumatiedostot tästä kansiosta: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Jos kansio puuttuu, tarkista latausvirheiden varalta seuraavasta lokista. Tämä loki saattaa sisältää henkilötietoja. `BepInEx/LogOutput.log`

Vertaaksesi kahta istuntoa samasta testistä, suorita tämä komento lähdehakemistossa Python 3.9:n tai uudemman kanssa. Korvaa kaksi viimeistä argumenttia istuntokansioilla.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Pakettinumerot toistuvat 65536 kehyksen välein. Aukot voivat johtua suodatuksesta tai etäisyyden muutoksista. Steam raportoi edestakaisen matka-ajan. Mittaukset päättyvät Unity-mikseriin eivätkä pysty määrittämään tarkkaa viivettä mikrofonista kuulokkeisiin.

## Kääntäminen lähdekoodista

Asenna Linuxissa seuraavat työkalut ja käytä alla olevia komentoja. Aseta kaksi ympäristömuuttujaa, jos pelisi ja profiilisi käyttävät eri polkuja. Testit käyttävät simuloitua dataa.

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

# SaltyProximityVoiceChat · Suomi

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Asennus

Asenna mod jokaisen pelaajan tietokoneelle. Käytä Valheimin Steam-versiota crossplay pois päältä. Pelaajat ilman modia voivat liittyä, mutta eivät voi käyttää äänichattia.

Sulje peli. Asenna BepInExPack Valheim ja tämä mod r2modmanilla. Manuaalista asennusta varten pura seuraava arkisto peliisi tai profiilikansioosi: `SaltyProximityVoiceChat.zip`

Kun päivität, poista ensin vanha laajennus. Säilytä määritystiedostosi: `BepInEx/config/salty.proximitychat.cfg`

**Käyttöliittymä noudattaa pelin kieltä. Mikrofoni on oletuksena auki. Kaikki äänet, mukaan lukien taustamelu, lähetetään automaattisesti läheisille kuuntelijoille 60 metrin säteellä.**

## Oletusnäppäimet

- **F8** — Ääniasetukset
- **F9** — Mykistä mikrofoni
- **F10** — Mykistä muut pelaajat
- **V** — Puhu
- **B** — Soita kaikille pelaajille (pidä painettuna enintään 10 sekuntia)

Paina nykyistä näppäintä säätimet-välilehdellä ja paina sitten uutta näppäintä muuttaaksesi sidontaa. Tallenna muutokset oikeassa alakulmassa olevalla painikkeella.

## Mikrofonitilat

- **Pidä painettuna** — Pidä näppäintä painettuna puhuessasi.
- **Vaihda** — Paina kerran puhuaksesi ja uudelleen lopettaaksesi.
- **Ääniaktivointi** — Kun pelaajat ovat lähellä, vain kynnyksen ylittävät äänet lähetetään.
- **Aina päällä** — Kaikki ääni lähetetään, kun kuuntelijat ovat lähellä.

Valitse syöttölaitteesi nuolilla. Testaa mikrofoniasi kuulokkeilla ja säädä vahvistusta. Testi käyttää mikrofoniasi, vaikka se olisi mykistetty, mutta ääni jää tietokoneellesi.

Automaattinen äänenvoimakkuuden säätö lisää hiljaista puhetta ja rajoittaa huippuja. Pienennä vahvistusta, jos taustamelu on liian kovaa.

**Aseta kynnys käyttämällä huoneen melua** · Ääniaktivointia varten käynnistä kalibrointi ja ole hiljaa 2,5 sekuntia. Säädä kynnystä ja viivettä puheen jälkeen tarvittaessa.

## Ääni ja soittimet

Lyhyempi kahdesta äänialueesta on voimassa. Äänet haalistuvat etäisyyden myötä. Käännä kameraa vaihtaaksesi kuuntelusuuntaa. Seinät, vesi ja huoneet vaikuttavat ääneen.

**Stereotesti mikrofonilla** · Käytä stereokuulokkeita. Puhu jatkuvasti stereotestin aikana. Suunta vaihtuu kahden sekunnin välein.

Lisää saapuvan äänenvoimakkuutta 300 %:iin tai säädä jokaista pelaajaa erikseen jopa 200 %:iin. Jos ääni katkeaa, yritä lisätä puskuria 30 millisekunnista 50 millisekuntiin.

Liity samaan maailmaan, seiso muutaman metrin päässä toisistaan ​​ja odota, että Steam muodostaa yhteyden. Puhu vuorotellen. Valikon avaaminen, chatissa kirjoittaminen tai toiseen ikkunaan vaihtaminen pysäyttää lähetyksen.

## Puhelut ja yksityisyys

Pidä soittonäppäintä painettuna puhuaksesi kaikille yhdistetyille mod-käyttäjille jopa 10 sekunnin ajan. Vapauta lopettaaksesi. Odota 60 sekuntia puhelun alusta ennen kuin painat uudelleen.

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
MaxRadius = 60
AllowShout = true
```

Palvelin voi rajoittaa kantaman 3-60 metriin. Seuraava asetus poistaa puhelut käytöstä kaikilta: `AllowShout = false`

Yhteensopivat asiakkaat soveltavat näitä sääntöjä muuttamatta tallennettuja asetuksiaan. Vanhemmat tai muokatut asiakkaat voivat jättää ne huomiotta. Palvelinsääntöjä on testattu vain simuloiduilla yhteyksillä.

## Konfigurointi ja vianetsintä

Poistu pelistä ennen tämän tiedoston muokkaamista. Seuraavat arvot ovat oletusarvoja uusille profiileille. `BepInEx/config/salty.proximitychat.cfg`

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

Ensimmäiset kolme metriä ovat täydellä äänenvoimakkuudella. Jommankumman pelaajan tai palvelimen valitsema lyhyempi alue on voimassa. Ääni vaimenee hiljaiseksi sillä etäisyydellä.

Mikrofonin vahvistus on oletusarvoisesti 400 %. Automaattinen vaaitus toimii ennen koodausta ja koskee myös puheluita. Mittari ja kalibrointi käyttävät tasoa ennen automaattista korjausta.

Äänipuskuri voidaan asettaa välille 10-80 millisekuntia 10:n välein. Muutokset astuvat voimaan, kun seuraava äänilähde alkaa yli sekunnin tauon jälkeen.

Kivi estää enemmän ääntä kuin puu. Vähennä seinän vaimennusta kuullaksesi äänet selkeämmin. Nollassa esteentunnistus ei ole käytössä. Kiinteä este piilottaa merkin kaiuttimen yläpuolelle.

Heijastukset ovat voimakkaimpia sisällä ja maan alla. Heijastuksen asettaminen nollaan ei poista puheluiden erillistä kaikua. Vedenalaiset korkeat taajuudet vaimentuvat.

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

## Rakentaminen lähteestä

Asenna Linuxissa seuraavat työkalut ja käytä alla olevia komentoja. Aseta kaksi ympäristömuuttujaa, jos pelisi ja profiilisi käyttävät eri polkuja. Testit käyttävät simuloitua dataa.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

# SaltyProximityVoiceChat · Hrvatski

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalacija

Instalirajte mod na računalo svakog igrača. Koristite Steam verziju Valheima s isključenom crossplayom. Igrači bez modifikacije mogu se pridružiti, ali ne mogu koristiti glasovni chat.

Zatvori igru. Instalirajte BepInExPack Valheim i ovaj mod s r2modmanom. Za ručnu instalaciju, raspakirajte sljedeću arhivu u svoju igru ili mapu profila: `SaltyProximityVoiceChat.zip`

Prilikom nadogradnje najprije uklonite stari dodatak. Zadržite konfiguracijsku datoteku: `BepInEx/config/salty.proximitychat.cfg`

**Sučelje prati jezik igre. Mikrofon je prema zadanim postavkama otvoren. Svi zvukovi, uključujući pozadinsku buku, automatski se šalju slušateljima u blizini unutar 60 metara.**

## Zadani ključevi

- **F8** — Glasovne postavke
- **F9** — Isključi mikrofon
- **F10** — Isključite zvuk drugih igrača
- **V** — razgovarati
- **B** — Pozovite sve igrače (držite do 10 sekundi)

Pritisnite trenutnu tipku na kartici s kontrolama, a zatim pritisnite novu tipku za promjenu vezanja. Spremite promjene pomoću gumba u donjem desnom kutu.

## Načini rada mikrofona

- **Držite za razgovor** — Držite tipku dok govorite.
- **Prebacivanje** — Pritisnite jednom za razgovor i ponovo za prekid.
- **Glasovna aktivacija** — Kada su igrači u blizini, šalju se samo zvukovi iznad praga.
- **Uvijek uključeno** — Sav zvuk se šalje dok su slušatelji u blizini.

Strelicama odaberite svoj ulazni uređaj. Testirajte svoj mikrofon sa slušalicama i prilagodite pojačanje. Test koristi vaš mikrofon čak i kada je isključen, ali zvuk ostaje na vašem računalu.

Automatsko podešavanje glasnoće pojačava tihi govor i ograničava vršne zvukove. Smanjite pojačanje ako je pozadinska buka preglasna.

**Postavite prag pomoću sobne buke** · Za glasovnu aktivaciju pokrenite kalibraciju i ostanite tihi 2,5 sekunde. Po potrebi prilagodite prag i odgodu nakon govora.

## Zvuk i playeri

Primjenjuje se kraći od dva raspona glasova. Glasovi blijede s daljinom. Okrenite kameru za promjenu smjera slušanja. Zidovi, voda i prostorije utječu na zvuk.

**Stereo test s mikrofonom** · Koristite stereo slušalice. Tijekom stereo testa, govorite neprekidno. Smjer se mijenja svake dvije sekunde.

Povećajte dolazni glasnoću do 300% ili prilagodite svakog igrača zasebno do 200%. Ako zvuk prestane, pokušajte povećati međuspremnik s 30 na 50 milisekundi.

Pridružite se istom svijetu, razmaknite se nekoliko metara i pričekajte da se Steam poveže. Naizmjenično govorite. Otvaranje izbornika, tipkanje u chatu ili prebacivanje na drugi prozor zaustavlja prijenos.

## Pozivi i privatnost

Držite tipku poziva kako biste razgovarali sa svim povezanim korisnicima moda do 10 sekundi. Otpustite za zaustavljanje. Pričekajte 60 sekundi od početka poziva prije ponovnog pritiska.

Pozivi dijele vaše približne koordinate u koracima od 8 metara čak i ako je vaš položaj skriven na karti. Normalni govorni paketi ne sadrže koordinate. Isključivanje mikrofona također blokira pozive.

Glas se šalje izravno između igrača putem Steama. Lokalna dijagnostička evidencija vremena, razine i udaljenosti bez snimanja zvuka. Držite svoju konfiguraciju privatnom jer sadrži Steam identifikatore. Da biste onemogućili bilježenje, postavite:

```ini
[Diagnostics]
Enabled = false
```

## Namjenski poslužitelj (izborno, eksperimentalno)

Instalirajte isti paket s BepInEx-om na poslužitelj za postavljanje zajedničkih pravila. Pokrenite poslužitelj jednom, zaustavite ga, uredite konfiguracijsku datoteku i ponovno ga pokrenite. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Poslužitelj može ograničiti domet između 3 i 60 metara. Sljedeća postavka onemogućuje pozive svima: `AllowShout = false`

Kompatibilni klijenti primjenjuju ova pravila bez mijenjanja svojih spremljenih postavki. Stariji ili modificirani klijenti mogu ih ignorirati. Pravila poslužitelja testirana su samo sa simuliranim vezama.

## Konfiguracija i rješavanje problema

Izađite iz igre prije uređivanja ove datoteke. Sljedeće vrijednosti su zadane za nove profile. `BepInEx/config/salty.proximitychat.cfg`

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

Prva tri metra su na punoj glasnoći. Primjenjuje se kraći raspon koji odabere igrač ili poslužitelj. Zvuk nestaje u tišinu na toj udaljenosti.

Pojačanje mikrofona je prema zadanim postavkama 400%. Automatsko izravnavanje djeluje prije kodiranja i također se odnosi na pozive. Mjerač i kalibracija koriste razinu prije automatske korekcije.

Međuspremnik zvuka može se postaviti od 10 do 80 milisekundi u koracima od po 10. Promjene stupaju na snagu kada sljedeći izvor zvuka počne nakon pauze dulje od jedne sekunde.

Kameni blokovi više zvuče od drveta. Smanjite prigušivanje zida kako biste jasnije čuli glasove. Na nuli, otkrivanje prepreka je onemogućeno. Čvrsta barijera skriva marker iznad zvučnika.

Refleksije su najjače u zatvorenim prostorima i ispod zemlje. Postavljanje odraza na nulu ne onemogućuje zasebni eho za pozive. Pod vodom su visoke frekvencije prigušene.

Udaljenost se mjeri od vašeg lika. Ako obje strane zvuče jednako u stereo testu, provjerite je li mono zvuk omogućen u vašem sustavu ili slušalicama.

## Lokalna dijagnostika

Testirajte s dva igrača koristeći istu mod verziju. Pričekajte deset sekundi, govorite tiho i normalno, zatim usporedite otvorena i zatvorena vrata na istoj udaljenosti. Zabilježite vrijeme svih prekida.

Izađite iz igre normalno i spremite cijelu mapu sesije sa svakog računala. Posljednjih pet sesija se čuva. Potražite datoteke sažetka i događaja u ovoj mapi: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Ako mapa nedostaje, provjerite sljedeći zapisnik radi pogrešaka pri učitavanju. Ovaj dnevnik može sadržavati osobne podatke. `BepInEx/LogOutput.log`

Za usporedbu dvije sesije iz istog testa, pokrenite ovu naredbu u izvornom direktoriju s Pythonom 3.9 ili novijim. Zamijenite zadnja dva argumenta s mapama sesije.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Brojevi paketa ponavljaju se svakih 65536 okvira. Praznine mogu biti uzrokovane filtriranjem ili promjenama udaljenosti. Steam javlja vrijeme povratnog putovanja. Mjerenja završavaju na Unity mikseru i ne mogu odrediti točno kašnjenje od mikrofona do slušalica.

## Gradnja iz izvora

U sustavu Linux instalirajte sljedeće alate i koristite naredbe u nastavku. Postavite dvije varijable okruženja ako vaša igra i profil koriste različite putanje. Testovi koriste simulirane podatke.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

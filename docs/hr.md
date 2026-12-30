# SaltyProximityVoiceChat · Hrvatski

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalacija

Instalirajte mod na računalo svakog igrača. Koristite Steam verziju Valheima s isključenom crossplayom. Igrači bez modifikacije mogu se pridružiti, ali ne mogu koristiti glasovni chat.

Zatvorite igru. U r2modmanu instalirajte BepInExPack Valheim i mod. Lokalni `*-Thunderstore.zip` uvezite kroz **Settings → Import local mod** i pokrenite igru putem **Start modded**. Za ručnu instalaciju najprije instalirajte BepInEx, pa raspakirajte `SaltyProximityVoiceChat.zip` u mapu igre ili korijen profila.

Prilikom nadogradnje najprije uklonite stari dodatak. Zadržite konfiguracijsku datoteku: `BepInEx/config/salty.proximitychat.cfg`

**Sučelje prati jezik igre. Mikrofon je prema zadanim postavkama otvoren. Svi zvukovi, uključujući pozadinsku buku, automatski se šalju slušateljima u blizini unutar 120 metara.**

## Zadane tipke

- **F8** — Glasovne postavke
- **F9** — Isključi mikrofon
- **F10** — Isključite zvuk drugih igrača
- **V** — Govor / prebacivanje
- **B** — Poziv cijelom svijetu · Držite tipku za poziv do 10 sekundi.

U svijetu pritisnite F8. U odjeljku „Kontrole → Tipke” kliknite trenutačnu tipku te pritisnite novu. Odaberite „Spremi i zatvori”.

## Načini rada mikrofona

- **Držite za razgovor** — Držite tipku dok govorite.
- **Prebacivanje** — Pritisnite jednom za razgovor i ponovo za prekid.
- **Glasovna aktivacija** — Prijenos počinje kad zvuk dosegne prag, ako su slušatelji u blizini.
- **Uvijek uključeno** — Sav zvuk se šalje dok su slušatelji u blizini.

**Mikrofon → Ulaz / Provjere** · Strelicama odaberite svoj ulazni uređaj. Testirajte svoj mikrofon sa slušalicama i prilagodite pojačanje. Test koristi vaš mikrofon čak i kada je isključen, ali zvuk ostaje na vašem računalu.

Automatsko podešavanje glasnoće pojačava tihi govor i ograničava vršne zvukove. Smanjite pojačanje ako je pozadinska buka preglasna.

**F8 → Mikrofon → Smanjenje šuma** · Prigušuje stalnu pozadinsku buku, primjerice šum ventilatora. Zadano: 60 %. Postavite na 0 % za isključivanje filtra.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Posebno** · Izolacija glasa (probno). Pokreni snimanje i čitaj naglas 6 sekundi u tišini. Isprobaj prije uključivanja. **Snimi uzorak** → **Isprobaj mikrofon** → **Samo moj glas**. Profil ostaje na ovom računalu. Filtar opterećuje procesor, dodaje kašnjenje i može propustiti tuđe glasove. `BepInEx/SaltyVoicePrivate/` · **Izbriši profil**.

- **Thunderstore** · `speaker-v1.bin` · Nakon prelaska s verzije 0.9.x snimi novi uzorak. Filtar ne može razdvojiti glasove ljudi koji govore istodobno.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Samo moj glas** → **Smanjenje šuma** · **Strogost provjere**: 60%

**F8 → Veličina teksta** · − / + · 90–120%

**Kalibriraj prag** · Za glasovnu aktivaciju pokrenite kalibraciju i ostanite tihi 2,5 sekunde. Po potrebi prilagodite prag i odgodu nakon govora.

## Zvuk i igrači

Ako oboje imate verziju 0.9.6 ili noviju, do ponovnog pojavljivanja možete razgovarati s igračima u blizini svojeg groba. Otvoreni mikrofon ostaje aktivan. Isključite ga tipkom F9.

Primjenjuje se kraći od dva raspona glasova. Glasovi blijede s daljinom. Okrenite kameru za promjenu smjera slušanja. Zidovi, voda i prostorije utječu na zvuk.

**Zvuk → Provjere → Stereo test s mikrofonom** · Koristite stereo slušalice. Tijekom stereo testa, govorite neprekidno. Smjer se mijenja svake dvije sekunde.

**Zvuk / Igrači** · Povećajte dolazni glasnoću do 300% ili prilagodite svakog igrača zasebno do 200%. Ako zvuk prestane, pokušajte povećati međuspremnik s 30 na 50 milisekundi.

Pridružite se istom svijetu, razmaknite se nekoliko metara i pričekajte da se Steam poveže. Naizmjenično govorite. Otvaranje izbornika, tipkanje u chatu ili prebacivanje na drugi prozor zaustavlja prijenos.

## Pozivi i privatnost

**Poziv cijelom svijetu** · Držite tipku poziva kako biste razgovarali sa svim povezanim korisnicima moda do 10 sekundi. Otpustite za zaustavljanje. Pričekajte 60 sekundi od početka poziva prije ponovnog pritiska.

Pozivi dijele vaše približne koordinate u koracima od 8 metara čak i ako je vaš položaj skriven na karti. Normalni govorni paketi ne sadrže koordinate. Isključivanje mikrofona također blokira pozive.

Glas se šalje izravno između igrača putem Steama. Lokalna dijagnostika bilježi vrijeme, razine i udaljenosti bez snimanja zvuka. Držite svoju konfiguraciju privatnom jer sadrži Steam identifikatore. Da biste onemogućili bilježenje, postavite:

```ini
[Diagnostics]
Enabled = false
```

## Namjenski poslužitelj (izborno, eksperimentalno)

Instalirajte isti paket s BepInEx-om na poslužitelj za postavljanje zajedničkih pravila. Pokrenite poslužitelj jednom, zaustavite ga, uredite konfiguracijsku datoteku i ponovno ga pokrenite. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` postavlja gornju granicu od 3 do 240 m za uobičajeni govor. `AllowShout = false` isključuje slanje i primanje poziva cijelom svijetu na kompatibilnim klijentima.

Kompatibilni klijenti primjenjuju ova pravila bez mijenjanja svojih spremljenih postavki. Stariji ili modificirani klijenti mogu ih ignorirati. Pravila poslužitelja testirana su samo sa simuliranim vezama.

## Konfiguracija i rješavanje problema

Izađite iz igre prije uređivanja ove datoteke. Sljedeće vrijednosti su zadane za nove profile. `BepInEx/config/salty.proximitychat.cfg`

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

Zadano se glas ne stišava u prva 3 m. Primjenjuje se najmanji domet od dometa obaju igrača i ograničenja poslužitelja. Na toj granici glas se više ne čuje.

Pojačanje mikrofona je prema zadanim postavkama 400%. Automatsko izravnavanje djeluje prije kodiranja i također se odnosi na pozive. Mjerač i kalibracija koriste razinu prije automatske korekcije.

Međuspremnik zvuka podesiv je od 10 do 80 ms u koracima od 10 ms. Promjena vrijedi za nove izvore glasa. Izvor uobičajenog govora uklanja se nakon sekunde bez paketa.

Kamen prigušuje glas više od drva. Smanjite prigušivanje zidovima za jasniji govor. Na 0 % prepreke se ne provjeravaju. Čvrsta prepreka skriva oznaku iznad igrača koji govori.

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

## Kompiliranje iz izvornog koda

U sustavu Linux instalirajte sljedeće alate i koristite naredbe u nastavku. Postavite dvije varijable okruženja ako vaša igra i profil koriste različite putanje. Testovi koriste simulirane podatke.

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

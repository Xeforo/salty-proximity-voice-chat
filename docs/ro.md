# SaltyProximityVoiceChat · Română

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalare

Instalați modul pe computerul fiecărui jucător. Utilizați versiunea Steam a Valheim cu jocul încrucișat dezactivat. Jucătorii fără mod se pot alătura, dar nu pot folosi chatul vocal.

Închide jocul. Instalați BepInExPack Valheim și acest mod cu r2modman. Pentru instalarea manuală, extrageți următoarea arhivă în dosarul de joc sau de profil: `SaltyProximityVoiceChat.zip`

Când faceți upgrade, eliminați mai întâi vechiul plugin. Păstrați fișierul de configurare: `BepInEx/config/salty.proximitychat.cfg`

**Interfața urmează limbajul jocului. Microfonul este deschis implicit. Toate sunetele, inclusiv zgomotul de fundal, sunt trimise automat ascultătorilor din apropiere pe o rază de 60 de metri.**

## Tastele implicite

- **F8** — Setări de voce
- **F9** — Dezactivați microfonul
- **F10** — Dezactivați sunetul altor jucători
- **V** — Vorbește
- **B** — Apelați toți jucătorii (ține apăsat timp de până la 10 secunde)

Apăsați tasta curentă din fila comenzi, apoi apăsați o nouă tastă pentru a schimba legarea. Salvați modificările cu butonul din dreapta jos.

## Moduri de microfon

- **Țineți să vorbiți** — Țineți tasta în timp ce vorbiți.
- **Comutați** — Apăsați o dată pentru a vorbi și din nou pentru a opri.
- **Activare vocală** — Când jucătorii sunt în apropiere, sunt trimise doar sunetele peste prag.
- **Mereu pornit** — Toate sunetele sunt trimise în timp ce ascultătorii sunt în apropiere.

Alegeți dispozitivul de intrare cu săgețile. Testați-vă microfonul cu căști și reglați câștigul. Testul folosește microfonul chiar și atunci când este dezactivat, dar sunetul rămâne pe computer.

Reglarea automată a volumului sporește vorbirea liniștită și limitează vârfurile. Reduceți câștigul dacă zgomotul de fundal este prea puternic.

**Setați pragul folosind zgomotul camerei** · Pentru activarea vocală, începeți calibrarea și rămâneți tăcut timp de 2,5 secunde. Ajustați pragul și întârzierea după vorbire, dacă este necesar.

## Sunete și jucători

Se aplică cel mai scurt dintre cele două intervale de voce. Vocile se estompează odată cu distanța. Rotiți camera pentru a schimba direcția de ascultare. Pereții, apa și încăperile afectează sunetul.

**Test stereo cu microfon** · Folosiți căști stereo. În timpul testului stereo, vorbiți continuu. Direcția se schimbă la fiecare două secunde.

Măriți volumul de intrare cu până la 300% sau ajustați fiecare jucător separat până la 200%. Dacă sunetul se întrerupe, încercați să măriți tamponul de la 30 la 50 de milisecunde.

Alăturați-vă aceleiași lumi, stați la câțiva metri unul de celălalt și așteptați ca Steam să se conecteze. Vorbește pe rând. Deschiderea meniului, tastarea în chat sau trecerea la o altă fereastră oprește transmiterea.

## Apeluri și confidențialitate

Țineți apăsată tasta de apel pentru a vorbi cu toți utilizatorii de mod conectați timp de până la 10 secunde. Eliberați pentru a opri. Așteptați 60 de secunde de la începutul apelului înainte de a apăsa din nou.

Apelurile vă partajează coordonatele aproximative în pași de 8 metri, chiar dacă poziția dvs. este ascunsă pe hartă. Pachetele de vorbire normale nu conțin coordonate. Dezactivarea microfonului blochează și apelurile.

Vocea este trimisă direct între jucători prin Steam. Diagnosticarea locală înregistrează timpii, nivelurile și distanțele fără înregistrarea audio. Păstrați configurația privată deoarece conține identificatori Steam. Pentru a dezactiva înregistrarea, setați:

```ini
[Diagnostics]
Enabled = false
```

## Server dedicat (opțional, experimental)

Instalați același pachet cu BepInEx pe server pentru a stabili reguli comune. Porniți serverul o dată, opriți-l, editați fișierul de configurare și reporniți-l. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Serverul poate limita raza de acțiune între 3 și 60 de metri. Următoarea setare dezactivează apelurile pentru toată lumea: `AllowShout = false`

Clienții compatibili aplică aceste reguli fără a modifica setările lor salvate. Clienții mai vechi sau modificați le pot ignora. Regulile serverului au fost testate doar cu conexiuni simulate.

## Configurare și depanare

Ieșiți din joc înainte de a edita acest fișier. Următoarele valori sunt valorile implicite pentru noile profiluri. `BepInEx/config/salty.proximitychat.cfg`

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

Primii trei metri sunt la volum maxim. Se aplică intervalul mai scurt ales de jucător sau de server. Sunetul se estompează până la tăcere la acea distanță.

Câștigul microfonului este implicit de 400%. Nivelarea automată acționează înainte de codificare și se aplică și apelurilor. Contorul și calibrarea folosesc nivelul înainte de corecția automată.

Bufferul de sunet poate fi setat de la 10 la 80 de milisecunde în pași de 10. Modificările au efect atunci când următoarea sursă audio pornește după o pauză de mai mult de o secundă.

Piatra blochează mai mult sunet decât lemnul. Reduceți înfundarea peretelui pentru a auzi vocile mai clar. La zero, detectarea obstacolelor este dezactivată. O barieră solidă ascunde marcatorul deasupra difuzorului.

Reflecțiile sunt cele mai puternice în interior și sub pământ. Setarea reflexiilor la zero nu dezactivează ecoul separat pentru apeluri. Sub apă, frecvențele înalte sunt atenuate.

Distanța se măsoară de la caracterul tău. Dacă ambele părți sună la fel în testul stereo, verificați dacă audio mono este activat în sistemul sau căștile dvs.

## Diagnosticare locală

Testați cu doi jucători folosind aceeași versiune de mod. Așteptați zece secunde, vorbiți în liniște și normal, apoi comparați o ușă deschisă și o ușă închisă la aceeași distanță. Notați ora oricăror întreruperi.

Ieșiți din joc în mod normal și salvați întregul folder de sesiune de pe fiecare computer. Se păstrează ultimele cinci sesiuni. Căutați fișierele rezumate și evenimente în acest folder: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Dacă folderul lipsește, verificați următorul jurnal pentru erori de încărcare. Acest jurnal poate conține date personale. `BepInEx/LogOutput.log`

Pentru a compara două sesiuni din același test, rulați această comandă în directorul sursă cu Python 3.9 sau o versiune ulterioară. Înlocuiți ultimele două argumente cu folderele de sesiune.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Numerele pachetelor se repetă la fiecare 65536 cadre. Golurile pot fi cauzate de filtrare sau de modificări ale distanței. Steam raportează timpul dus-întors. Măsurătorile se termină la mixerul Unity și nu pot determina întârzierea exactă de la microfon la căști.

## Construire de la sursă

Pe Linux, instalați următoarele instrumente și utilizați comenzile de mai jos. Setați cele două variabile de mediu dacă jocul și profilul dvs. folosesc căi diferite. Testele folosesc date simulate.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

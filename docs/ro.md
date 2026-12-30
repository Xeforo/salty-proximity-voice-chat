# SaltyProximityVoiceChat · Română

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalare

Instalați modul pe computerul fiecărui jucător. Utilizați versiunea Steam a Valheim cu jocul încrucișat dezactivat. Jucătorii fără mod se pot alătura, dar nu pot folosi chatul vocal.

Închideți jocul. În r2modman, instalați BepInExPack Valheim și modul. Importați un fișier local `*-Thunderstore.zip` prin **Settings → Import local mod** și porniți jocul cu **Start modded**. Pentru instalarea manuală, instalați mai întâi BepInEx, apoi extrageți `SaltyProximityVoiceChat.zip` în dosarul jocului sau la rădăcina profilului.

Când faceți upgrade, eliminați mai întâi vechiul plugin. Păstrați fișierul de configurare: `BepInEx/config/salty.proximitychat.cfg`

**Interfața urmează limbajul jocului. Microfonul este deschis implicit. Toate sunetele, inclusiv zgomotul de fundal, sunt trimise automat ascultătorilor din apropiere pe o rază de 120 de metri.**

## Taste implicite

- **F8** — Setări de voce
- **F9** — Dezactivați microfonul
- **F10** — Dezactivați sunetul altor jucători
- **V** — Vorbește
- **B** — Chemare în toată lumea · Ține apăsată tasta până la 10 secunde.

Apăsați F8 în lumea jocului. În „Setări control → Taste”, faceți clic pe tasta actuală și apăsați pe cea nouă. Alegeți „Salvați și închideți”.

## Moduri de microfon

- **Ține apăsat** — Țineți tasta în timp ce vorbiți.
- **Comutați** — Apăsați o dată pentru a vorbi și din nou pentru a opri.
- **Activare vocală** — Dacă sunt ascultători în apropiere, transmisia începe când sunetul atinge pragul.
- **Mereu pornit** — Toate sunetele sunt trimise în timp ce ascultătorii sunt în apropiere.

**Microfon → Intrare / Teste** · Alegeți dispozitivul de intrare cu săgețile. Testați-vă microfonul cu căști și reglați câștigul. Testul folosește microfonul chiar și atunci când este dezactivat, dar sunetul rămâne pe computer.

Reglarea automată a volumului sporește vorbirea liniștită și limitează vârfurile. Reduceți câștigul dacă zgomotul de fundal este prea puternic.

**F8 → Microfon → Reducerea zgomotului** · Atenuează zgomotele constante, cum ar fi cel al unui ventilator. Valoare implicită: 60%. Alege 0% pentru dezactivare.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Special** · Izolarea vocii (experimentală). Pornește înregistrarea și citește cu voce tare 6 secunde în liniște. Testează înainte de activare. **Înregistrează o mostră** → **Testează microfonul** → **Doar vocea mea**. Profilul rămâne pe acest computer. Filtrul solicită procesorul, introduce întârziere și poate lăsa să treacă alte voci. `BepInEx/SaltyVoicePrivate/` · **Șterge profilul**.

- **Thunderstore** · `speaker-v1.bin` · După trecerea de la versiunea 0.9.x, înregistrează o mostră nouă. Filtrul nu poate separa vocile persoanelor care vorbesc simultan.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Doar vocea mea** → **Reducerea zgomotului** · **Rigoarea verificării**: 60%

**F8 → Mărimea textului** · − / + · 90–120%

**Calibrează pragul** · Pentru activarea vocală, începeți calibrarea și rămâneți tăcut timp de 2,5 secunde. Ajustați pragul și întârzierea după vorbire, dacă este necesar.

## Sunet și jucători

Dacă amândoi folosiți versiunea 0.9.6 sau una mai nouă, poți vorbi cu jucătorii din apropierea mormântului tău până când reînvii. Microfonul deschis rămâne activ. Apasă F9 pentru a-l opri.

Se aplică cel mai scurt dintre cele două intervale de voce. Vocile se estompează odată cu distanța. Rotiți camera pentru a schimba direcția de ascultare. Pereții, apa și încăperile afectează sunetul.

**Setări audio → Teste → Test stereo cu microfon** · Folosiți căști stereo. În timpul testului stereo, vorbiți continuu. Direcția se schimbă la fiecare două secunde.

**Setări audio / Jucători** · Măriți volumul de intrare cu până la 300% sau ajustați fiecare jucător separat până la 200%. Dacă sunetul se întrerupe, încercați să măriți tamponul de la 30 la 50 de milisecunde.

Alăturați-vă aceleiași lumi, stați la câțiva metri unul de celălalt și așteptați ca Steam să se conecteze. Vorbiți pe rând. Deschiderea meniului, tastarea în chat sau trecerea la o altă fereastră oprește transmiterea.

## Apeluri și confidențialitate

**Chemare în toată lumea** · Țineți apăsată tasta de apel pentru a vorbi cu toți utilizatorii de mod conectați timp de până la 10 secunde. Eliberați pentru a opri. Așteptați 60 de secunde de la începutul apelului înainte de a apăsa din nou.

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
MaxRadius = 240
AllowShout = true
```

`MaxRadius` stabilește o limită de 3–240 m pentru conversația obișnuită. `AllowShout = false` dezactivează trimiterea și primirea chemărilor în toată lumea pe clienții compatibili.

Clienții compatibili aplică aceste reguli fără a modifica setările lor salvate. Clienții mai vechi sau modificați le pot ignora. Regulile serverului au fost testate doar cu conexiuni simulate.

## Configurare și depanare

Ieșiți din joc înainte de a edita acest fișier. Următoarele valori sunt valorile implicite pentru noile profiluri. `BepInEx/config/salty.proximitychat.cfg`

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

În mod implicit, distanța nu atenuează vocea în primii 3 m. Se aplică cea mai mică rază dintre cele alese de cei doi jucători și limita serverului. La acea distanță, vocea nu se mai aude.

Amplificarea microfonului este implicit de 400%. Nivelarea automată acționează înainte de codificare și se aplică și apelurilor. Contorul și calibrarea folosesc nivelul înainte de corecția automată.

Bufferul audio se poate regla între 10 și 80 ms, în pași de 10 ms. Noua valoare se aplică surselor de voce nou create. O sursă de voce obișnuită expiră după o secundă fără pachete.

Piatra atenuează vocea mai mult decât lemnul. Reduceți atenuarea prin pereți pentru a înțelege mai bine vorbirea. La 0%, obstacolele nu sunt verificate. O barieră solidă ascunde marcajul deasupra jucătorului care vorbește.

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

## Compilare din codul-sursă

Pe Linux, instalați următoarele instrumente și utilizați comenzile de mai jos. Setați cele două variabile de mediu dacă jocul și profilul dvs. folosesc căi diferite. Testele folosesc date simulate.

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

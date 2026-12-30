# SaltyProximityVoiceChat · Italiano

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installazione

Installa la mod sul computer di ciascun giocatore. Usa la versione Steam di Valheim con il crossplay disattivato. I giocatori senza mod possono unirsi ma non possono utilizzare la chat vocale.

Chiudi il gioco. Installa BepInExPack Valheim e la mod in r2modman. Importa un `*-Thunderstore.zip` locale con **Settings → Import local mod** e avvia con **Start modded**. Per l’installazione manuale, installa prima BepInEx e poi estrai `SaltyProximityVoiceChat.zip` nella cartella del gioco o nella radice del profilo.

Durante l'aggiornamento, rimuovi prima il vecchio plugin. Conserva il tuo file di configurazione: `BepInEx/config/salty.proximitychat.cfg`

**L'interfaccia segue la lingua del gioco. Il microfono è aperto per impostazione predefinita. Tutti i suoni, incluso il rumore di fondo, vengono inviati automaticamente agli ascoltatori vicini entro 120 metri.**

## Tasti predefiniti

- **F8** — Impostazioni vocali
- **F9** — Microfono muto
- **F10** — Disattiva l'audio degli altri giocatori
- **V** — Parla
- **B** — Richiamo a tutto il mondo · Tieni premuto per un massimo di 10 secondi.

Premi F8 nel mondo di gioco. In «Controlli → Assegnazione tasti», fai clic sul tasto assegnato e premi quello nuovo. Seleziona «Salva e chiudi».

## Modalità del microfono

- **Tieni premuto** — Tieni premuto il tasto mentre parli.
- **Attiva/disattiva** — Premi una volta per parlare e un'altra volta per interrompere.
- **Attivazione vocale** — Con ascoltatori a portata, la trasmissione inizia quando l’ingresso raggiunge la soglia.
- **Sempre attivo** — Tutto l'audio viene inviato mentre gli ascoltatori si trovano nelle vicinanze.

**Microfono → Ingresso / Prove** · Scegli il tuo dispositivo di input con le frecce. Metti alla prova il tuo microfono con le cuffie e regola il guadagno. Il test utilizza il microfono anche se l'audio è disattivato, ma l'audio rimane sul computer.

La regolazione automatica del volume migliora il parlato a bassa voce e limita i picchi. Ridurre il guadagno se il rumore di fondo è troppo forte.

**F8 → Microfono → Riduzione del rumore** · Attenua i rumori costanti, come quello di una ventola. Valore predefinito: 60%. Imposta 0% per disattivarla.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Speciale** · Isolamento vocale (sperimentale). Avvia la registrazione e leggi ad alta voce per 6 secondi in silenzio. Prova prima di attivare. **Registra campione** → **Prova il microfono** → **Solo la mia voce**. Il profilo resta sul computer. Il filtro aumenta il carico della CPU e la latenza e può lasciar passare altre voci. `BepInEx/SaltyVoicePrivate/` · **Elimina profilo**.

- **Thunderstore** · `speaker-v1.bin` · Dopo il passaggio dalla versione 0.9.x, registra un nuovo campione. Il filtro non può separare le voci sovrapposte.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Solo la mia voce** → **Riduzione del rumore** · **Rigore del controllo**: 60%

**F8 → Dimensione testo** · − / + · 90–120%

**Calibra soglia** · Per l'attivazione vocale, avvia la calibrazione e rimani in silenzio per 2,5 secondi. Se necessario, regolare la soglia e il ritardo dopo il parlato.

## Audio e giocatori

Se entrambi usate la versione 0.9.6 o successiva, puoi parlare con i giocatori vicini alla tua tomba fino alla rinascita. Il microfono aperto resta attivo. Premi F9 per silenziarlo.

Si applica la più breve delle due gamme vocali. Le voci svaniscono con la distanza. Girare la fotocamera per cambiare la direzione di ascolto. Pareti, acqua e stanze influenzano il suono.

**Audio → Prove → Prova stereo con microfono** · Usa le cuffie stereo. Durante il test stereo, parla continuamente. La direzione cambia ogni due secondi.

**Audio / Giocatori** · Aumenta il volume in entrata fino al 300% o regola ciascun giocatore separatamente fino al 200%. Se il suono si interrompe, prova ad aumentare il buffer da 30 a 50 millisecondi.

Unisciti allo stesso mondo, resta a qualche metro di distanza e attendi che Steam si connetta. Parlate a turno. L'apertura del menu, la digitazione nella chat o il passaggio ad un'altra finestra interrompe la trasmissione.

## Chiamate e privacy

**Richiamo a tutto il mondo** · Tieni premuto il tasto di chiamata per parlare con tutti gli utenti mod connessi per un massimo di 10 secondi. Rilascia per fermarti. Attendere 60 secondi dall'inizio della chiamata prima di premere nuovamente.

Le chiamate condividono le tue coordinate approssimative a passi di 8 metri anche se la tua posizione è nascosta sulla mappa. I normali pacchetti vocali non contengono coordinate. Disattivando il microfono si bloccano anche le chiamate.

La voce viene inviata direttamente tra i giocatori tramite Steam. La diagnostica locale registra tempi, livelli e distanze senza registrare l'audio. Mantieni la tua configurazione privata perché contiene identificatori di Steam. Per disattivare la diagnostica, imposta:

```ini
[Diagnostics]
Enabled = false
```

## Server dedicato (opzionale, sperimentale)

Installa lo stesso pacchetto con BepInEx sul server per impostare regole comuni. Avvia il server una volta, fermalo, modifica il file di configurazione e riavvialo. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` imposta un limite da 3 a 240 m per la voce di prossimità. `AllowShout = false` disattiva l’invio e la ricezione dei richiami per i client compatibili.

I client compatibili applicano queste regole senza modificare le impostazioni salvate. I client più vecchi o modificati possono ignorarli. Le regole del server sono state testate solo con connessioni simulate.

## Configurazione e risoluzione dei problemi

Esci dal gioco prima di modificare questo file. I seguenti valori sono quelli predefiniti per i nuovi profili. `BepInEx/config/salty.proximitychat.cfg`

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

Per impostazione predefinita, la distanza non attenua la voce nei primi 3 m. Vale la portata minore tra quella dei due giocatori e il limite del server. A quella distanza la voce sfuma fino al silenzio.

Per impostazione predefinita, il guadagno del microfono è del 400%. Il livellamento automatico agisce prima della codifica e si applica anche alle chiamate. Il misuratore e la calibrazione utilizzano il livello prima della correzione automatica.

Il buffer audio va da 10 a 80 ms a passi di 10 ms. Il nuovo valore si applica alle sorgenti vocali create in seguito. Una sorgente di voce normale scade dopo un secondo senza pacchetti.

La pietra attenua la voce più del legno. Riduci l’attenuazione delle pareti per sentire meglio. A 0% gli ostacoli non vengono controllati. Una barriera solida nasconde l’indicatore sopra il giocatore che parla.

I riflessi sono più forti all'interno e nel sottosuolo. L'impostazione delle riflessioni su zero non disabilita l'eco separato per le chiamate. Sott'acqua le alte frequenze vengono attenuate.

La distanza viene misurata dal tuo personaggio. Se entrambi i lati suonano allo stesso modo nel test stereo, controlla se l'audio mono è abilitato nel tuo sistema o nelle cuffie.

## Diagnostica locale

Prova con due giocatori che utilizzano la stessa versione mod. Attendi dieci secondi, parla a bassa voce e normalmente, quindi confronta una porta aperta e una porta chiusa alla stessa distanza. Annotare l'orario delle eventuali interruzioni.

Esci dal gioco normalmente e salva l'intera cartella della sessione da ciascun computer. Vengono conservate le ultime cinque sessioni. Cerca il riepilogo e i file degli eventi in questa cartella: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Se la cartella manca, controlla il seguente registro per eventuali errori di caricamento. Questo registro può contenere dati personali. `BepInEx/LogOutput.log`

Per confrontare due sessioni dello stesso test, esegui questo comando nella directory dei sorgenti con Python 3.9 o successivo. Sostituisci gli ultimi due argomenti con le cartelle della sessione.

```sh
python3 analyze.py SESSION_A SESSION_B
```

I numeri dei pacchetti si ripetono ogni 65536 frame. Gli spazi vuoti possono essere causati da filtraggi o cambiamenti di distanza. Steam riporta il tempo di andata e ritorno. Le misurazioni terminano al mixer Unity e non possono determinare l'esatto ritardo dal microfono alle cuffie.

## Compilazione dal codice sorgente

Su Linux, installa i seguenti strumenti e utilizza i comandi seguenti. Imposta le due variabili di ambiente se il tuo gioco e il tuo profilo utilizzano percorsi diversi. I test utilizzano dati simulati.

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

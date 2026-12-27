# SaltyProximityVoiceChat · Italiano

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installazione

Installa la mod sul computer di ciascun giocatore. Usa la versione Steam di Valheim con il crossplay disattivato. I giocatori senza mod possono unirsi ma non possono utilizzare la chat vocale.

Chiudi il gioco. Installa BepInExPack Valheim e questa mod con r2modman. Per l'installazione manuale, estrai il seguente archivio nella cartella del gioco o del profilo: `SaltyProximityVoiceChat.zip`

Durante l'aggiornamento, rimuovi prima il vecchio plugin. Conserva il tuo file di configurazione: `BepInEx/config/salty.proximitychat.cfg`

**L'interfaccia segue la lingua del gioco. Il microfono è aperto per impostazione predefinita. Tutti i suoni, incluso il rumore di fondo, vengono inviati automaticamente agli ascoltatori vicini entro 60 metri.**

## Chiavi predefinite

- **F8** — Impostazioni vocali
- **F9** — Microfono muto
- **F10** — Disattiva l'audio degli altri giocatori
- **V** — Parla
- **B** — Chiama tutti i giocatori (tieni premuto fino a 10 secondi)

Premere il tasto corrente nella scheda Controlli, quindi premere un nuovo tasto per modificare l'associazione. Salva le modifiche con il pulsante in basso a destra.

## Modalità del microfono

- **Tieni premuto** — Tieni la chiave mentre parli.
- **Attiva/disattiva** — Premi una volta per parlare e un'altra volta per interrompere.
- **Attivazione vocale** — Quando i giocatori si trovano nelle vicinanze, vengono inviati solo i suoni superiori alla soglia.
- **Sempre attivo** — Tutto l'audio viene inviato mentre gli ascoltatori si trovano nelle vicinanze.

Scegli il tuo dispositivo di input con le frecce. Metti alla prova il tuo microfono con le cuffie e regola il guadagno. Il test utilizza il microfono anche se l'audio è disattivato, ma l'audio rimane sul computer.

La regolazione automatica del volume migliora il parlato a bassa voce e limita i picchi. Ridurre il guadagno se il rumore di fondo è troppo forte.

**Imposta la soglia utilizzando il rumore della stanza** · Per l'attivazione vocale, avvia la calibrazione e rimani in silenzio per 2,5 secondi. Se necessario, regolare la soglia e il ritardo dopo il parlato.

## Suono e giocatori

Si applica la più breve delle due gamme vocali. Le voci svaniscono con la distanza. Girare la fotocamera per cambiare la direzione di ascolto. Pareti, acqua e stanze influenzano il suono.

**Prova stereo con microfono** · Usa le cuffie stereo. Durante il test stereo, parla continuamente. La direzione cambia ogni due secondi.

Aumenta il volume in entrata fino al 300% o regola ciascun lettore separatamente fino al 200%. Se il suono si interrompe, prova ad aumentare il buffer da 30 a 50 millisecondi.

Unisciti allo stesso mondo, resta a qualche metro di distanza e attendi che Steam si connetta. A turno si parla. L'apertura del menu, la digitazione nella chat o il passaggio ad un'altra finestra interrompe la trasmissione.

## Chiamate e privacy

Tieni premuto il tasto di chiamata per parlare con tutti gli utenti mod connessi per un massimo di 10 secondi. Rilascia per fermarti. Attendere 60 secondi dall'inizio della chiamata prima di premere nuovamente.

Le chiamate condividono le tue coordinate approssimative a passi di 8 metri anche se la tua posizione è nascosta sulla mappa. I normali pacchetti vocali non contengono coordinate. Disattivando il microfono si bloccano anche le chiamate.

La voce viene inviata direttamente tra i giocatori tramite Steam. La diagnostica locale registra tempi, livelli e distanze senza registrare l'audio. Mantieni la tua configurazione privata perché contiene identificatori di Steam. Per disabilitare la registrazione, impostare:

```ini
[Diagnostics]
Enabled = false
```

## Server dedicato (opzionale, sperimentale)

Installa lo stesso pacchetto con BepInEx sul server per impostare regole comuni. Avvia il server una volta, fermalo, modifica il file di configurazione e riavvialo. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Il server può limitare la portata tra 3 e 60 metri. La seguente impostazione disabilita le chiamate per tutti: `AllowShout = false`

I client compatibili applicano queste regole senza modificare le impostazioni salvate. I client più vecchi o modificati possono ignorarli. Le regole del server sono state testate solo con connessioni simulate.

## Configurazione e risoluzione dei problemi

Esci dal gioco prima di modificare questo file. I seguenti valori sono quelli predefiniti per i nuovi profili. `BepInEx/config/salty.proximitychat.cfg`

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

I primi tre metri sono a tutto volume. Si applica il raggio più breve scelto dal giocatore o dal server. Il suono sfuma nel silenzio a quella distanza.

Per impostazione predefinita, il guadagno del microfono è del 400%. Il livellamento automatico agisce prima della codifica e si applica anche alle chiamate. Il misuratore e la calibrazione utilizzano il livello prima della correzione automatica.

Il buffer audio può essere impostato da 10 a 80 millisecondi in passi di 10. Le modifiche diventano effettive quando viene avviata la sorgente audio successiva dopo una pausa di più di un secondo.

La pietra blocca più il suono del legno. Riduci l'attenuazione del muro per sentire le voci più chiaramente. A zero il rilevamento degli ostacoli è disabilitato. Una barriera solida nasconde l'indicatore sopra l'altoparlante.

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

## Costruire dalla fonte

Su Linux, installa i seguenti strumenti e utilizza i comandi seguenti. Imposta le due variabili di ambiente se il tuo gioco e il tuo profilo utilizzano percorsi diversi. I test utilizzano dati simulati.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

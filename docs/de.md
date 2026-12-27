# SaltyProximityVoiceChat · Deutsch

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installieren Sie den Mod auf dem Computer jedes Spielers. Verwenden Sie die Steam-Version von Valheim mit deaktiviertem Crossplay. Spieler ohne Mod können beitreten, aber keinen Voice-Chat nutzen.

Schließe das Spiel. Installiere BepInExPack Valheim und diesen Mod mit r2modman. Extrahieren Sie für die manuelle Installation das folgende Archiv in Ihren Spiel- oder Profilordner: `SaltyProximityVoiceChat.zip`

Entfernen Sie beim Upgrade zuerst das alte Plugin. Behalten Sie Ihre Konfigurationsdatei: `BepInEx/config/salty.proximitychat.cfg`

**Die Benutzeroberfläche folgt der Spielsprache. Das Mikrofon ist standardmäßig geöffnet. Alle Geräusche, einschließlich Hintergrundgeräusche, werden automatisch an Zuhörer in der Nähe im Umkreis von 60 Metern gesendet.**

## Standardtasten

- **F8** — Sprachchat-Optionen
- **F9** — Mikrofon stumm schalten
- **F10** — Andere Spieler stumm schalten
- **V** — Reden
- **B** — Alle Spieler anrufen (bis zu 10 Sekunden gedrückt halten)

Drücken Sie die aktuelle Taste auf der Registerkarte „Steuerelemente“ und dann eine neue Taste, um die Bindung zu ändern. Speichern Sie Ihre Änderungen mit der Schaltfläche unten rechts.

## Mikrofonmodi

- **Gedrückt halten** — Halten Sie beim Sprechen die Taste gedrückt.
- **Umschalten** — Drücken Sie einmal, um zu sprechen, und erneut, um zu stoppen.
- **Sprachaktivierung** — Wenn Spieler in der Nähe sind, werden nur Töne über dem Schwellenwert gesendet.
- **Immer an** — Alle Audiodaten werden gesendet, während Zuhörer in der Nähe sind.

Wählen Sie mit den Pfeilen Ihr Eingabegerät aus. Testen Sie Ihr Mikrofon mit Kopfhörern und passen Sie die Verstärkung an. Der Test verwendet Ihr Mikrofon auch im stummgeschalteten Zustand, der Ton bleibt jedoch auf Ihrem Computer.

Die automatische Lautstärkeanpassung sorgt für leiseres Sprechen und begrenzt Lautstärkespitzen. Reduzieren Sie die Verstärkung, wenn die Hintergrundgeräusche zu laut sind.

**Legen Sie den Schwellenwert mithilfe von Raumgeräuschen fest** · Starten Sie zur Sprachaktivierung die Kalibrierung und bleiben Sie 2,5 Sekunden lang stumm. Passen Sie bei Bedarf den Schwellenwert und die Verzögerung nach dem Sprechen an.

## Ton und Spieler

Es gilt der kürzere der beiden Stimmbereiche. Stimmen verblassen mit zunehmender Entfernung. Drehen Sie die Kamera, um die Hörrichtung zu ändern. Wände, Wasser und Räume beeinflussen den Klang.

**Stereotest mit Mikrofon** · Verwenden Sie Stereokopfhörer. Sprechen Sie während des Stereotests kontinuierlich. Die Richtung ändert sich alle zwei Sekunden.

Erhöhen Sie die Eingangslautstärke um bis zu 300 % oder passen Sie jeden Player separat bis zu 200 % an. Wenn der Ton unterbrochen wird, versuchen Sie, den Puffer von 30 auf 50 Millisekunden zu erhöhen.

Treten Sie in die gleiche Welt ein, stellen Sie sich ein paar Meter voneinander entfernt und warten Sie, bis Steam eine Verbindung herstellt. Sprechen Sie abwechselnd. Das Öffnen des Menüs, das Eingeben von Text im Chat oder der Wechsel in ein anderes Fenster stoppt die Übertragung.

## Anrufe und Privatsphäre

Halten Sie die Anruftaste gedrückt, um bis zu 10 Sekunden lang mit allen verbundenen Mod-Benutzern zu sprechen. Zum Stoppen loslassen. Warten Sie 60 Sekunden nach Beginn des Anrufs, bevor Sie erneut drücken.

Anrufe teilen Ihre ungefähren Koordinaten in Schritten von 8 Metern mit, auch wenn Ihre Position auf der Karte verborgen ist. Normale Sprachpakete enthalten keine Koordinaten. Auch das Stummschalten des Mikrofons blockiert Anrufe.

Die Sprachübertragung erfolgt direkt zwischen Spielern über Steam. Die lokale Diagnose protokolliert Zeitangaben, Pegel und Distanzen ohne Audioaufzeichnung. Halten Sie Ihre Konfiguration privat, da sie Steam-Kennungen enthält. Um die Protokollierung zu deaktivieren, legen Sie Folgendes fest:

```ini
[Diagnostics]
Enabled = false
```

## Dedizierter Server (optional, experimentell)

Installieren Sie dasselbe Paket mit BepInEx auf dem Server, um gemeinsame Regeln festzulegen. Starten Sie den Server einmal, stoppen Sie ihn, bearbeiten Sie die Konfigurationsdatei und starten Sie ihn neu. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Der Server kann die Reichweite auf 3 bis 60 Meter begrenzen. Die folgende Einstellung deaktiviert Anrufe für alle: `AllowShout = false`

Kompatible Clients wenden diese Regeln an, ohne ihre gespeicherten Einstellungen zu ändern. Ältere oder geänderte Clients können sie ignorieren. Serverregeln wurden nur mit simulierten Verbindungen getestet.

## Konfiguration und Fehlerbehebung

Beenden Sie das Spiel, bevor Sie diese Datei bearbeiten. Die folgenden Werte sind die Standardwerte für neue Profile. `BepInEx/config/salty.proximitychat.cfg`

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

Die ersten drei Meter sind auf voller Lautstärke. Es gilt die vom Spieler oder Server gewählte kürzere Reichweite. In dieser Entfernung verstummt das Geräusch.

Die Mikrofonverstärkung beträgt standardmäßig 400 %. Die automatische Nivellierung erfolgt vor der Kodierung und gilt auch für Aufrufe. Das Messgerät und die Kalibrierung verwenden den Füllstand vor der automatischen Korrektur.

Der Tonpuffer kann in 10er-Schritten von 10 bis 80 Millisekunden eingestellt werden. Änderungen werden wirksam, wenn nach einer Pause von mehr als einer Sekunde die nächste Audioquelle startet.

Stein blockiert mehr Schall als Holz. Reduzieren Sie die Wanddämpfung, um Stimmen klarer zu hören. Bei Null ist die Hinderniserkennung deaktiviert. Eine solide Barriere verdeckt die Markierung über dem Lautsprecher.

Reflexionen sind in Innenräumen und unter der Erde am stärksten. Wenn Sie die Reflexionen auf Null setzen, wird das separate Echo für Anrufe nicht deaktiviert. Unter Wasser werden hohe Frequenzen gedämpft.

Die Entfernung wird von Ihrem Charakter aus gemessen. Wenn beim Stereotest beide Seiten gleich klingen, prüfen Sie, ob Mono-Audio in Ihrem System oder Headset aktiviert ist.

## Lokale Diagnose

Testen Sie mit zwei Spielern, die dieselbe Mod-Version verwenden. Warten Sie zehn Sekunden, sprechen Sie leise und normal und vergleichen Sie dann eine offene und eine geschlossene Tür im gleichen Abstand. Beachten Sie den Zeitpunkt etwaiger Unterbrechungen.

Beenden Sie das Spiel normal und speichern Sie den gesamten Sitzungsordner von jedem Computer. Die letzten fünf Sitzungen bleiben erhalten. Suchen Sie in diesem Ordner nach den Zusammenfassungs- und Ereignisdateien: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Wenn der Ordner fehlt, überprüfen Sie das folgende Protokoll auf Ladefehler. Dieses Protokoll kann personenbezogene Daten enthalten. `BepInEx/LogOutput.log`

Um zwei Sitzungen desselben Tests zu vergleichen, führen Sie diesen Befehl im Quellverzeichnis mit Python 3.9 oder höher aus. Ersetzen Sie die letzten beiden Argumente durch die Sitzungsordner.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Die Paketnummern wiederholen sich alle 65536 Frames. Lücken können durch Filterung oder Abstandsänderungen entstehen. Steam meldet die Hin- und Rücklaufzeit. Die Messungen enden am Unity-Mischpult und können die genaue Verzögerung vom Mikrofon zum Kopfhörer nicht ermitteln.

## Aus dem Quellcode kompilieren

Installieren Sie unter Linux die folgenden Tools und verwenden Sie die folgenden Befehle. Legen Sie die beiden Umgebungsvariablen fest, wenn Ihr Spiel und Ihr Profil unterschiedliche Pfade verwenden. Die Tests verwenden simulierte Daten.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

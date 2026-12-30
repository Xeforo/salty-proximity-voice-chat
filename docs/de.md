# SaltyProximityVoiceChat · Deutsch

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installieren Sie den Mod auf dem Computer jedes Spielers. Verwenden Sie die Steam-Version von Valheim mit deaktiviertem Crossplay. Spieler ohne Mod können beitreten, aber keinen Voice-Chat nutzen.

Schließen Sie das Spiel. Installieren Sie BepInExPack Valheim und den Mod in r2modman. Lokale `*-Thunderstore.zip`-Pakete importieren Sie über **Settings → Import local mod**. Starten Sie über **Start modded**. Bei manueller Installation erst BepInEx installieren und anschließend `SaltyProximityVoiceChat.zip` im Spiel- oder Profilordner entpacken.

Entfernen Sie beim Upgrade zuerst das alte Plugin. Behalten Sie Ihre Konfigurationsdatei: `BepInEx/config/salty.proximitychat.cfg`

**Die Benutzeroberfläche folgt der Spielsprache. Das Mikrofon ist standardmäßig geöffnet. Alle Geräusche, einschließlich Hintergrundgeräusche, werden automatisch an Zuhörer in der Nähe im Umkreis von 120 Metern gesendet.**

## Standardtasten

- **F8** — Sprachchat-Optionen
- **F9** — Mikrofon stumm schalten
- **F10** — Andere Spieler stumm schalten
- **V** — Reden
- **B** — Weltruf · Für einen Weltruf bis zu 10 Sekunden gedrückt halten.

Drücken Sie F8 in der Spielwelt. Klicken Sie unter „Steuerung → Tastenbelegung“ auf die aktuelle Belegung und drücken Sie die neue Taste. Wählen Sie „Speichern und schließen“.

## Mikrofonmodi

- **Gedrückt halten** — Halten Sie beim Sprechen die Taste gedrückt.
- **Umschalten** — Drücken Sie einmal, um zu sprechen, und erneut, um zu stoppen.
- **Sprachaktivierung** — Sind Zuhörer in Reichweite, beginnt die Übertragung beim Erreichen der Schwelle.
- **Immer an** — Alle Audiodaten werden gesendet, während Zuhörer in der Nähe sind.

**Mikrofon → Eingabe / Tests** · Wählen Sie mit den Pfeilen Ihr Eingabegerät aus. Testen Sie Ihr Mikrofon mit Kopfhörern und passen Sie die Verstärkung an. Der Test verwendet Ihr Mikrofon auch im stummgeschalteten Zustand, der Ton bleibt jedoch auf Ihrem Computer.

Die automatische Lautstärkeanpassung verstärkt leise Sprache und begrenzt Lautstärkespitzen. Reduzieren Sie die Verstärkung, wenn die Hintergrundgeräusche zu laut sind.

**F8 → Mikrofon → Rauschunterdrückung** · Dämpft gleichmäßige Hintergrundgeräusche wie Lüfterrauschen. Standard: 60 %. Mit 0 % deaktivieren.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Spezial** · Stimmisolation (experimentell). Starte die Aufnahme und lies in Ruhe 6 Sekunden laut vor. Teste das Ergebnis vor dem Einschalten. **Stimmprobe aufnehmen** → **Mikrofon testen** → **Nur meine Stimme**. Das Profil bleibt auf diesem Computer. Der Filter erhöht CPU-Last und Verzögerung und kann fremde Stimmen durchlassen. `BepInEx/SaltyVoicePrivate/` · **Profil löschen**.

- **Thunderstore** · `speaker-v1.bin` · Nimm nach dem Wechsel von 0.9.x eine neue Stimmprobe auf. Der Filter kann gleichzeitig sprechende Personen nicht voneinander trennen.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Nur meine Stimme** → **Rauschunterdrückung** · **Erkennungsstrenge**: 60%

**F8 → Textgröße** · − / + · 90–120%

**Schwelle kalibrieren** · Starten Sie zur Sprachaktivierung die Kalibrierung und bleiben Sie 2,5 Sekunden lang stumm. Passen Sie bei Bedarf den Schwellenwert und die Verzögerung nach dem Sprechen an.

## Ton und Spieler

Ab Version 0.9.6 auf beiden PCs kannst du bis zum Wiedereinstieg mit Spielern in der Nähe deines Grabs sprechen. Ein offenes Mikrofon bleibt aktiv. Mit F9 schaltest du es stumm.

Es gilt der kürzere der beiden Stimmbereiche. Stimmen verblassen mit zunehmender Entfernung. Drehen Sie die Kamera, um die Hörrichtung zu ändern. Wände, Wasser und Räume beeinflussen den Klang.

**Audio → Tests → Stereotest mit Mikrofon** · Verwenden Sie Stereokopfhörer. Sprechen Sie während des Stereotests kontinuierlich. Die Richtung ändert sich alle zwei Sekunden.

**Audio / Spieler** · Erhöhen Sie die Eingangslautstärke um bis zu 300 % oder passen Sie jeden Player separat bis zu 200 % an. Wenn der Ton unterbrochen wird, versuchen Sie, den Puffer von 30 auf 50 Millisekunden zu erhöhen.

Treten Sie in die gleiche Welt ein, stellen Sie sich ein paar Meter voneinander entfernt und warten Sie, bis Steam eine Verbindung herstellt. Sprechen Sie abwechselnd. Das Öffnen des Menüs, das Eingeben von Text im Chat oder der Wechsel in ein anderes Fenster stoppt die Übertragung.

## Anrufe und Privatsphäre

**Weltruf** · Halten Sie die Anruftaste gedrückt, um bis zu 10 Sekunden lang mit allen verbundenen Mod-Benutzern zu sprechen. Zum Stoppen loslassen. Warten Sie 60 Sekunden nach Beginn des Anrufs, bevor Sie erneut drücken.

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
MaxRadius = 240
AllowShout = true
```

`MaxRadius` setzt eine Obergrenze von 3–240 m für normale Gespräche. `AllowShout = false` deaktiviert das Senden und Empfangen von Weltrufen bei kompatiblen Clients.

Kompatible Clients wenden diese Regeln an, ohne ihre gespeicherten Einstellungen zu ändern. Ältere oder geänderte Clients können sie ignorieren. Serverregeln wurden nur mit simulierten Verbindungen getestet.

## Konfiguration und Fehlerbehebung

Beenden Sie das Spiel, bevor Sie diese Datei bearbeiten. Die folgenden Werte sind die Standardwerte für neue Profile. `BepInEx/config/salty.proximitychat.cfg`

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

Standardmäßig wird der Ton auf den ersten 3 m nicht durch Entfernung gedämpft. Es gilt die kleinste Reichweite aus den Einstellungen beider Spieler und dem Serverlimit. An dieser Grenze verstummt die Stimme.

Die Mikrofonverstärkung beträgt standardmäßig 400 %. Die automatische Nivellierung erfolgt vor der Kodierung und gilt auch für Aufrufe. Das Messgerät und die Kalibrierung verwenden den Pegel vor der automatischen Korrektur.

Der Audiopuffer lässt sich in 10-ms-Schritten von 10 bis 80 ms einstellen. Neue Werte gelten für neu angelegte Sprachquellen. Eine Quelle für normale Gespräche wird nach einer Sekunde ohne Pakete entfernt.

Stein dämpft Stimmen stärker als Holz. Verringern Sie die Dämpfung durch Wände für bessere Verständlichkeit. Bei 0 % werden Hindernisse nicht geprüft. Ein massives Hindernis verdeckt die Markierung über dem sprechenden Spieler.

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

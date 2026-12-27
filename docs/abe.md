# SaltyProximityVoiceChat · Alnôbaôdwawôgan

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Môja · Valheim — Installation

Azitta pazgo · Steam · Crossplay: ôda — Install the mod on each player's computer. Use the Steam version of Valheim with crossplay turned off. Players without the mod can join but cannot use voice chat.

Akwi Valheim · r2modman → BepInExPack Valheim → SaltyProximityVoiceChat — Close the game. Install BepInExPack Valheim and this mod with r2modman. For manual installation, extract the following archive into your game or profile folder: `SaltyProximityVoiceChat.zip`

Azwatôzik · .cfg — When upgrading, remove the old plugin first. Keep your configuration file: `BepInEx/config/salty.proximitychat.cfg`

**Mic · Askami → Pasojiwi ≤ 60 m — The interface follows the game language. The microphone is open by default. All sounds, including background noise, are sent automatically to nearby listeners within 60 metres.**

## Patnesal — Default keys

- **F8** — Klolômek · Azwatôzik
- **F9** — Mic · Chigabi
- **F10** — Akwi tbestawa
- **V** — Klozi
- **B** — Saskwawôgan · Azitta pazgo · Kagalna 10 s

Alimôjahazik → Patnes → Pildowi patnes → Dagwagwto — Press the current key in the controls tab, then press a new key to change the binding. Save your changes with the button at the bottom right.

## Mic · Klozimek — Microphone modes

- **Kagalna** — Kagalna patnes · Klozi
- **Môja / Akwi** — Patnes: klozi · Mina: akwi
- **Klozimek** — Pasojiwi · Klozimek > dB
- **Askami** — Pasojiwi · Askami: alkwazik

Mic → Kwagwatsido → Klozi · Ôda Steam — Choose your input device with the arrows. Test your microphone with headphones and adjust the gain. The test uses your microphone even when muted, but the sound stays on your computer.

Mic ± · Piwôdwa — Automatic volume adjustment boosts quiet speech and limits peaks. Reduce the gain if background noise is too loud.

**Alômsagw · Kwagwatsido dB** · Alômsagw → Chigabi 2.5 s → dB — For voice activation, start calibration and stay silent for 2.5 seconds. Adjust the threshold and the delay after speech if needed.

## Alkwazik · Wskitgamigwinnowak — Sound and players

Wagôlosen · Nebi · Alômigwôma → Alkwazik — The shorter of the two voice ranges applies. Voices fade with distance. Turn the camera to change the listening direction. Walls, water and rooms affect the sound.

**Kwagwatsido mic · Stereo** · Klozi · Tbestamasi · Pôjiwi → Nikôniwi → Alnakaiwi → Wazwawi — Use stereo headphones. During the stereo test, speak continuously. The direction changes every two seconds.

Alkwazik ≤ 300% · Azitta pazgo ≤ 200% · 30 → 50 ms — Increase incoming volume up to 300% or adjust each player separately up to 200%. If sound breaks up, try increasing the buffer from 30 to 50 milliseconds.

Pasojiwi · Skawi · Klozi · Tbestawa — Join the same world, stand a few metres apart and wait for Steam to connect. Take turns speaking. Opening the menu, typing in chat or switching to another window stops transmission.

## Saskwawôgan · Kôjiwi — Calls and privacy

Kagalna ≤ 10 s → Skawi 60 s → Mina — Hold the call key to speak to all connected mod users for up to 10 seconds. Release to stop. Wait 60 seconds from the start of the call before pressing again.

Saskwawôgan → Aki (x,y,z) ±8 m · Agwanigen! · Klolômek → Ôda (x,y,z) — Calls share your approximate coordinates in steps of 8 metres even if your position is hidden on the map. Normal speech packets contain no coordinates. Muting the microphone also blocks calls.

Steam · Ôda awighôzik: alkwazik · .cfg: Steam ID · Kôjiwi! — Voice is sent directly between players via Steam. Local diagnostics log timings, levels and distances without recording audio. Keep your configuration private because it contains Steam identifiers. To disable logging, set:

```ini
[Diagnostics]
Enabled = false
```

## Adalmôwhlômek · Kwagwatsido — Dedicated server (optional, experimental)

Môja → Akwi → Azwatôzik → Mina môja — Install the same package with BepInEx on the server to set common rules. Start the server once, stop it, edit the configuration file and restart it. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

3–60 m · Ôda saskwawôgan — The server can limit the range to between 3 and 60 metres. The following setting disables calls for everyone: `AllowShout = false`

Adalmôwhlômek · Kwagwatsido — Compatible clients apply these rules without changing their saved settings. Older or modified clients can ignore them. Server rules have only been tested with simulated connections.

## Configuration and troubleshooting

Exit the game before editing this file. The following values are the defaults for new profiles. `BepInEx/config/salty.proximitychat.cfg`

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

The first three metres are at full volume. The shorter range chosen by either player or the server applies. The sound fades to silence at that distance.

The microphone gain is 400% by default. Automatic levelling acts before encoding and also applies to calls. The meter and calibration use the level before automatic correction.

The sound buffer can be set from 10 to 80 milliseconds in steps of 10. Changes take effect when the next audio source starts after a pause of more than one second.

Stone blocks more sound than wood. Reduce wall muffling to hear voices more clearly. At zero, obstacle detection is disabled. A solid barrier hides the marker above the speaker.

Reflections are strongest indoors and underground. Setting reflections to zero does not disable the separate echo for calls. Underwater, high frequencies are attenuated.

Distance is measured from your character. If both sides sound the same in the stereo test, check whether mono audio is enabled in your system or headset.

## Local diagnostics

Test with two players using the same mod version. Wait ten seconds, speak quietly and normally, then compare an open door and a closed door at the same distance. Note the time of any interruptions.

Exit the game normally and save the entire session folder from each computer. The last five sessions are kept. Look for the summary and event files in this folder: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

If the folder is missing, check the following log for loading errors. This log may contain personal data. `BepInEx/LogOutput.log`

To compare two sessions from the same test, run this command in the source directory with Python 3.9 or later. Replace the last two arguments with the session folders.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Packet numbers repeat every 65536 frames. Gaps can be caused by filtering or changes in distance. Steam reports round trip time. The measurements end at the Unity mixer and cannot determine the exact delay from microphone to headphones.

## Building from source

On Linux, install the following tools and use the commands below. Set the two environment variables if your game and profile use different paths. The tests use simulated data.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

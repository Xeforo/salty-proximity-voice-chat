# SaltyProximityVoiceChat · Alnôbaôdwawôgan

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

The short Western Abenaki labels are experimental. The English text explains what the controls do. [Terminology reference](https://mfw.us/blog/wp-content/uploads/2021/04/0320Dictionary.pdf).

## Môja · Valheim — Installation

Azitta pazgo · Steam · Crossplay: ôda — Install the mod on each player's computer. Use the Steam version of Valheim with crossplay turned off. Players without the mod can join but cannot use voice chat.

Akwi Valheim · r2modman → BepInExPack Valheim → SaltyProximityVoiceChat — Close the game. In r2modman, install BepInExPack Valheim, then install the mod from the catalogue or import the `*-Thunderstore.zip` package through **Settings → Import local mod**. Use **Start modded**. For a manual installation, install BepInEx first, then extract `SaltyProximityVoiceChat.zip` into the game directory or the modded profile root.

Azwatôzik · .cfg — When upgrading, remove the old plugin first. Keep your configuration file: `BepInEx/config/salty.proximitychat.cfg`

**Mic · Askami → Pasojiwi ≤ 120 m — The interface follows the game language. The microphone is open by default. All sounds, including background noise, are sent automatically to nearby listeners within 120 metres.**

## Patnesal — Default keys

- **F8** — Klolômek · Azwatôzik — Voice settings in a world
- **F9** — Mic · Chigabi — Mute microphone
- **F10** — Akwi tbestawa — Mute incoming voices
- **V** — Klozi — Talk or toggle
- **B** — Saskwawôgan · Kagalna 10 s — Hold to call for up to 10 seconds

Alimôjahazik → Patnes → Pildowi patnes → Dagwagwto — Press F8 in a world. In the key bindings section, click the current binding and press the new key. Save and close with the bottom-right button.

## Mic · Klozimek — Microphone modes

- **Kagalna** — Kagalna patnes · Klozi — Hold the key to talk.
- **Môja / Akwi** — Patnes: klozi · Mina: akwi — Press once to send, then again to stop.
- **Klozimek** — Pasojiwi · Klozimek > dB — With listeners in range, sending starts when input reaches the threshold.
- **Askami** — Pasojiwi · Askami: alkwazik — Sends all microphone audio while listeners are in range.

Mic → Kwagwatsido → Klozi · Ôda Steam — Choose your input device with the arrows. Test your microphone with headphones and adjust the gain. The test uses your microphone even when muted, but the sound stays on your computer.

Mic ± · Piwôdwa — Automatic volume adjustment boosts quiet speech and limits peaks. Reduce the gain if background noise is too loud.

**F8 → Mic → Noise filter** · Reduces steady background noise such as a fan. Default: 60%. Set to 0% to turn it off.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Special** · Voice isolation (experimental). Select Record sample and read aloud for 6 seconds in a quiet room. Test before enabling. **Record sample** → **Kwagwatsido mic** → **Only my voice**. The profile stays on this computer. The filter uses extra CPU, adds delay and may let other voices through. `BepInEx/SaltyVoicePrivate/` · **Delete profile**.

- **Thunderstore** · `speaker-v1.bin` · Record a new sample after switching from 0.9.x. The filter cannot separate voices that overlap.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Only my voice** → **Noise filter** · **Verification strictness**: 60%

**F8 → Text size** · − / + · 90–120%

**Alômsagw · dB** · Alômsagw → Chigabi 2.5 s → dB — For voice activation, start calibration and stay silent for 2.5 seconds. Adjust the threshold and the delay after speech if needed.

## Alkwazik · Wskitgamigwinnowak — Sound and players

With 0.9.6 or later on both PCs, you can talk to players near your grave until you respawn. An open mic stays active around listeners. Press F9 to mute it.

Wagôlosen · Nebi · Alômigwôma → Alkwazik — The smallest of both players’ ranges and the server limit applies. Voices fade with distance. Turn the camera to change the listening direction. Walls, water and rooms affect the sound.

**Kwagwatsido mic · Stereo** · Klozi · Tbestamasi · Pôjiwi → Nikôniwi → Alnakaiwi → Wazwawi — Use stereo headphones. During the stereo test, speak continuously. The direction changes every two seconds.

Alkwazik ≤ 300% · Azitta pazgo ≤ 200% · 30 → 50 ms — Increase incoming volume up to 300% or adjust each player separately up to 200%. If sound breaks up, try increasing the buffer from 30 to 50 milliseconds.

Pasojiwi · Skawi · Klozi · Tbestawa — Join the same world, stand a few metres apart and wait for Steam to connect. Take turns speaking. Opening the menu, typing in chat or switching to another window stops transmission.

## Saskwawôgan · Kôjiwi — Calls and privacy

Kagalna ≤ 10 s → Skawi 60 s → Mina — Hold the call key to speak to all connected mod users for up to 10 seconds. Release to stop. Wait 60 seconds from the start of the call before pressing again.

Saskwawôgan → Aki (x,y,z) 8 m · Agwanigen! · Klolômek → Ôda (x,y,z) — Calls share your approximate coordinates in steps of 8 metres even if your position is hidden on the map. Normal speech packets contain no coordinates. Muting the microphone also blocks calls.

Steam · Ôda awighôzik: alkwazik · .cfg: Steam ID · Kôjiwi! — Voice is sent directly between players via Steam. Local diagnostics log timings, levels and distances without recording audio. Keep your configuration private because it contains Steam identifiers. To disable logging, set:

```ini
[Diagnostics]
Enabled = false
```

## Adalmôwhlômek · Kwagwatsido — Dedicated server (optional, experimental)

Môja → Akwi → Azwatôzik → Mina môja — Install the same package with BepInEx on the server to set common rules. Start the server once, stop it, edit the configuration file and restart it. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

3–240 m · Ôda saskwawôgan — The server can limit the range to between 3 and 240 metres. `AllowShout = false` disables sending and receiving calls for compatible clients.

Adalmôwhlômek · Kwagwatsido — Compatible clients apply these rules without changing their saved settings. Older or modified clients can ignore them. Server rules have only been tested with simulated connections.

## Configuration and troubleshooting

Exit the game before editing this file. The following values are the defaults for new profiles. `BepInEx/config/salty.proximitychat.cfg`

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

By default, distance does not reduce volume within the first 3 m. The smallest of the two players’ ranges and the server limit applies. The voice fades to silence at that boundary.

The microphone gain is 400% by default. Automatic levelling acts before encoding and also applies to calls. The meter and calibration use the level before automatic correction.

The audio buffer can be set from 10 to 80 ms in steps of 10 ms. Existing streams keep their initial setting. The new value applies when a voice source is next created; an ordinary voice source expires after one second without packets.

Stone muffles speech more than wood. Reduce wall muffling for clearer speech. At 0%, the mod skips obstacle checks. A solid barrier can hide the marker above the player who is speaking.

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

Run the commands below from the project directory on Linux. `./build.sh` uses the normal Steam path and the r2modman **Default** profile unless you override them. The tests use simulated data outside Unity.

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

# SaltyProximityVoiceChat · English

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Install the mod on each player's computer. Use the Steam version of Valheim with crossplay turned off. Players without the mod can join but cannot use voice chat.

Close the game. In r2modman, install BepInExPack Valheim, then install the mod from the catalogue or import the `*-Thunderstore.zip` package through **Settings → Import local mod**. Use **Start modded**. For a manual installation, install BepInEx first, then extract `SaltyProximityVoiceChat.zip` into the game directory or the modded profile root.

Keep `BepInEx/config/salty.proximitychat.cfg` when upgrading. Delete the old mod folder from `BepInEx/plugins`, including any copy named `SaltyProximityChat`, to clear obsolete libraries and models. Install only one edition.

**The interface follows Valheim’s language. The microphone is open by default:** it sends microphone audio, including background noise, when a compatible player is in range (up to 120 m by default). Press **F9** to stop transmitting.

## Default keys

- **F8** — Voice settings
- **F9** — Mute microphone
- **F10** — Mute incoming voices
- **V** — Talk / toggle
- **B** — World call · Hold to call for up to 10 seconds.

Open the panel in a world with **F8** or choose **Voice chat** in the pause menu. In **Controls → Key bindings**, click the current binding and press the new key or mouse button. Click **Save and close** to return to the game. Closing the panel with **F8** or **Esc** also saves changes.

## Microphone modes

- **Push to talk** — Hold the key while speaking.
- **Press to toggle** — Press once to talk and again to stop.
- **Voice activation** — With listeners in range, sending starts when the input reaches the threshold.
- **Open mic** — All microphone audio, including background noise, is sent while listeners are in range.

**Microphone → Input / Tests** · Choose your input device with the arrows. Test your microphone with headphones and adjust the gain. The test uses your microphone even when muted, but the sound stays on your computer.

Automatic volume adjustment boosts quiet speech and limits peaks. Reduce the gain if background noise is too loud.

**F8 → Microphone → Noise suppression** · Reduces steady background noise, especially during pauses, and softens some keyboard clicks. Default: 60%. Set to 0% to turn it off.

Thunderstore uses the built-in spectral filter (5 ms). The full manual archive also offers **RNNoise** (default, 20 ms) on Windows/Proton and Linux x86-64. Uncheck it for the spectral filter. A disabled checkbox indicates fallback to that filter. Recalibrate voice activation after changing filters.

**F8 → Special → Only my voice** (experimental, off by default). Select **Record sample** and speak naturally for 6 seconds in a quiet room. A successful recording replaces the profile. Use **Test microphone** with headphones before enabling. The local test on this tab always uses isolation. Start at 60% strictness and lower it if you lose words. Both editions identify the speaker locally before applying noise suppression.

- **Thunderstore** (`*-Thunderstore.zip`): record a new sample after switching from 0.9.x or the full edition. The filter compares pitch and timbre with `speaker-v1.bin` and uses 80 ms of lookahead. It can reduce other speakers during pauses but cannot separate overlapping voices. At 0% it uses the most permissive matching threshold.
- **Full manual archive** (`SaltyProximityVoiceChat.zip`): keep the `Focus` folder next to the mod DLL. VoxLock separates voices with 24 ms of model delay. CAM++ verifies the speaker over multiple windows. At 0% strictness only CAM++ is disabled. Your old `voice-v1.bin` still works. Record again to let verification use more of your sample.

Both editions process 40 ms blocks, increasing CPU use and delay. Isolation applies to world calls too. It can miss words or pass other voices. With isolation enabled, a missing or invalid profile or filter failure blocks transmission. Record again or turn off isolation to resume. **Delete profile** removes only this edition’s file in `BepInEx/SaltyVoicePrivate/`. Keep the entire folder private. It contains unencrypted voice features. No raw recording is saved.

**F8 → Text size** · − / + · 90–120%

**Calibrate threshold** measures 2.5 seconds of background noise. Stay quiet until the result appears. To change how early transmission starts or how long it continues after speech, adjust **Activation threshold** and **Voice activation hold time** under **Transmission**.

## Audio and players

**After death** you can talk to and hear players near the spot where you died until you respawn. Both players need 0.9.6 or later. Your open mic stays active around listeners. Press **F9** to mute it. The usual range and server limits apply. If the area unloads, the mod uses the last known positions while peers confirm proximity. Players who never loaded the death location may miss the conversation. Respawning moves voice back to your character.

The smallest of both players’ ranges and the server limit applies. Distance is measured from your character; left and right follow the camera. Walls, water and rooms affect how voices sound.

Under **Audio → Tests**, wear stereo headphones and start **Stereo test**. Keep speaking as the sound moves left, front, right and back every two seconds. If the channels sound the same, check your system or headset’s mono audio setting. Switching tabs, closing the panel or losing window focus stops the test.

**Audio → Playback** controls overall incoming volume (0–300%). In **Players**, set each player’s volume (0–200%) or mute them. Distance can be unknown if the character is not loaded. Voice connection status indicates that the mod recently heard from a compatible peer. It does not confirm that the peer can hear you. If voices break up, try 50 ms instead of 30 ms under **Audio → Advanced → Audio buffer**.

Join the same world, stand a few metres apart and wait for voice chat to connect. Take turns speaking. Transmission pauses while the game loses focus or while the pause menu, chat input or console is open. In **Controls → Display**, you can hide the voice status indicator or speaker markers separately. An active world call is shown even with the indicator disabled.

## Calls and privacy

**World call** · Hold the call key to speak to all connected mod users for up to 10 seconds. Release to stop. Wait 60 seconds from the start of the call before pressing again.

Calls share your approximate coordinates in steps of 8 metres even if your position is hidden on the map. Normal speech packets contain no coordinates. Muting the microphone also blocks calls.

Voice is sent directly between players via Steam. Local diagnostics log timings, levels and distances without recording audio. Keep your configuration private because it contains Steam identifiers. To disable logging, set:

```ini
[Diagnostics]
Enabled = false
```

## Dedicated server (optional, experimental)

Install the same package with BepInEx on the server to set common rules. Start the server once, stop it, edit the configuration file and restart it. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` caps the range of ordinary voice chat at 3–240 m (default 240 m). `AllowShout = false` disables sending and receiving world calls on compatible clients. Received rules are shown at the bottom of **Audio** and **Controls**. The server does not relay audio.

Compatible clients apply these rules without changing their saved settings. Older or modified clients can ignore them. Server rules have only been tested with simulated connections.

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

Set **F8 → Audio → Voice range** to 3–240 m. Upgrading keeps your saved range. Both players and any server enforcing voice rules need 0.11.0 or later for ranges above 60 m. The smallest of the two players’ ranges and the server limit applies. By default, volume stays constant within the first 3 m, then fades to silence at the boundary.

Beyond the area where Valheim loads characters, proximity chat can use positions already shared on the game map. Map positions may lag slightly. If a character is unloaded and hidden on the map, proximity chat with that player is unavailable. The mod never enables map sharing for you.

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

Thunderstore only, including the managed Opus codec built from pinned source:

```sh
./build.sh --thunderstore
dotnet run --project tests/Smoke.csproj -c Release -p:Thunderstore=true
```

Both archives and the tests for the full edition (also requires Zig 0.13.0 and tar):

```sh
./build.sh
dotnet run --project tests/Smoke.csproj -c Release
```

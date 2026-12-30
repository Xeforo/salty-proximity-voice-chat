## 0.11.0

- Proximity voice range is now 120 m for new profiles. Set 3–240 m in **F8 → Audio**. New dedicated servers cap the range at 240 m. Existing settings are preserved.
- Volume and high frequencies fade over the negotiated range. Beyond character loading distance, proximity chat uses positions already shared on the Valheim map. Ordinary voice packets still contain no coordinates.
- Update both players and any server enforcing voice rules to use ranges above 60 m. Older versions can still talk within their original limits.

## 0.10.0

- The Thunderstore package now ships two managed assemblies built from source: SaltyProximityVoiceChat and Concentus. Noise suppression uses the built-in 5 ms spectral filter. Native libraries and ONNX models are excluded.
- **Only my voice** on Thunderstore now compares pitch and timbre locally. Record a new six-second sample in **F8 → Special** when switching from 0.9.x. Overlapping voices cannot be separated in this edition. An enabled filter with a missing or invalid profile blocks transmission.
- Both editions identify the speaker before applying noise suppression. Buffered microphone frames survive short game stalls, and changing between a world call and local chat clears the buffer.
- The separate manual archive retains RNNoise, VoxLock and CAM++. It supports existing profiles and can use more of a new recording for verification. A brief mismatch during a word no longer silences the entire signal. For quiet phrases the verifier also checks the microphone signal and can restore some volume to the separated voice.

## 0.9.6

- Keep talking to players near your grave until you respawn. Both sides need 0.9.6 or later. Proximity, mute controls and server limits still apply. An open microphone stays open near listeners during the death screen.
- Shift voice back to your character on respawn and clear buffered speech. Nearby clients confirm proximity during loading without exchanging grave coordinates. Explicit world calls still share an approximate position.

## 0.9.5

- Reset speaker verification after a pause so a previous rejection cannot mute the next reply. VoxLock continues to separate voices while CAM++ checks the new speaker. Other voices may briefly be audible after a pause.
- Play short bursts even if the buffer never fills. Allow more room for batches of incoming voice packets without increasing the configured startup delay.
- Existing voice profiles and settings are compatible with 0.9.4.

## 0.9.4

- Added **F8 → Special → Only my voice**. Experimental voice isolation is off by default. Record a six-second sample, test locally with headphones and adjust verification strictness.
- VoxLock and CAM++ run locally on a background thread. Isolation adds latency and CPU load and may let other voices through. If the profile or model cannot load while isolation is enabled, transmission stops.
- Keep `BepInEx/SaltyVoicePrivate/` private. Use **Delete profile** to remove the saved voice features.
- Updated all 36 guides. Existing settings and voice packets remain compatible with 0.9.3.

## 0.9.3

- Added local RNNoise microphone noise suppression for Windows, Proton and Linux x86-64. Enabled by default under F8 → Microphone.
- The hybrid filter adds 20 ms of delay. Disable RNNoise for the previous 5 ms filter, or set suppression to 0% to bypass both. The previous filter also takes over if RNNoise cannot load.
- Updated all 36 guides. Existing settings and voice packets remain compatible with 0.9.2.

## 0.9.2

- Matched the F8 panel to Valheim's settings window, including its dimensions, UI scaling, wood finish, type, tabs, sliders and checkboxes.
- All four tabs fit without scrolling. Text size controls and listener counts remain available.
- Updated all 36 guides. Existing settings and voice packets remain compatible with 0.9.1.

## 0.9.1

- Reduced background noise in pauses and softened short bursts such as keyboard clicks. Improved preservation of quiet speech and sustained vowels. The default stays at 60%, with 5 ms of filter delay and full bypass at 0%.
- Updated voice chat controls to use Valheim's main menu font where supported.
- Existing settings and voice packets remain compatible with 0.9.0.

## 0.9.0

- Added adjustable microphone noise suppression for steady background noise. Default: 60%. Set it to 0% for the original signal path. The filter adds 5 ms when active.
- Enlarged the voice settings window, improved contrast and typography, and added text size controls (90–120%) for the panel and voice indicator.
- Added the new controls to all 36 localizations. Existing settings and voice packets remain compatible.

## 0.8.1

- Reviewed all 36 interface catalogues and guides against the voice settings and in-game behaviour. Updated range, connection, microphone and world-call wording.
- Grouped voice settings into scrollable sections with fixed tabs and footer, and adjusted wrapping, fonts, key capture and status displays.
- Moved listener counts to the bottom of the settings window and lowered the in-game voice indicator.
- Added checks for language identifiers, placeholders, guide examples, links and localised numeric formats.

## 0.8.0

- Voice settings, HUD, stereo test, player status and server notices follow Valheim's language. Unknown languages use English.
- Added offline guides for all 36 language options. Translations are mostly machine-assisted. Abenaki labels are experimental and the guide includes English explanations.
- Existing settings and network protocol are unchanged.

## 0.7.1

- Renamed the mod, DLL and package to SaltyProximityVoiceChat. Remove the old plugin before upgrading; existing settings and server rules remain compatible.
- Licensed the project under AGPL-3.0-only. Concentus retains its own license.

## 0.7.0

- First Thunderstore package. Includes a dedicated server mode with optional maximum range and world-wide call settings.
- Clients show the received rules in the audio and controls tabs. Voice still uses Steam peer-to-peer connections.
- Servers without the plugin keep the existing client-side behaviour.

## 0.6.2

- Default to open mic, 60 m radius, full volume up to 3 m, 400% input gain and a voice activation threshold of −41 dBFS.

## 0.6.1

- Added automatic microphone leveling, listening volume up to 300% and clearer speech through walls.

## 0.6.0

- Added stereo voice positioning, separate left and right reflections and an in-game stereo test.

## 0.5.0

- Added world-wide calls, negotiated voice range and smoother distance fading.

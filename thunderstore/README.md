# SaltyProximityVoiceChat

Talk to nearby Vikings in Steam Valheim. Voices follow camera direction and fade with distance. Walls, doors, water and rooms change how you hear other players. Hold **B** for a world-wide call with a distant echo.

**Open microphone by default.** Your microphone transmits automatically when another compatible player is in range (up to 60 m). **F9** mutes your mic. **F8** opens settings. The interface follows the language selected in Valheim. [Guides in 36 languages](https://github.com/Xeforo/salty-proximity-voice-chat/tree/v0.8.0/docs) are also included under `docs/`. Most translations are machine-assisted. Abenaki support is experimental with a bilingual guide.

## Installation

Upgrading from SaltyProximityChat 0.7.0 or earlier? Remove the previous plugin before installing SaltyProximityVoiceChat. Keep `BepInEx/config/salty.proximitychat.cfg` to reuse your settings. Both versions use the same BepInEx plugin ID.

Install with r2modman or Thunderstore Mod Manager on **each player's PC**. For manual installation, install [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/) and copy the ZIP's `BepInEx` folder into your game directory. Remove previous manual copies of the plugin before installing via a manager.

Steam players only. Use a world with crossplay disabled. Voice travels directly via Steam Networking Messages. The dedicated server plugin is optional. Players without the mod can join, but cannot use voice chat.

## Controls

| Key | Action |
| --- | --- |
| F8 | Voice settings, input device, microphone test, player levels, audio and key bindings |
| F9 | Mute your microphone |
| F10 | Mute incoming voices |
| V | Talk in push-to-talk or toggle mode |
| B | Hold to call all connected mod users for up to 10 seconds, once a minute |

Use **F8 → Microphone → Push to talk** for push-to-talk. Use **Sound** to change listening volume, range, wall muffling and reflections. **Players** controls individual volume and mute. Headphones are recommended.

## Privacy

World-wide calls send your approximate location in 8 m steps to listeners for directional audio, even if your position is hidden on the map. Normal voice packets do not include coordinates. Local diagnostics contain levels, timings and distances, with no audio recordings. Disable logging with `Enabled = false` under `[Diagnostics]` in `BepInEx/config/salty.proximitychat.cfg`. Individual mute and volume settings in this file use Steam IDs. Keep your config private.

## Dedicated server (optional, experimental)

Install the same package alongside BepInEx on a Valheim dedicated server. Start it once, stop it, edit `BepInEx/config/salty.proximitychat.cfg`, then restart:

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

`MaxRadius` limits normal speech to 3–60 m. `AllowShout = false` disables world-wide calls. Clients running 0.7.0 or later apply the rules when received. Older or modified clients can ignore them. The server does not relay voice, record audio or install the client mod for players. Server rules have been tested with simulated connections; live dedicated server testing is pending.

## По-русски

Установите мод каждому участнику разговора. **Микрофон открыт по умолчанию**: F9 отключает передачу, F10 заглушает собеседников, F8 открывает настройки. Чтобы говорить только по V, выберите «Микрофон → Удержание». Зажмите B для дальнего зова на весь мир. Зов передаёт примерные координаты даже при скрытой позиции на карте. Выделенный сервер с модом может ограничить радиус и отключить зов.

[Русская инструкция и исходники](https://github.com/Xeforo/salty-proximity-voice-chat) · [Report an issue](https://github.com/Xeforo/salty-proximity-voice-chat/issues)

## License

SaltyProximityVoiceChat is distributed under the [GNU Affero General Public License v3.0 only](https://github.com/Xeforo/salty-proximity-voice-chat/blob/main/LICENSE) (`AGPL-3.0-only`). [Corresponding source and build scripts for 0.8.0](https://github.com/Xeforo/salty-proximity-voice-chat/tree/v0.8.0).

Uses [Concentus](https://github.com/lostromb/concentus) for Opus audio. The package includes its separate license. Code and icon created with AI assistance.

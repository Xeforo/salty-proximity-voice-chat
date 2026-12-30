# SaltyProximityVoiceChat

Talk to nearby Vikings in Steam Valheim. Voices follow camera direction and fade with distance. Walls, doors, water and rooms change how you hear other players. Hold **B** for a world-wide call with a distant echo.

**Open microphone by default.** Your microphone transmits automatically when another compatible player is in range (up to 60 m by default). **F9** stops transmission. **F8** opens the settings in a world. The interface follows Valheim’s language. The package includes a guide for each of the 36 languages next to the DLL under `docs/`. [Online guides](https://github.com/Xeforo/salty-proximity-voice-chat/tree/main/docs). Most translations are machine-assisted; the Western Abenaki interface is experimental and its guide includes English explanations.

## Installation

When upgrading, keep `BepInEx/config/salty.proximitychat.cfg`. Keep only one copy of the mod in `BepInEx/plugins`, including any copy under the old name `SaltyProximityChat`.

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

Use **F8 → Microphone → Transmission → Push to talk** to use **V** only while held. In **Audio**, adjust volume, range and acoustics, or run the stereo test with headphones. Use **Players** for individual volume and mute, and **Controls** for key bindings and indicators.

**F8 → Microphone → Noise suppression** uses local RNNoise by default (60%, 20 ms delay, Windows/Proton and Linux x86-64). Uncheck RNNoise for the original filter (5 ms). Set it to 0% to bypass both. Recalibrate voice activation after adjusting the filter. Use **− / +** at the top of the panel to adjust text size (90–120%).

**F8 → Special → Only my voice** (experimental, off by default). Record a six-second sample in a quiet room and test with headphones. Isolation adds CPU load and delay and can miss words or pass other voices. Keep `BepInEx/SaltyVoicePrivate/` private. Delete your profile from Special.

## Privacy

With 0.9.6 or later on both PCs, proximity chat continues at the place of death until respawn. Your open microphone stays active around listeners. **F9** mutes it.

World-wide calls send your approximate location in 8 m steps to listeners for directional audio, even if your position is hidden on the map. Normal voice packets do not include coordinates. Local diagnostics contain levels, timings and distances, with no audio recordings. Disable logging with `Enabled = false` under `[Diagnostics]` in `BepInEx/config/salty.proximitychat.cfg`. Individual mute and volume settings in this file use Steam IDs. Keep your config private.

## Dedicated server (optional, experimental)

Install the same package alongside BepInEx on a Valheim dedicated server. Start it once, stop it, edit `BepInEx/config/salty.proximitychat.cfg`, then restart:

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

`MaxRadius` is an upper limit of 3–60 m for nearby speech. `AllowShout = false` disables sending and receiving world calls on compatible clients. Clients running 0.7.0 or later apply these rules when received and show them under **Audio** and **Controls**. Older or modified clients can ignore them. The server does not relay voice. Rule exchange has been tested with simulated connections.

## По-русски

Если у обоих игроков версия 0.9.6 или новее, до возрождения можно разговаривать с теми, кто рядом с местом гибели. Открытый микрофон продолжает работать при наличии слушателей. **F9** отключает его.

Мод нужен каждому участнику разговора. **По умолчанию микрофон открыт**: F9 отключает передачу, F10 заглушает собеседников, F8 открывает настройки. Чтобы передавать звук, только пока удерживаете V, выберите **Микрофон → Передача голоса → По удержанию**. Удерживайте B для дальнего зова. Зов передаёт примерные координаты, даже если вы скрыты на карте. Выделенный сервер с модом может ограничить радиус и отключить зов для совместимых клиентов.

**F8 → Особое → Только мой голос** — экспериментальный режим, по умолчанию выключен. Запишите 6 секунд речи в тихой комнате и проверьте результат в наушниках. Изоляция увеличивает нагрузку на процессор и задержку, иногда пропускает чужой голос или обрезает слова. Не публикуйте файлы из `BepInEx/SaltyVoicePrivate/`. Удалить профиль можно на вкладке «Особое».

[Русская инструкция и исходники](https://github.com/Xeforo/salty-proximity-voice-chat) · [Report an issue](https://github.com/Xeforo/salty-proximity-voice-chat/issues)

**F8 → Микрофон → Шумоподавление** использует локальную нейросеть RNNoise (60%, задержка 20 мс). Снимите флажок для прежнего фильтра (5 мс). При 0% оба фильтра отключены. Кнопки **− / +** вверху окна меняют размер текста от 90 до 120%.

## License

SaltyProximityVoiceChat is distributed under the [GNU Affero General Public License v3.0 only](https://github.com/Xeforo/salty-proximity-voice-chat/blob/main/LICENSE) (`AGPL-3.0-only`). [Source code and build scripts](https://github.com/Xeforo/salty-proximity-voice-chat).

Uses [Concentus](https://github.com/lostromb/concentus) for Opus audio and [RNNoise](https://github.com/xiph/rnnoise) for noise reduction. Local voice isolation uses VoxLock, CAM++ and ONNX Runtime. See the included licenses and `Focus/FOCUS.txt`. Code and icon created with AI assistance.

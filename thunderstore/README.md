# SaltyProximityVoiceChat

Talk to nearby Vikings in Steam Valheim. Voices follow camera direction and fade with distance. Walls, doors, water and rooms change how you hear other players. Hold **B** for a world-wide call with a distant echo.

**Open microphone by default.** Your microphone transmits automatically when another compatible player is in range (120 m by default). **F9** stops transmission. **F8** opens the settings in a world. The interface follows Valheim’s language. The package includes a guide for each of the 36 languages next to the DLL under `docs/`. [Online guides](https://github.com/Xeforo/salty-proximity-voice-chat/tree/main/docs). Most translations are machine-assisted; the Western Abenaki interface is experimental and its guide includes English explanations.

**F8 → Audio → Voice range**: 3–240 m. Upgrades keep your previous setting. The shortest player or server range applies. For distances above 60 m, update both clients and any server running the mod. Beyond character loading distance, players need to share their positions on the Valheim map.

## Installation

When upgrading, keep `BepInEx/config/salty.proximitychat.cfg`. Remove the old plugin folder, including any copy named `SaltyProximityChat`. This clears obsolete libraries and models. Keep one copy of the mod in `BepInEx/plugins`.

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

**F8 → Microphone → Noise suppression** uses the built-in spectral filter (60% by default, 5 ms delay). Set it to 0% to turn it off. Recalibrate voice activation after adjusting the filter. Use **− / +** at the top of the panel to adjust text size (90–120%).

**F8 → Special → Only my voice** (experimental, off by default). Record six seconds of normal speech in a quiet room and test with headphones. Start at 60% strictness. Lower it if you lose words. This version compares pitch and timbre on your PC. It can reduce other speakers between your turns, but cannot separate overlapping voices. It adds 80 ms of lookahead plus processing time. Other voices may still be audible.

**Upgrading from 0.9.x?** Record a new sample. This edition uses `BepInEx/SaltyVoicePrivate/speaker-v1.bin`. If isolation is enabled without a valid profile, transmission stops until you record one or disable isolation. **Delete profile** removes this edition’s file. Keep the entire folder private, including any previous `voice-v1.bin`.

## Privacy

With 0.9.6 or later on both PCs, proximity chat continues at the place of death until respawn. Your open microphone stays active around listeners. **F9** mutes it.

World-wide calls send your approximate location in 8 m steps to listeners for directional audio, even if your position is hidden on the map. Normal voice packets do not include coordinates. Local diagnostics contain levels, timings and distances, with no audio recordings. Disable logging with `Enabled = false` under `[Diagnostics]` in `BepInEx/config/salty.proximitychat.cfg`. Individual mute and volume settings in this file use Steam IDs. Keep your config private.

## Dedicated server (optional, experimental)

Install the same package alongside BepInEx on a Valheim dedicated server. Start it once, stop it, edit `BepInEx/config/salty.proximitychat.cfg`, then restart:

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` is an upper limit of 3–240 m for nearby speech. `AllowShout = false` disables sending and receiving world calls on compatible clients. Clients running 0.7.0 or later apply these rules when received and show them under **Audio** and **Controls**. Older or modified clients can ignore them. The server does not relay voice. Rule exchange has been tested with simulated connections.

## По-русски

**F8 → Звук**: радиус от 3 до 240 м, в новом профиле — 120 м. Обновление сохраняет прежнее значение. Для связи дальше 60 м обновите оба клиента и серверный мод, если он установлен. За пределами загрузки персонажей нужна видимость игроков на карте Valheim.

Если у обоих игроков версия 0.9.6 или новее, до возрождения можно разговаривать с теми, кто рядом с местом гибели. Открытый микрофон продолжает работать при наличии слушателей. **F9** отключает его.

Мод нужен каждому участнику разговора. **По умолчанию микрофон открыт**: F9 отключает передачу, F10 заглушает собеседников, F8 открывает настройки. Чтобы передавать звук, только пока удерживаете V, выберите **Микрофон → Передача голоса → По удержанию**. Удерживайте B для дальнего зова. Зов передаёт примерные координаты, даже если вы скрыты на карте. Выделенный сервер с модом может ограничить радиус и отключить зов для совместимых клиентов.

**F8 → Особое → Только мой голос** — экспериментальный режим, по умолчанию выключен. Запишите 6 секунд обычной речи в тишине и проверьте результат в наушниках. Начните со строгости 60%. Если пропадают слова, уменьшите её. Фильтр сравнивает тембр и высоту голоса и приглушает чужие реплики в паузах. Одновременную речь двух людей он разделить не может. Для анализа нужно 80 мс звука плюс время обработки.

**После перехода с 0.9.x запишите образец заново.** Пока изоляция включена и нет подходящего профиля, передача блокируется. Кнопка «Удалить профиль» удаляет `speaker-v1.bin` этой сборки. Не публикуйте файлы из `BepInEx/SaltyVoicePrivate/`, включая прежний `voice-v1.bin`.

[Русская инструкция и исходники](https://github.com/Xeforo/salty-proximity-voice-chat) · [Report an issue](https://github.com/Xeforo/salty-proximity-voice-chat/issues)

**F8 → Микрофон → Шумоподавление** использует встроенный спектральный фильтр (60%, задержка 5 мс). При 0% он отключён. Кнопки **− / +** вверху окна меняют размер текста от 90 до 120%.

## License

SaltyProximityVoiceChat is distributed under the [GNU Affero General Public License v3.0 only](https://github.com/Xeforo/salty-proximity-voice-chat/blob/main/LICENSE) (`AGPL-3.0-only`). [Source code and build scripts](https://github.com/Xeforo/salty-proximity-voice-chat).

This package contains two managed .NET assemblies: the mod and [Concentus for Opus audio](https://github.com/lostromb/concentus/tree/0043b77835c7e9d75aacb426fdb39f4ce5c5cc89/CSharp/Concentus). [The build script](https://github.com/Xeforo/salty-proximity-voice-chat/blob/main/build.sh) builds both from source with `./build.sh --thunderstore`. The mod uses `src/*.cs` and `src/managed/*.cs`. On Unix it calls the system `chmod` to make your voice profile readable and writable only by you. There are no bundled native libraries, model files or runtime downloads. See `LICENSE` and `LICENSE-Concentus.txt` next to the DLLs. Code and icon created with AI assistance.

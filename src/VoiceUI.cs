using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SaltyProximityVoiceChat
{
    public sealed partial class Plugin
    {
        static readonly Color Gold = new Color(1f, .73f, .29f);
        static readonly Color Bone = new Color(.98f, .90f, .71f);
        static readonly Color Ember = new Color(1, .45f, .24f);
        static readonly Color Sage = new Color(.59f, .91f, .64f);
        static readonly Color Shade = new Color(.073f, .049f, .032f, .92f);
        static readonly string[] Tabs = { "Микрофон", "Звук", "Игроки", "Управление" };
        static readonly string[] Modes = { "Удержание", "Переключатель", "По голосу", "Открытый" };
        static readonly string[] Hints = { "Удерживай клавишу, пока говоришь.", "Нажми для начала разговора и ещё раз для завершения.",
            "Микрофон слушает рядом с игроками. Передача начинается выше порога.", "Весь звук передаётся, пока рядом есть слушатели." };
        GameObject uiRoot, shortcut, shade, card, page, hud;
        TMP_FontAsset font;
        Sprite wood, buttonFace;
        TMP_Text info, footer, hudText, shortcutText;
        CanvasGroup menuBlock;
        float priorAlpha;
        bool priorInteractable, priorRaycasts;
        bool uiFault;
        int tab, playersPage, rosterVersion, drawnVersion;
        float refreshAt;
        readonly List<Action> refresh = new List<Action>();
        readonly Dictionary<int, RectTransform> badges = new Dictionary<int, RectTransform>();

        // All coordinates are relative to a 1600 x 900 canvas, fitted to the screen.
        static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, -y);
            return rect;
        }

        static Image Paint(Transform parent, float x, float y, float w, float h, Color color, Sprite sprite = null)
        {
            var image = Box(parent, "Surface", x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            if (sprite)
            {
                image.sprite = sprite;
                if (sprite.border != Vector4.zero) image.type = Image.Type.Sliced;
            }
            return image;
        }

        TMP_Text Text(Transform parent, string value, float x, float y, float w, float h, int size = 21, bool center = false)
        {
            var label = Box(parent, "Label", x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
            if (font) label.font = font;
            label.raycastTarget = false;
            label.richText = false;
            label.fontSize = size;
            label.enableAutoSizing = true;
            label.fontSizeMax = size;
            label.fontSizeMin = Mathf.Min(15, size);
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.alignment = center ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
            label.color = Bone;
            label.text = value;
            return label;
        }

        TMP_Text ButtonAt(Transform parent, string value, float x, float y, float w, float h, Action click)
        {
            var face = Paint(parent, x, y, w, h, buttonFace ? Color.white : new Color(.33f, .20f, .10f), buttonFace);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.normalColor = new Color(.86f, .85f, .81f);
            colors.highlightedColor = new Color(1, .92f, .73f);
            colors.pressedColor = new Color(.68f, .57f, .43f);
            button.colors = colors;
            button.onClick.AddListener(() => click());
            return Text(face.transform, value, 7, 0, w - 14, h, 20, true);
        }

        Slider SliderAt(string name, float y, float min, float max, float step, float current, string unit, Action<float> changed,
            float left = 280, float width = 365)
        {
            Text(page.transform, name, 12, y, left - 26, 44);
            var field = Paint(page.transform, left, y, width, 44, Color.clear);
            field.raycastTarget = true;
            Paint(field.transform, 0, 19, width, 6, new Color(.25f, .19f, .13f));
            var track = Box(field.transform, "Track", 0, 0, width, 44);
            var handle = Paint(track, 0, 0, 16, 25, Gold);
            var rect = handle.rectTransform;
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(16, -18);
            rect.anchoredPosition = Vector2.zero;
            var fill = Paint(field.transform, 0, 19, 0, 6, new Color(.78f, .48f, .16f));
            track.SetAsLastSibling();
            var slider = field.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.handleRect = rect;
            slider.minValue = 0;
            slider.maxValue = Mathf.Round((max - min) / step);
            slider.wholeNumbers = true;
            slider.value = (current - min) / step;
            var label = Text(page.transform, "", left + width + 15, y, 92, 44, 20, true);
            label.color = Gold;
            void ShowValue(float v)
            {
                label.text = Mathf.RoundToInt(min + step * v) + unit;
                fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * slider.normalizedValue);
            }
            slider.onValueChanged.AddListener(v => { changed(min + v * step); ShowValue(v); });
            ShowValue(slider.value);
            return slider;
        }

        void Switch(string name, int y, Func<bool> read, Action toggle)
        {
            Text(page.transform, name, 12, y, 485, 44);
            var label = ButtonAt(page.transform, "", 541, y, 207, 42, toggle);
            refresh.Add(() => { label.text = read() ? "Включено" : "Выключено"; label.color = read() ? Gold : Bone; });
        }

        bool CanShowShortcut() => Menu.instance && Menu.instance.m_menuDialog.gameObject.activeInHierarchy &&
            Menu.instance.m_settingsButton && Menu.instance.m_settingsButton.isActiveAndEnabled && Menu.instance.m_settingsButton.interactable;

        void CreateUI()
        {
            var source = Menu.instance.m_settingsButton;
            var template = source.GetComponentInChildren<TMP_Text>(true);
            font = template ? template.font : TMP_Settings.defaultFontAsset;
            if (source.image) buttonFace = source.image.sprite;
            foreach (var sprite in Resources.FindObjectsOfTypeAll<Sprite>())
            {
                if (sprite.name == "woodpanel_settings") { wood = sprite; break; }
                if (sprite.name == "woodpanel_trophys") wood = sprite;
            }
            uiRoot = new GameObject("SaltyVoiceUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = uiRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1200;
            var scaler = uiRoot.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            shortcutText = ButtonAt(uiRoot.transform, "", 38, 40, 264, 52, OpenOptions);
            shortcut = shortcutText.transform.parent.gameObject;
            hud = Paint(uiRoot.transform, 0, 0, 322, 44, Shade).gameObject;
            var anchor = (RectTransform)hud.transform;
            anchor.anchorMin = anchor.anchorMax = anchor.pivot = new Vector2(.5f, 0);
            anchor.anchoredPosition = new Vector2(0, 107);
            Paint(anchor, 0, 0, 322, 2, Gold);
            hudText = Text(anchor, "", 8, 1, 306, 42, 19, true);
            shade = Paint(uiRoot.transform, 0, 0, 0, 0, new Color(.015f, .01f, .008f, .68f)).gameObject;
            shade.GetComponent<Image>().raycastTarget = true;
            var cover = (RectTransform)shade.transform;
            cover.anchorMin = Vector2.zero; cover.anchorMax = Vector2.one;
            cover.offsetMin = cover.offsetMax = Vector2.zero;
            card = Paint(cover, 0, 0, 880, 708, wood ? Color.white : Shade, wood).gameObject;
            var panel = (RectTransform)card.transform;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
            panel.anchoredPosition = Vector2.zero;
            Paint(panel, 39, 38, 802, 628, new Color(.06f,.035f,.017f,.65f));
            Text(panel, "Голосовой чат", 63, 48, 480, 59, 37).color = Gold;
            info = Text(panel, "", 525, 54, 277, 43, 19, true);
            Paint(panel, 63, 109, 754, 2, Gold);
            footer = Text(panel, "", 63, 599, 540, 46, 18);
            ButtonAt(panel, "Готово", 623, 597, 187, 48, CloseOptions).color = Gold;
            shade.SetActive(false);
        }

        void OpenOptions()
        {
            if (optionsOpen || !Menu.instance || uiFault) return;
            if (!uiRoot) CreateUI();
            openedMenu = !Menu.instance.m_root.gameObject.activeSelf;
            if (openedMenu) Menu.instance.Show();
            // Keep the pause/cursor lifecycle alive while hiding the entire vanilla overlay.
            menuBlock = Menu.instance.m_root.GetComponent<CanvasGroup>();
            if (!menuBlock) menuBlock = Menu.instance.m_root.gameObject.AddComponent<CanvasGroup>();
            priorAlpha = menuBlock.alpha;
            priorInteractable = menuBlock.interactable;
            priorRaycasts = menuBlock.blocksRaycasts;
            menuBlock.alpha = 0;
            menuBlock.interactable = menuBlock.blocksRaycasts = false;
            optionsOpen = true;
            switched = held = false;
            mic?.Stop();
            devices = Microphone.devices;
            shade.SetActive(true);
            shortcut.SetActive(false);
            BuildPage();
        }

        void CloseOptions()
        {
            optionsOpen = false;
            binding = -1;
            note = null;
            if (menuBlock)
            {
                menuBlock.alpha = priorAlpha;
                menuBlock.interactable = priorInteractable;
                menuBlock.blocksRaycasts = priorRaycasts;
                menuBlock = null;
            }
            if (shade) shade.SetActive(false);
            if (openedMenu && Menu.instance && Menu.instance.m_root.gameObject.activeSelf) Menu.instance.Hide();
            openedMenu = false;
            StopTest();
            SaveOptions();
        }

        void BuildPage()
        {
            if (page) { page.SetActive(false); Destroy(page); }
            refresh.Clear();
            page = Box(card.transform, "Page", 60, 120, 760, 467).gameObject;
            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;
                var heading = ButtonAt(page.transform, Tabs[i], i * 191, 0, 185, 48, () =>
                {
                    StopTest(); binding = -1; note = null; tab = index; BuildPage();
                });
                if (tab == i) { heading.color = Gold; Paint(page.transform, i * 191 + 7, 48, 171, 3, Gold); }
            }
            switch (tab)
            {
                case 0: MicrophonePage(); break;
                case 1: SoundPage(); break;
                case 2: PlayersPage(); break;
                case 3: ControlsPage(); break;
            }
            refreshAt = 0;
        }

        void MicrophonePage()
        {
            var root = page.transform;
            Text(root, "Источник", 12, 65, 155, 44);
            ButtonAt(root, "<", 166, 65, 47, 44, () => CycleDevice(-1));
            ButtonAt(root, string.IsNullOrEmpty(device) ? "Системный микрофон" : device, 218, 65, 477, 44, () => CycleDevice(1));
            ButtonAt(root, ">", 700, 65, 47, 44, () => CycleDevice(1));
            for (int i = 0; i < Modes.Length; i++)
            {
                var choice = (Mode)i;
                var label = ButtonAt(root, Modes[i], i * 186 + 10, 121, 181, 42, () =>
                { StopTest(); mode = choice; mic?.Speech.Reset(); BuildPage(); });
                if (mode == choice) label.color = Gold;
            }
            Text(root, Hints[(int)mode], 12, 167, 736, 34, 17, true);
            SliderAt("Мой микрофон", 196, 10, 400, 5, gain * 100, "%", x => gain = x / 100);
            Switch("Выравнивать мой голос", 237, () => autoLevel, () => autoLevel = !autoLevel);
            SliderAt("Порог голоса", 278, -65, -10, 1, threshold, " дБ", x => threshold = x);
            SliderAt("После фразы", 319, 50, 1000, 50, tail, " мс", x => tail = (int)x);
            Paint(root, 12, 371, 572, 14, Shade);
            var meter = Paint(root, 12, 371, 1, 14, Sage);
            var marker = Paint(root, 12, 365, 3, 26, Gold);
            var level = Text(root, "", 590, 356, 158, 44, 18, true);
            var test = ButtonAt(root, "", 10, 400, 290, 49, () =>
            {
                if (testing) StopTest();
                else { testing = true; micRetry = 0; micFailed = false; }
            });
            var calibrate = ButtonAt(root, "", 310, 400, 438, 49, () =>
            {
                bool cancel = mic.Calibration != null;
                StopTest();
                if (cancel) return;
                note = null; micFailed = false; micRetry = 0;
                mic.Calibration = new Calibration();
                testing = true;
            });
            refresh.Add(() =>
            {
                bool sampling = mic?.Calibration != null;
                float db = testing && mic != null ? mic.Speech.Level : -80;
                meter.rectTransform.sizeDelta = new Vector2(572 * Mathf.InverseLerp(-70, 0, db), 14);
                meter.color = db > -3 ? Ember : db >= threshold ? Sage : Bone;
                marker.rectTransform.anchoredPosition = new Vector2(12 + 572 * Mathf.InverseLerp(-70, 0, threshold), -365);
                level.text = testing ? Mathf.RoundToInt(db) + " дБ" : "Порог: " + threshold + " дБ";
                test.text = testing ? "Остановить проверку" : "Проверить микрофон";
                test.color = testing ? Ember : Gold;
                calibrate.text = sampling ? "Сохраняй тишину  ·  " + (mic.Calibration.Remaining * .01f).ToString("0.0") + " с" : "Подобрать порог по шуму комнаты";
            });
        }

        void CycleDevice(int direction)
        {
            StopTest();
            devices = Microphone.devices;
            int n = devices.Length + 1;
            int i = (Array.IndexOf(devices, device) + 1 + direction + n) % n;
            device = i == 0 ? "" : devices[i - 1];
            micFailed = false; micRetry = 0;
            BuildPage();
        }

        float previewStart;
        static readonly string[] Directions = { "Слева", "Спереди", "Справа", "Сзади" };
        int PreviewStep => (int)((Time.realtimeSinceStartup - previewStart) / 2) % 4;

        void SoundPage()
        {
            SliderAt("Голоса других игроков", 68, 0, 300, 5, volume * 100, "%", x => volume = x / 100);
            var near = SliderAt("Без затухания до", 172, 0, radius - 1, 1, fullRange, " м", x => fullRange = x);
            SliderAt("Радиус разговора", 120, 3, 60, 1, radius, " м", x =>
            { radius = x; near.maxValue = x - 1; fullRange = near.value; });
            SliderAt("Буфер звука", 224, 10, 80, 10, buffer, " мс", x => buffer = (int)x);
            SliderAt("Глушить за стенами", 276, 0, 100, 5, walls ? wallStrength * 100 : 0, "%",
                x => { walls = x > 0; wallStrength = x / 100; });
            SliderAt("Отражения звука", 328, 0, 100, 5, reverb ? roomMix * 100 : 0, "%",
                x => { reverb = x > 0; roomMix = x / 100; });
            var preview = ButtonAt(page.transform, "", 12, 395, 348, 49, () =>
            {
                if (testing) { StopTest(); return; }
                previewStart = Time.realtimeSinceStartup;
                testing = true; micRetry = 0; micFailed = false;
            });
            var hint = Text(page.transform, "", 374, 383, 374, 72, 17, true);
            refresh.Add(() =>
            {
                preview.text = testing ? "Остановить проверку" : "Стереотест с микрофоном";
                preview.color = testing ? Ember : Gold;
                hint.text = testing ? Directions[PreviewStep] + "   ·   Скажи пару слов\nОтражения как в доме" :
                    "Надень наушники. Голос будет\nменять направление каждые 2 с.";
            });
        }

        void PlayersPage()
        {
            drawnVersion = rosterVersion;
            var root = page.transform;
            playersPage = Mathf.Clamp(playersPage, 0, Math.Max(0, (peers.Count - 1) / 5));
            int index = 0;
            foreach (var peer in peers.Values)
            {
                int i = index++ - playersPage * 5;
                if (i < 0 || i >= 5) continue;
                int y = 67 + i * 63;
                SliderAt(peer.Name, y, 0, 200, 5, peer.Level.Value * 100, "%", x => peer.Level.Value = x / 100, 255, 232);
                var mute = ButtonAt(root, "", 601, y, 148, 43, () => peer.Muted.Value = !peer.Muted.Value);
                var status = Text(root, "", 12, y + 34, 400, 22, 15);
                refresh.Add(() =>
                {
                    mute.text = peer.Muted.Value ? "Включить" : "Заглушить";
                    mute.color = peer.Muted.Value ? Ember : Bone;
                    bool speaking = Speaking(peer);
                    status.color = speaking ? Sage : Gold;
                    status.text = (float.IsInfinity(peer.Distance) ? "Далеко" : Mathf.RoundToInt(peer.Distance) + " м") + "   ·   " +
                        (peer.ReadyUntil <= Time.realtimeSinceStartup ? "Нет связи" : Calling(peer) ? "Дальний зов" : peer.Gain == 0 ? "Вне радиуса" : speaking ? "Говорит" : "На связи");
                });
            }
            if (peers.Count == 0) Text(root, "В этом мире пока нет других игроков Steam.", 20, 130, 720, 140, 23, true);
            if (playersPage > 0) ButtonAt(root, "<", 12, 400, 67, 45, () => { playersPage--; BuildPage(); });
            if (peers.Count > (playersPage + 1) * 5) ButtonAt(root, ">", 681, 400, 67, 45, () => { playersPage++; BuildPage(); });
            Text(root, "Громкость и отключение сохраняются для каждого игрока.", 83, 395, 593, 55, 17, true);
        }

        void ControlsPage()
        {
            string[] names = { "Говорить", "Настройки голоса", "Отключить свой микрофон", "Отключить входящие голоса", "Дальний зов всем · удерживать до 10 с" };
            for (int i = 0; i < keys.Length; i++)
            {
                int slot = i, y = 59 + i * 46;
                Text(page.transform, names[i], 12, y, 450, 41);
                ButtonAt(page.transform, binding == i ? "Нажми клавишу…" : keys[i].Value.ToString(), 499, y, 249, 41, () =>
                { binding = slot; bindFrame = Time.frameCount; note = null; BuildPage(); });
            }
            Switch("Индикатор микрофона", 294, () => showHud, () => showHud = !showHud);
            Switch("Метки над говорящими", 343, () => markers, () => markers = !markers);
            var mute = ButtonAt(page.transform, "", 12, 399, 355, 47, SetMute);
            var incoming = ButtonAt(page.transform, "", 380, 399, 368, 47, SetDeaf);
            refresh.Add(() =>
            {
                mute.text = muted ? "Включить микрофон" : "Отключить микрофон";
                incoming.text = deaf ? "Включить голоса" : "Отключить голоса";
            });
        }

        static bool Speaking(Peer p) => p.Speaker != null && Time.realtimeSinceStartup - p.Speaker.LastSpeech < .22f;
        static bool Calling(Peer p) => p.Call != null && Time.realtimeSinceStartup - p.Call.LastSpeech < .22f;

        void LateUpdate()
        {
            if (dedicated || uiFault || request == null || !Menu.instance || !Menu.instance.m_settingsButton) return;
            try { UpdateUI(); }
            catch (Exception ex)
            {
                uiFault = true;
                log?.Error("ui", ex);
                Logger.LogError(ex);
                DestroyUI();
            }
        }

        void UpdateUI()
        {
            if (!uiRoot) CreateUI();
            bool show = !optionsOpen && CanShowShortcut();
            if (shortcut.activeSelf != show) shortcut.SetActive(show);
            if (optionsOpen && tab == 2 && drawnVersion != rosterVersion) BuildPage();
            bool playing = !optionsOpen && !Menu.IsVisible() && Hud.instance && Hud.instance.IsVisible();
            float now = Time.realtimeSinceStartup;
            bool noOne = listeners == 0 && Input.GetKey(key);
            bool callKey = playing && ShoutPressed();
            bool display = playing && (shout.Active || showHud && (held || muted || deaf || noOne || micFailed || callKey));
            if (hud.activeSelf != display) hud.SetActive(display);
            if (now >= refreshAt)
            {
                refreshAt = now + .06f;
                if (show) shortcutText.text = "Голосовой чат   [" + menuKey.Value + "]";
                if (optionsOpen)
                {
                    info.text = "Рядом: " + listeners + "   ·   В мире: " + worldListeners;
                    footer.text = micFailed ? "Ошибка микрофона. Проверь источник." : testing ? "Локальная проверка   ·   Передача заблокирована" :
                        note ?? (rules.Received && (tab == 1 || tab == 3) ?
                            "Сервер: до " + rules.Radius + " м · Зов " + (rules.AllowShout ? "раз в минуту, с координатами" : "отключён") :
                            tab == 3 ? "Зов раз в минуту. Передаёт примерные координаты." :
                            "Микрофон: " + (muted ? "выкл." : Modes[(int)mode]) + "   ·   Голоса: " + (deaf ? "выкл." : "вкл."));
                    footer.color = micFailed || note != null ? Ember : Gold;
                    foreach (var update in refresh) update();
                }
                if (display)
                {
                    hudText.text = muted ? "Микрофон выключен" : micFailed ? "Нет сигнала микрофона" :
                        shout.Active ? "Дальний зов   ·   Всем: " + worldListeners + "   ·   " + Mathf.CeilToInt(shout.EndsAt - now) + " с" :
                        callKey && !rules.AllowShout ? "Зов отключён сервером" :
                        callKey && now < shout.ReadyAt ? "Следующий зов через " + Mathf.CeilToInt(shout.ReadyAt - now) + " с" + (held ? " · Рядом: " + listeners : "") :
                        callKey && worldListeners == 0 ? "В мире нет слушателей" : callKey ? "Нажми ещё раз для зова" : noOne ? "Нет слушателей рядом" :
                        held ? (mic.Speech.Open ? "Говоришь" : "Ожидание голоса") + "   ·   " + listeners + " рядом" + (deaf ? "   ·   Без звука" : "") : "Входящие голоса выключены";
                    hudText.color = muted || micFailed ? Ember : shout.Active || callKey ? Gold : held && mic.Speech.Open ? Sage : Gold;
                }
            }
            UpdateBadges(playing && markers);
        }

        void UpdateBadges(bool visible)
        {
            if (peers.Count == 0) return;
            var camera = visible && GameCamera.instance ? GameCamera.instance.GetComponent<Camera>() : null;
            foreach (var peer in peers.Values)
            {
                badges.TryGetValue(peer.Id, out var badge);
                if (!camera || !peer.Player || peer.Gain <= 0 || !Speaking(peer) || peer.Speaker.Hidden)
                {
                    if (badge && badge.gameObject.activeSelf) badge.gameObject.SetActive(false);
                    continue;
                }
                var point = camera.WorldToScreenPoint(peer.Player.GetHeadPoint() + Vector3.up * .55f);
                if (point.z <= 0) { if (badge) badge.gameObject.SetActive(false); continue; }
                if (!badge)
                {
                    badge = Paint(uiRoot.transform, 0, 0, 51, 26, Shade).rectTransform;
                    badge.pivot = new Vector2(.5f, .5f);
                    for (int i = 0; i < 5; i++)
                    {
                        int height = 18 - 6 * Math.Abs(i - 2);
                        Paint(badge, 8 + i * 8, 13 - height / 2, 4, height, Gold);
                    }
                    badges[peer.Id] = badge;
                }
                badge.position = new Vector3(point.x, point.y, 0);
                if (!badge.gameObject.activeSelf) badge.gameObject.SetActive(true);
            }
        }

        void DestroyUI()
        {
            if (optionsOpen) CloseOptions();
            if (uiRoot) Destroy(uiRoot);
            uiRoot = null;
            badges.Clear(); refresh.Clear();
        }
    }
}

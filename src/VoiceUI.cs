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
        readonly VoiceLanguage language = new VoiceLanguage();
        string T(string key) => language[key];
        float languageCheck;
        static readonly string[] Tabs = { "Mic", "Sound", "Players", "Controls" };
        static readonly string[] Modes = { "Hold", "Toggle", "Voice", "Open" };
        static readonly string[] Hints = { "HoldHint", "ToggleHint", "VoiceHint", "OpenHint" };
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
            label.fontSizeMin = Mathf.Min(12, size);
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
            refresh.Add(() => { label.text = read() ? T("On") : T("Off"); label.color = read() ? Gold : Bone; });
        }

        bool CanShowShortcut() => Menu.instance && Menu.instance.m_menuDialog.gameObject.activeInHierarchy &&
            Menu.instance.m_settingsButton && Menu.instance.m_settingsButton.isActiveAndEnabled && Menu.instance.m_settingsButton.interactable;

        void CheckLanguage()
        {
            languageCheck = Time.realtimeSinceStartup + .5f;
            if (!language.Select(Localization.instance?.GetSelectedLanguage()) || !uiRoot) return;
            // Recreate labels using the current menu font, including its fallback fonts.
            uiRoot.SetActive(false);
            Destroy(uiRoot);
            badges.Clear(); refresh.Clear(); note = null;
            CreateUI();
            if (optionsOpen) { shade.SetActive(true); BuildPage(); }
        }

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
            hud = Paint(uiRoot.transform, 0, 0, 452, 48, Shade).gameObject;
            var anchor = (RectTransform)hud.transform;
            anchor.anchorMin = anchor.anchorMax = anchor.pivot = new Vector2(.5f, 0);
            anchor.anchoredPosition = new Vector2(0, 107);
            Paint(anchor, 0, 0, 452, 2, Gold);
            hudText = Text(anchor, "", 8, 1, 436, 46, 19, true);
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
            Text(panel, T("Title"), 63, 48, 451, 59, 37).color = Gold;
            info = Text(panel, "", 525, 54, 277, 43, 19, true);
            Paint(panel, 63, 109, 754, 2, Gold);
            footer = Text(panel, "", 63, 599, 540, 46, 18);
            ButtonAt(panel, T("Done"), 623, 597, 187, 48, CloseOptions).color = Gold;
            shade.SetActive(false);
        }

        void OpenOptions()
        {
            if (optionsOpen || !Menu.instance || uiFault) return;
            CheckLanguage();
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
                var heading = ButtonAt(page.transform, T(Tabs[i]), i * 191, 0, 185, 48, () =>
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
            Text(root, T("Source"), 12, 65, 155, 44);
            ButtonAt(root, "<", 166, 65, 47, 44, () => CycleDevice(-1));
            ButtonAt(root, string.IsNullOrEmpty(device) ? T("Default") : device, 218, 65, 477, 44, () => CycleDevice(1));
            ButtonAt(root, ">", 700, 65, 47, 44, () => CycleDevice(1));
            for (int i = 0; i < Modes.Length; i++)
            {
                var choice = (Mode)i;
                var label = ButtonAt(root, T(Modes[i]), i * 186 + 10, 121, 181, 42, () =>
                { StopTest(); mode = choice; mic?.Speech.Reset(); BuildPage(); });
                if (mode == choice) label.color = Gold;
            }
            Text(root, T(Hints[(int)mode]), 12, 167, 736, 32, 17, true);
            SliderAt(T("Gain"), 196, 10, 400, 5, gain * 100, "%", x => gain = x / 100);
            Switch(T("Level"), 237, () => autoLevel, () => autoLevel = !autoLevel);
            SliderAt(T("Threshold"), 278, -65, -10, 1, threshold, " " + T("Db"), x => threshold = x);
            SliderAt(T("Tail"), 319, 50, 1000, 50, tail, " " + T("Ms"), x => tail = (int)x);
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
                level.text = testing ? Mathf.RoundToInt(db) + " " + T("Db") : T("Limit") + ": " + threshold + " " + T("Db");
                test.text = testing ? T("Stop") : T("Test");
                test.color = testing ? Ember : Gold;
                calibrate.text = sampling ? T("Quiet") + " · " + (mic.Calibration.Remaining * .01f).ToString("0.0") + " " + T("Seconds") : T("Calibrate");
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
        static readonly string[] Directions = { "Left", "Front", "Right", "Back" };
        int PreviewStep => (int)((Time.realtimeSinceStartup - previewStart) / 2) % 4;

        void SoundPage()
        {
            SliderAt(T("Volume"), 68, 0, 300, 5, volume * 100, "%", x => volume = x / 100);
            var near = SliderAt(T("Near"), 172, 0, radius - 1, 1, fullRange, " " + T("Meters"), x => fullRange = x);
            SliderAt(T("Range"), 120, 3, 60, 1, radius, " " + T("Meters"), x =>
            { radius = x; near.maxValue = x - 1; fullRange = near.value; });
            SliderAt(T("Buffer"), 224, 10, 80, 10, buffer, " " + T("Ms"), x => buffer = (int)x);
            SliderAt(T("Walls"), 276, 0, 100, 5, walls ? wallStrength * 100 : 0, "%",
                x => { walls = x > 0; wallStrength = x / 100; });
            SliderAt(T("Reflections"), 328, 0, 100, 5, reverb ? roomMix * 100 : 0, "%",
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
                preview.text = testing ? T("Stop") : T("Stereo");
                preview.color = testing ? Ember : Gold;
                hint.text = testing ? T(Directions[PreviewStep]) + " · " + T("Speak") + "\n" + T("Room") :
                    T("Headphones");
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
                    mute.text = peer.Muted.Value ? T("Unmute") : T("Mute");
                    mute.color = peer.Muted.Value ? Ember : Bone;
                    bool speaking = Speaking(peer);
                    status.color = speaking ? Sage : Gold;
                    status.text = (float.IsInfinity(peer.Distance) ? T("Far") : Mathf.RoundToInt(peer.Distance) + " " + T("Meters")) + "   ·   " +
                        (peer.ReadyUntil <= Time.realtimeSinceStartup ? T("Disconnected") : Calling(peer) ? T("Call") : peer.Gain == 0 ? T("Outside") : speaking ? T("Speaking") : T("Connected"));
                });
            }
            if (peers.Count == 0) Text(root, T("Empty"), 20, 130, 720, 140, 23, true);
            if (playersPage > 0) ButtonAt(root, "<", 12, 400, 67, 45, () => { playersPage--; BuildPage(); });
            if (peers.Count > (playersPage + 1) * 5) ButtonAt(root, ">", 681, 400, 67, 45, () => { playersPage++; BuildPage(); });
            Text(root, T("Saved"), 83, 395, 593, 55, 17, true);
        }

        void ControlsPage()
        {
            string[] names = { T("Talk"), T("Settings"), T("MuteMic"), T("MuteAll"), T("Broadcast") };
            for (int i = 0; i < keys.Length; i++)
            {
                int slot = i, y = 59 + i * 46;
                Text(page.transform, names[i], 12, y, 450, 41);
                ButtonAt(page.transform, binding == i ? T("Press") : keys[i].Value.ToString(), 499, y, 249, 41, () =>
                { binding = slot; bindFrame = Time.frameCount; note = null; BuildPage(); });
            }
            Switch(T("Hud"), 294, () => showHud, () => showHud = !showHud);
            Switch(T("Markers"), 343, () => markers, () => markers = !markers);
            var mute = ButtonAt(page.transform, "", 12, 399, 355, 47, SetMute);
            var incoming = ButtonAt(page.transform, "", 380, 399, 368, 47, SetDeaf);
            refresh.Add(() =>
            {
                mute.text = muted ? T("EnableMic") : T("MuteMic");
                incoming.text = deaf ? T("EnableAll") : T("MuteAll");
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
            if (!uiRoot || Time.realtimeSinceStartup >= languageCheck) CheckLanguage();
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
                if (show) shortcutText.text = T("Title") + "   [" + menuKey.Value + "]";
                if (optionsOpen)
                {
                    info.text = T("Nearby") + ": " + listeners + " · " + T("World") + ": " + worldListeners;
                    footer.text = micFailed ? T("Error") : testing ? T("Local") :
                        note ?? (rules.Received && (tab == 1 || tab == 3) ?
                            T("Server") + ": " + rules.Radius + " " + T("Meters") + " · " + T("Call") + ": " + (rules.AllowShout ? T("Allowed") : T("Off")) :
                            tab == 3 ? T("Privacy") :
                            T("Mic") + ": " + (muted ? T("Off") : T(Modes[(int)mode])) + " · " + T("Voices") + ": " + T(deaf ? "Off" : "On"));
                    footer.color = micFailed || note != null ? Ember : Gold;
                    foreach (var update in refresh) update();
                }
                if (display)
                {
                    string nearby = " · " + T("Nearby") + ": " + listeners;
                    hudText.text = muted ? T("Muted") : micFailed ? T("Signal") :
                        shout.Active ? T("Call") + " · " + T("World") + ": " + worldListeners + " · " + Mathf.CeilToInt(shout.EndsAt - now) + " " + T("Seconds") :
                        callKey && !rules.AllowShout ? T("Blocked") :
                        callKey && now < shout.ReadyAt ? T("Wait") + ": " + Mathf.CeilToInt(shout.ReadyAt - now) + " " + T("Seconds") + (held ? nearby : "") :
                        callKey && worldListeners == 0 ? T("Nobody") : callKey ? T("Again") : noOne ? T("Alone") :
                        held ? T(mic.Speech.Open ? "Sending" : "Waiting") + nearby + (deaf ? " · " + T("Deaf") : "") : T("Deaf");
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

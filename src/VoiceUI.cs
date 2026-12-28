using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SaltyProximityVoiceChat
{
    public sealed partial class Plugin
    {
        static readonly Color Gold = new Color(1f, .73f, .29f);
        static readonly Color Bone = new Color(1f, .95f, .82f);
        static readonly Color Ember = new Color(1, .45f, .24f);
        static readonly Color Sage = new Color(.59f, .91f, .64f);
        static readonly Color Shade = new Color(.073f, .049f, .032f, .92f);
        readonly VoiceLanguage language = new VoiceLanguage();
        string T(string key) => language[key];
        string Measure(float value, string unit, string format = "0.##") => language.Number(value, format) + "\u00a0" + T(unit);
        float languageCheck;
        static readonly string[] Tabs = { "Mic", "Sound", "Players", "Controls" };
        static readonly string[] Modes = { "Hold", "Toggle", "Voice", "Open" };
        static readonly string[] Hints = { "HoldHint", "ToggleHint", "VoiceHint", "OpenHint" };
        GameObject uiRoot, shortcut, shade, card, page, hud, bindingGuard;
        RectTransform viewport;
        ScrollRect scroll;
        TMP_FontAsset font, latinFont, headingFont;
        Sprite wood, buttonFace;
        TMP_Text nearbyText, worldText, footer, hudText, shortcutText, sizeText;
        CanvasGroup menuBlock;
        float priorAlpha;
        bool priorInteractable, priorRaycasts;
        bool uiFault;
        int tab, playersPage, rosterVersion, drawnVersion;
        float refreshAt;
        readonly List<Action> refresh = new List<Action>();
        readonly Dictionary<int, RectTransform> badges = new Dictionary<int, RectTransform>();
        GameObject priorSelection;
        GameObject scrolledSelection;

        // The window fits the available screen; its content scrolls independently of tabs and footer.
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

        TMP_Text Text(Transform parent, string value, float x, float y, float w, float h, int size = 24,
            bool center = false, bool systemText = false)
        {
            value = value ?? "";
            var box = Box(parent, "Label", x, y, w, h).gameObject;
            box.SetActive(false);
            var label = box.AddComponent<TextMeshProUGUI>();
            if (font) label.font = font;
            if (systemText && latinFont && font != latinFont &&
                (!font || !font.HasCharacters(value, out uint[] _, true, true)) && latinFont.HasCharacters(value, out uint[] _, true, true))
                label.font = latinFont;
            label.raycastTarget = false;
            label.richText = false;
            label.enableAutoSizing = true;
            SetTextSize(label, size);
            label.textWrappingMode = TextWrappingModes.Normal;
            label.parseCtrlCharacters = false;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.alignment = center ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;
            label.color = Bone;
            label.text = value;
            box.SetActive(true);
            return label;
        }

        void SetTextSize(TMP_Text label, float size)
        {
            float requested = size * textSize / 100f;
            label.fontSizeMin = Mathf.Min(requested, size - 4);
            label.fontSizeMax = requested;
            label.fontSize = requested;
        }

        void ChangeTextSize(int step)
        {
            int prior = textSize;
            textSize = Mathf.Clamp(textSize + step, 90, 120);
            if (prior == textSize) return;
            sizeText.text = language.Percent(textSize);
            // Resize in place so keyboard focus, scroll and running tests survive.
            foreach (var label in uiRoot.GetComponentsInChildren<TMP_Text>(true))
                SetTextSize(label, Mathf.Round(label.fontSizeMax * 100 / prior));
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
            var label = Text(face.transform, value, 7, 0, w - 14, h, 23, true);
            if (w >= 100) StyleMenu(label);
            return label;
        }

        Slider SliderAt(string name, float y, float min, float max, float step, float current, string unit, Action<float> changed,
            float left = 360, float width = 435, bool systemText = false)
        {
            var caption = Text(page.transform, name, 16, y, left - 32, 54, systemText: systemText);
            if (!systemText) StyleMenu(caption);
            var field = Paint(page.transform, left, y, width, 54, Color.clear);
            field.raycastTarget = true;
            Paint(field.transform, 0, 23, width, 8, new Color(.35f, .27f, .18f));
            var track = Box(field.transform, "Track", 0, 0, width, 54);
            var handle = Paint(track, 0, 0, 18, 30, Gold);
            var rect = handle.rectTransform;
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(18, -24);
            rect.anchoredPosition = Vector2.zero;
            var fill = Paint(field.transform, 0, 23, 0, 8, new Color(.86f, .53f, .17f));
            track.SetAsLastSibling();
            var slider = field.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.handleRect = rect;
            slider.minValue = 0;
            slider.maxValue = Mathf.Round((max - min) / step);
            slider.wholeNumbers = true;
            slider.value = (current - min) / step;
            var label = Text(page.transform, "", left + width + 16, y, 120, 54, 23, true);
            label.color = Gold;
            void ShowValue()
            {
                float value = min + step * slider.value;
                string text = unit == "%" ? language.Percent(value) : Measure(value, unit);
                if (label.text != text) label.text = text;
                fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width * slider.normalizedValue);
            }
            slider.onValueChanged.AddListener(v => { changed(min + v * step); ShowValue(); });
            ShowValue();
            return slider;
        }

        void Switch(string name, int y, Func<bool> read, Action toggle)
        {
            StyleMenu(Text(page.transform, name, 16, y, 633, 54));
            var label = ButtonAt(page.transform, "", 664, y, 260, 54, toggle);
            var light = Paint(label.transform.parent, 3, 10, 4, 34, Sage);
            refresh.Add(() =>
            {
                bool enabled = read();
                label.text = T(enabled ? "On" : "Off");
                label.color = enabled ? Sage : Bone;
                light.color = enabled ? Sage : Shade;
            });
        }

        void Section(string key, int y)
        {
            Paint(page.transform, 0, y, 940, 42, new Color(.28f, .18f, .09f, .88f));
            Paint(page.transform, 0, y, 4, 42, Gold);
            var label = Text(page.transform, T(key), 16, y, 908, 42, 26);
            StyleMenu(label);
            label.color = Gold;
        }

        bool CanShowShortcut() => Menu.instance && Menu.instance.m_menuDialog.gameObject.activeInHierarchy &&
            Menu.instance.m_settingsButton && Menu.instance.m_settingsButton.isActiveAndEnabled && Menu.instance.m_settingsButton.interactable;

        void CheckLanguage()
        {
            languageCheck = Time.realtimeSinceStartup + .5f;
            if (!language.Select(Localization.instance?.GetSelectedLanguage()) || !uiRoot) return;
            float position = optionsOpen ? scroll.verticalNormalizedPosition : 1;
            // Recreate labels using the current menu font, including its fallback fonts.
            uiRoot.SetActive(false);
            Destroy(uiRoot);
            badges.Clear(); refresh.Clear();
            CreateUI();
            if (optionsOpen)
            {
                shade.SetActive(true);
                BuildPage(position);
                if (binding < 0 && EventSystem.current)
                    EventSystem.current.SetSelectedGameObject(tabLabels[tab].transform.parent.gameObject);
            }
        }

        void CreateUI()
        {
            var source = Menu.instance.m_settingsButton;
            var template = source.GetComponentInChildren<TMP_Text>(true);
            font = template && template.font ? template.font : TMP_Settings.defaultFontAsset;
            SelectFont();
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
            scaler.referenceResolution = new Vector2(1120, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            shortcutText = ButtonAt(uiRoot.transform, "", 24, 28, 300, 76, OpenOptions);
            shortcut = shortcutText.transform.parent.gameObject;
            hud = Paint(uiRoot.transform, 0, 0, 660, 74, Shade).gameObject;
            var anchor = (RectTransform)hud.transform;
            anchor.anchorMin = anchor.anchorMax = anchor.pivot = new Vector2(.5f, 0);
            anchor.anchoredPosition = new Vector2(0, 12);
            Paint(anchor, 0, 0, 660, 2, Gold);
            hudText = Text(anchor, "", 12, 3, 636, 69, 23, true);
            shade = Paint(uiRoot.transform, 0, 0, 0, 0, new Color(.015f, .01f, .008f, .68f)).gameObject;
            shade.GetComponent<Image>().raycastTarget = true;
            var cover = (RectTransform)shade.transform;
            cover.anchorMin = Vector2.zero; cover.anchorMax = Vector2.one;
            cover.offsetMin = cover.offsetMax = Vector2.zero;
            card = Paint(cover, 0, 0, 1060, 696, wood ? Color.white : Shade, wood).gameObject;
            var panel = (RectTransform)card.transform;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
            panel.anchoredPosition = Vector2.zero;
            Paint(panel, 36, 28, 988, 640, new Color(.065f, .042f, .023f, .94f));
            var title = Text(panel, T("Title"), 60, 32, 480, 60, 40);
            StyleMenu(title, 40);
            title.color = Gold;
            var sizeCaption = Text(panel, T("TextSize"), 548, 32, 242, 60, 21);
            StyleMenu(sizeCaption);
            sizeCaption.alignment = TextAlignmentOptions.Right;
            ButtonAt(panel, "−", 802, 39, 49, 48, () => ChangeTextSize(-10));
            sizeText = Text(panel, language.Percent(textSize), 852, 35, 98, 56, 22, true);
            ButtonAt(panel, "+", 951, 39, 49, 48, () => ChangeTextSize(10));
            Paint(panel, 60, 94, 940, 2, Gold);
            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;
                var heading = ButtonAt(panel, T(Tabs[i]), 60 + i * 237, 103, 229, 54, () =>
                {
                    if (tab == index) return;
                    StopTest(); binding = -1; noteKey = null; tab = index; BuildPage();
                });
                tabLabels[i] = heading;
                tabIndicators[i] = Paint(panel, 60 + i * 237, 156, 229, 4, Gold).gameObject;
            }
            const int pageHeight = 370;
            var area = Box(panel, "Scroll", 60, 170, 960, pageHeight);
            var hit = area.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            viewport = Box(area, "Viewport", 0, 0, 940, pageHeight);
            viewport.gameObject.AddComponent<Image>();
            viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            scroll = area.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.inertia = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 58;
            var rail = Paint(area, 944, 0, 16, pageHeight, Shade);
            rail.raycastTarget = true;
            var slidingArea = Box(rail.transform, "Sliding Area", 0, 0, 0, 0);
            slidingArea.anchorMin = Vector2.zero; slidingArea.anchorMax = Vector2.one;
            slidingArea.offsetMin = new Vector2(2, 1); slidingArea.offsetMax = new Vector2(-2, -1);
            var thumb = Paint(slidingArea, 0, 0, 0, 0, Gold);
            thumb.rectTransform.anchorMin = Vector2.zero; thumb.rectTransform.anchorMax = Vector2.one;
            thumb.rectTransform.offsetMin = thumb.rectTransform.offsetMax = Vector2.zero;
            var bar = rail.gameObject.AddComponent<Scrollbar>();
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.targetGraphic = thumb;
            bar.handleRect = thumb.rectTransform;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            Paint(panel, 60, 547, 940, 2, Gold);
            Paint(panel, 60, 550, 940, 42, Shade);
            Paint(panel, 529, 557, 2, 28, Gold);
            nearbyText = Text(panel, "", 60, 550, 465, 42, 22, true);
            worldText = Text(panel, "", 535, 550, 465, 42, 22, true);
            footer = Text(panel, "", 60, 594, 640, 70, 22);
            ButtonAt(panel, T("Done"), 712, 597, 288, 62, CloseOptions).color = Gold;
            // Mouse buttons are valid bindings. Catch clicks before they can also change a setting.
            var guard = Paint(panel, 0, 0, panel.rect.width, panel.rect.height, Color.clear);
            guard.raycastTarget = true;
            bindingGuard = guard.gameObject;
            bindingGuard.SetActive(binding >= 0);
            shade.SetActive(false);
        }

        void StyleMenu(TMP_Text label, int size = 31)
        {
            // FejdStartup's main menu uses Norsebold at 31 with normal weight.
            if (!headingFont || !headingFont.HasCharacters(label.text, out uint[] _, false, true)) return;
            label.font = headingFont;
            SetTextSize(label, size);
        }

        void SelectFont()
        {
            string face = language.Name switch
            {
                "Chinese" or "Chinese_Trad" => "NotoSansSC-Regular SDF",
                "Japanese" => "NotoSansJP-Regular SDF",
                "Korean" => "NotoSansKR-Regular SDF",
                "Hindi" => "NotoSansDevanagari-Regular SDF",
                "Thai" => "NotoSansThai-Regular SDF",
                "Georgian" => "NotoSansGeorgian-Regular SDF",
                _ => "Valheim-AveriaSerifLibre",
            };
            var available = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
            latinFont = Array.Find(available, item => item.name == "Valheim-AveriaSansLibre");
            headingFont = Array.Find(available, item => item.name == "Valheim-Norsebold");
            if (headingFont && !headingFont.HasCharacters(T("Title"), out uint[] _, false, true)) headingFont = null;
            var native = Array.Find(available, item => item.name == face);
            if (native && native.HasCharacters(T("Title"), out uint[] _, true, true)) font = native;
            if (!font) font = Array.Find(available, item => item.HasCharacters(T("Title"), out uint[] _, true, true));
        }

        readonly TMP_Text[] tabLabels = new TMP_Text[4];
        readonly GameObject[] tabIndicators = new GameObject[4];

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
            priorSelection = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
            menuBlock.alpha = 0;
            menuBlock.interactable = menuBlock.blocksRaycasts = false;
            optionsOpen = true;
            switched = held = false;
            mic?.Stop();
            devices = Microphone.devices;
            shade.SetActive(true);
            shortcut.SetActive(false);
            BuildPage();
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(tabLabels[tab].transform.parent.gameObject);
        }

        void CloseOptions()
        {
            optionsOpen = false;
            binding = -1;
            noteKey = null;
            if (menuBlock)
            {
                menuBlock.alpha = priorAlpha;
                menuBlock.interactable = priorInteractable;
                menuBlock.blocksRaycasts = priorRaycasts;
                menuBlock = null;
            }
            if (shade) shade.SetActive(false);
            if (bindingGuard) bindingGuard.SetActive(false);
            if (openedMenu && Menu.instance && Menu.instance.m_root.gameObject.activeSelf) Menu.instance.Hide();
            if (EventSystem.current)
                EventSystem.current.SetSelectedGameObject(priorSelection && priorSelection.activeInHierarchy ? priorSelection : null);
            priorSelection = null;
            openedMenu = false;
            StopTest();
            SaveOptions();
        }

        void BuildPage(float position = 1)
        {
            bool focusWasInPage = page && EventSystem.current && EventSystem.current.currentSelectedGameObject &&
                EventSystem.current.currentSelectedGameObject.transform.IsChildOf(page.transform);
            if (page) { page.SetActive(false); Destroy(page); }
            refresh.Clear();
            var content = Box(viewport, "Page", 0, 0, 940, 0);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            page = content.gameObject;
            for (int i = 0; i < Tabs.Length; i++)
            {
                tabLabels[i].color = tab == i ? Gold : Bone;
                tabIndicators[i].SetActive(tab == i);
            }
            int height = tab switch
            {
                0 => MicrophonePage(),
                1 => SoundPage(),
                2 => PlayersPage(),
                _ => ControlsPage(),
            };
            content.sizeDelta = new Vector2(0, height);
            scroll.content = content;
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = position;
            scrolledSelection = null;
            if (focusWasInPage) EventSystem.current.SetSelectedGameObject(tabLabels[tab].transform.parent.gameObject);
            refreshAt = 0;
        }

        void RevealSelectedControl()
        {
            var selected = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
            if (selected == scrolledSelection) return;
            scrolledSelection = selected;
            if (!selected || !selected.transform.IsChildOf(page.transform)) return;
            float travel = scroll.content.rect.height - viewport.rect.height;
            if (travel <= 0) return;
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, selected.transform);
            float top = bounds.max.y - viewport.rect.yMax;
            float bottom = viewport.rect.yMin - bounds.min.y;
            if (top > 0) scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + top / travel);
            else if (bottom > 0) scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition - bottom / travel);
        }

        int MicrophonePage()
        {
            var root = page.transform;
            Section("Input", 0);
            StyleMenu(Text(root, T("Source"), 16, 48, 260, 70));
            ButtonAt(root, "‹", 290, 55, 55, 56, () => CycleDevice(-1));
            bool customDevice = !string.IsNullOrWhiteSpace(device);
            var inputName = Text(root, customDevice ? device : T("Default"), 355, 48, 504, 70, 23, true, systemText: customDevice);
            if (!customDevice) StyleMenu(inputName);
            ButtonAt(root, "›", 869, 55, 55, 56, () => CycleDevice(1));
            SliderAt(T("Gain"), 120, 10, 400, 5, gain * 100, "%", x =>
            {
                if (mic?.Calibration != null) StopTest();
                gain = x / 100;
            });
            SliderAt(T("Noise"), 180, 0, 100, 5, suppression, "%", x =>
            {
                if (mic?.Calibration != null) StopTest();
                suppression = (int)x;
            });
            Switch(T("Level"), 240, () => autoLevel, () => autoLevel = !autoLevel);

            Section("Tests", 310);
            Paint(root, 16, 397, 672, 16, Shade);
            var meter = Paint(root, 16, 397, 1, 16, Sage);
            var marker = Paint(root, 16, 389, 3, 32, Gold);
            var level = Text(root, "", 704, 370, 220, 70, 21, true);
            Section("Transmission", 510);
            for (int i = 0; i < Modes.Length; i++)
            {
                var choice = (Mode)i;
                int x = i * 229 + 16;
                var label = ButtonAt(root, T(Modes[i]), x, 564, 221, 78, () =>
                { StopTest(); noteKey = null; mode = choice; mic?.Speech.Reset(); BuildPage(scroll.verticalNormalizedPosition); });
                if (mode == choice)
                {
                    label.color = Gold;
                    Paint(root, x, 642, 221, 4, Gold);
                }
            }
            Text(root, T(Hints[(int)mode]), 16, 650, 908, 78, 22, true);
            SliderAt(T("Threshold"), 738, -65, -10, 1, threshold, "Db", x => threshold = x);
            SliderAt(T("Tail"), 802, 50, 1000, 50, tail, "Ms", x => tail = (int)x);
            var test = ButtonAt(root, "", 16, 438, 446, 60, () =>
            {
                noteKey = null;
                if (testing) StopTest();
                else { testing = true; micRetry = 0; micFailed = false; }
            });
            var calibrate = ButtonAt(root, "", 478, 438, 446, 60, () =>
            {
                bool cancel = mic.Calibration != null;
                StopTest();
                if (cancel) return;
                noteKey = null; micFailed = false; micRetry = 0;
                mic.Calibration = new Calibration();
                testing = true;
            });
            refresh.Add(() =>
            {
                bool sampling = mic?.Calibration != null;
                float db = testing && mic != null ? mic.Speech.Level : -80;
                meter.rectTransform.sizeDelta = new Vector2(672 * Mathf.InverseLerp(-70, 0, db), 16);
                meter.color = db > -3 ? Ember : db >= threshold ? Sage : Bone;
                marker.rectTransform.anchoredPosition = new Vector2(16 + 672 * Mathf.InverseLerp(-70, 0, threshold), -389);
                level.text = testing && !sampling && !micFailed ? Measure(Mathf.RoundToInt(db), "Db") : T("Limit") + "\n" + Measure(threshold, "Db");
                test.text = testing ? T("Stop") : T("Test");
                test.color = testing ? Ember : Gold;
                calibrate.text = sampling ? T("Quiet") + " · " + Measure(mic.Calibration.Remaining * .01f, "Seconds", "0.0") : T("Calibrate");
            });
            return 874;
        }

        void CycleDevice(int direction)
        {
            StopTest();
            devices = Microphone.devices;
            int n = devices.Length + 1;
            int current = Array.IndexOf(devices, device) + 1;
            int i = current == 0 && !string.IsNullOrWhiteSpace(device) ? 0 : (current + direction + n) % n;
            device = i == 0 ? "" : devices[i - 1];
            micFailed = false; micRetry = 0;
            noteKey = null;
            BuildPage(scroll.verticalNormalizedPosition);
        }

        float previewStart;
        static readonly string[] Directions = { "Left", "Front", "Right", "Back" };
        int PreviewStep => (int)((Time.realtimeSinceStartup - previewStart) / 2) % 4;

        int SoundPage()
        {
            Section("Playback", 0);
            SliderAt(T("Volume"), 48, 0, 300, 5, volume * 100, "%", x => volume = x / 100);
            Slider near = null;
            SliderAt(T("Range"), 108, 3, 60, 1, radius, "Meters", x =>
            { radius = x; near.maxValue = x - 1; fullRange = near.value; });
            near = SliderAt(T("Near"), 168, 0, radius - 1, 1, fullRange, "Meters", x => fullRange = x);

            Section("Acoustics", 236);
            SliderAt(T("Walls"), 284, 0, 100, 5, walls ? wallStrength * 100 : 0, "%",
                x => { walls = x > 0; wallStrength = x / 100; });
            SliderAt(T("Reflections"), 370, 0, 100, 5, reverb ? roomMix * 100 : 0, "%",
                x => { reverb = x > 0; roomMix = x / 100; });
            Section("Tests", 438);
            var preview = ButtonAt(page.transform, "", 16, 501, 314, 64, () =>
            {
                if (testing) { StopTest(); return; }
                previewStart = Time.realtimeSinceStartup;
                testing = true; micRetry = 0; micFailed = false;
            });
            var hint = Text(page.transform, "", 350, 484, 574, 98, 22);
            refresh.Add(() =>
            {
                preview.text = testing ? T("Stop") : T("Stereo");
                preview.color = testing ? Ember : Gold;
                hint.text = testing ? T(Directions[PreviewStep]) + " · " + T("Speak") + (reverb && roomMix > 0 ? "\n" + T("Room") : "") :
                    T("Headphones");
            });
            Section("Advanced", 592);
            SliderAt(T("Buffer"), 640, 10, 80, 10, buffer, "Ms", x => buffer = (int)x);
            return 720;
        }

        int PlayersPage()
        {
            drawnVersion = rosterVersion;
            var root = page.transform;
            playersPage = Mathf.Clamp(playersPage, 0, Math.Max(0, (peers.Count - 1) / 5));
            int index = 0;
            foreach (var peer in peers.Values)
            {
                int i = index++ - playersPage * 5;
                if (i < 0 || i >= 5) continue;
                int y = i * 124;
                Paint(root, 0, y, 940, 109, Shade);
                SliderAt(peer.Name, y + 2, 0, 200, 5, peer.Level.Value * 100, "%", x => peer.Level.Value = x / 100, 338, 208, systemText: true);
                var mute = ButtonAt(root, "", 694, y + 22, 230, 64, () => peer.Muted.Value = !peer.Muted.Value);
                var status = Text(root, "", 16, y + 56, 665, 51, 21);
                refresh.Add(() =>
                {
                    mute.text = peer.Muted.Value ? T("Unmute") : T("Mute");
                    mute.color = peer.Muted.Value ? Ember : Bone;
                    bool speaking = Speaking(peer);
                    status.color = speaking ? Sage : Gold;
                    status.text = (float.IsInfinity(peer.Distance) ? T("Far") : Measure(Mathf.RoundToInt(peer.Distance), "Meters")) + " · " +
                        T(peer.ReadyUntil <= Time.realtimeSinceStartup ? "Disconnected" : Calling(peer) ? "Call" : peer.Gain == 0 ? "Outside" : speaking ? "Speaking" : "Connected");
                });
            }
            if (peers.Count == 0) Text(root, T("Empty"), 20, 88, 900, 140, 26, true);
            int bottom = Math.Max(280, Math.Min(5, peers.Count - playersPage * 5) * 124);
            if (playersPage > 0) ButtonAt(root, "‹", 16, bottom, 60, 58, () => { playersPage--; BuildPage(); });
            if (peers.Count > (playersPage + 1) * 5) ButtonAt(root, "›", 864, bottom, 60, 58, () => { playersPage++; BuildPage(); });
            Text(root, T("Saved"), 90, bottom, 760, 70, 21, true);
            return bottom + (peers.Count - playersPage * 5 >= 3 ? 111 : 74);
        }

        int ControlsPage()
        {
            Section("Bindings", 0);
            string[] names = { T("Talk"), T("Settings"), T("MuteMic"), T("MuteAll"), T("Call") };
            for (int i = 0; i < keys.Length; i++)
            {
                int slot = i, y = 50 + i * 62;
                StyleMenu(Text(page.transform, names[i], 16, y, 575, 56));
                var label = ButtonAt(page.transform, "", 610, y, 314, 56, () =>
                {
                    binding = slot; bindFrame = Time.frameCount; noteKey = null; refreshAt = 0;
                    bindingGuard.SetActive(true);
                    if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
                });
                refresh.Add(() =>
                {
                    label.text = binding == slot ? T("Press") : keys[slot].Value == KeyCode.None ? "—" : keys[slot].Value.ToString();
                    label.color = binding == slot ? Gold : Bone;
                });
            }
            Text(page.transform, T("Broadcast") + "\n" + T("Privacy"), 16, 368, 908, 106, 22);
            var mute = ButtonAt(page.transform, "", 16, 486, 446, 64, SetMute);
            var incoming = ButtonAt(page.transform, "", 478, 486, 446, 64, SetDeaf);
            Section("Display", 566);
            Switch(T("Hud"), 618, () => showHud, () => showHud = !showHud);
            Switch(T("Markers"), 680, () => markers, () => markers = !markers);
            refresh.Add(() =>
            {
                mute.text = muted ? T("EnableMic") : T("MuteMic");
                incoming.text = deaf ? T("EnableAll") : T("MuteAll");
            });
            return 744;
        }

        static bool Speaking(Peer p) => p.Speaker != null && Time.realtimeSinceStartup - p.Speaker.LastSpeech < .22f;
        static bool Calling(Peer p) => p.Call != null && Time.realtimeSinceStartup - p.Call.LastSpeech < .22f;

        string SettingsStatus()
        {
            if (micFailed) return T("Error");
            if (testing) return T("Local");
            if (noteKey == "Result") return language.Format("Result", Measure(calibratedThreshold, "Db"));
            if (noteKey != null) return T(noteKey);
            if (rules.Received && (tab == 1 || tab == 3))
                return T("Server") + ": " + Measure(rules.Radius, "Meters") + "\n" + T("Call") + ": " + T(rules.AllowShout ? "On" : "Off");
            return T("Mic") + ": " + (muted ? T("Off") : T(Modes[(int)mode])) + "\n" + T("Voices") + ": " + T(deaf ? "Off" : "On");
        }

        string HudStatus(float now, bool callKey, bool noOne)
        {
            string incomingMuted = deaf ? "\n" + T("Deaf") : "";
            if (muted) return T("Muted") + incomingMuted;
            if (micFailed) return T("Signal") + incomingMuted;
            if (shout.Active)
                return T("Call") + " · " + Measure(Mathf.Max(0, Mathf.CeilToInt(shout.EndsAt - now)), "Seconds") + "\n" + T("World") + ": " + worldListeners;
            if (callKey)
            {
                if (!rules.AllowShout) return T("Blocked");
                if (now < shout.ReadyAt) return language.Format("Wait", Measure(Mathf.CeilToInt(shout.ReadyAt - now), "Seconds"));
                return T(worldListeners == 0 ? "Nobody" : "Again");
            }
            if (noOne) return T("Alone") + incomingMuted;
            if (held) return T(mic.Speech.Open ? "Sending" : "Waiting") + " · " + T("Nearby") + ": " + listeners + incomingMuted;
            return T("Deaf");
        }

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
            if (optionsOpen && tab == 2 && drawnVersion != rosterVersion) BuildPage(scroll.verticalNormalizedPosition);
            if (optionsOpen)
            {
                if (bindingGuard.activeSelf && binding < 0 && !Input.GetMouseButton(0)) bindingGuard.SetActive(false);
                RevealSelectedControl();
            }
            bool playing = !optionsOpen && !Menu.IsVisible() && Hud.instance && Hud.instance.IsVisible();
            float now = Time.realtimeSinceStartup;
            bool inputAllowed = playing && Application.isFocused && !Console.IsVisible() && !(Chat.instance && Chat.instance.HasFocus());
            bool noOne = inputAllowed && listeners == 0 && (mode == Mode.Hold || mode == Mode.Toggle) && Input.GetKey(key);
            bool callKey = inputAllowed && ShoutPressed();
            bool display = playing && (shout.Active || showHud && (held || muted || deaf || noOne || micFailed || callKey));
            if (hud.activeSelf != display) hud.SetActive(display);
            if (now >= refreshAt)
            {
                refreshAt = now + .06f;
                if (show) shortcutText.text = T("Title") + (menuKey.Value == KeyCode.None ? "" : "\n[" + menuKey.Value + "]");
                if (optionsOpen)
                {
                    nearbyText.text = T("Nearby") + ": " + listeners;
                    worldText.text = T("World") + ": " + worldListeners;
                    footer.text = SettingsStatus();
                    footer.color = micFailed || noteKey == "Conflict" ? Ember : Gold;
                    foreach (var update in refresh) update();
                }
                if (display)
                {
                    hudText.text = HudStatus(now, callKey, noOne);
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

using System;
using System.Collections.Generic;
using System.IO;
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
        static readonly string[] Tabs = { "Mic", "Sound", "Players", "Controls", "Special" };
        static readonly string[] Modes = { "Hold", "Toggle", "Voice", "Open" };
        static readonly string[] Hints = { "HoldHint", "ToggleHint", "VoiceHint", "OpenHint" };
        GameObject uiRoot, shortcut, shade, card, page, hud, bindingGuard;
        TMP_FontAsset font, latinFont, headingFont;
        static readonly Color Caption = new Color(1, .643f, 0);
        static readonly Color ButtonText = new Color(1, .631f, .235f);
        Sprite buttonFace, tabFace, selectedFace, checkbox, markerFace, separator;
        TMP_Text settingsLabel, settingsTitle;
        Transform settingsPanel;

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

        const float PanelWidth = 1000, PanelHeight = 726;

        Sprite Skin(string path)
        {
            var part = settingsPanel ? settingsPanel.Find(path) : null;
            return part ? part.GetComponent<Image>()?.sprite : null;
        }

        // Settings is instantiated under Menu. Match that transform even though
        // our overlay uses a separate canvas so hiding Esc won't hide F8.
        void MatchSettingsScale()
        {
            var menu = Menu.instance;
            float scale = menu.transform.lossyScale.x * (menu.m_settingsPrefab ? menu.m_settingsPrefab.transform.localScale.x : 1.3f);
            float fit = Mathf.Min(Screen.width / PanelWidth, Screen.height / PanelHeight);
            float ratio = Mathf.Min(scale, fit) / uiRoot.transform.lossyScale.x;
            card.transform.localScale = new Vector3(ratio, ratio, 1);
        }

        // All offsets are measured from the top left of the parent.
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
            if (card && parent.IsChildOf(card.transform))
            {
                var sample = size == 32 ? settingsTitle : settingsLabel;
                if (sample && sample.font == label.font)
                {
                    label.fontSharedMaterial = sample.fontSharedMaterial;
                    label.fontStyle = sample.fontStyle;
                }
            }
            if (systemText && latinFont && font != latinFont &&
                (!font || !font.HasCharacters(value, out uint[] _, true, true)) && latinFont.HasCharacters(value, out uint[] _, true, true))
                label.font = latinFont;
            label.raycastTarget = false;
            label.richText = false;
            label.enableAutoSizing = true;
            SetTextSize(label, size);
            label.textWrappingMode = TextWrappingModes.Normal;
            label.parseCtrlCharacters = false;
            // Valheim's Averia assets lack the ellipsis glyph.
            label.overflowMode = TextOverflowModes.Truncate;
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
            // Resize in place so keyboard focus and running tests survive.
            foreach (var label in uiRoot.GetComponentsInChildren<TMP_Text>(true))
                SetTextSize(label, Mathf.Round(label.fontSizeMax * 100 / prior));
        }

        TMP_Text ButtonAt(Transform parent, string value, float x, float y, float w, float h, Action click, int size = 16)
        {
            var face = Paint(parent, x, y, w, h, buttonFace ? Color.white : new Color(.33f, .20f, .10f), buttonFace);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.colorMultiplier = 1.3f;
            colors.normalColor = new Color(.77f, .77f, .77f);
            colors.highlightedColor = colors.selectedColor = Color.white;
            colors.pressedColor = new Color(.68f, .57f, .43f);
            button.colors = colors;
            button.onClick.AddListener(() => click());
            float padding = w >= 100 ? 11 : 6;
            var label = Text(face.transform, value, padding, 0, w - 2 * padding, h, size, true);
            label.color = ButtonText;
            return label;
        }

        void Setting(string name, float y)
        {
            var label = Text(page.transform, name, 0, y, 315, 40, 14);
            label.alignment = TextAlignmentOptions.Right;
            label.color = Caption;
        }

        Slider SliderAt(string name, float y, float min, float max, float step, float current, string unit, Action<float> changed,
            bool systemText = false)
        {
            if (systemText) Text(page.transform, name, 18, y, 297, 40, 16, systemText: true);
            else Setting(name, y);
            const float width = 300;
            var field = Paint(page.transform, 330, y, width, 40, Color.clear);
            field.raycastTarget = true;
            Paint(field.transform, 0, 15, width, 10, new Color(.29f, .29f, .29f));
            var fill = Paint(field.transform, 2, 17, 0, 6, new Color(.647f, .647f, .647f));
            var track = Box(field.transform, "Track", 5, 0, width - 10, 40);
            var handle = Paint(track, 0, 0, 28, 28, Caption, markerFace);
            var rect = handle.rectTransform;
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(28, -12);
            rect.anchoredPosition = Vector2.zero;
            var slider = field.gameObject.AddComponent<Slider>();
            slider.targetGraphic = handle;
            slider.handleRect = rect;
            slider.minValue = 0;
            slider.maxValue = Mathf.Round((max - min) / step);
            slider.wholeNumbers = true;
            slider.value = (current - min) / step;
            var label = Text(page.transform, "", 640, y, 94, 40, 14);
            label.color = Color.white;
            if (latinFont && font && font.name == "Valheim-AveriaSerifLibre") label.font = latinFont;
            void ShowValue()
            {
                float value = min + step * slider.value;
                string text = unit == "%" ? language.Percent(value) : Measure(value, unit);
                if (label.text != text) label.text = text;
                fill.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (width - 4) * slider.normalizedValue);
            }
            slider.onValueChanged.AddListener(v => { changed(min + v * step); ShowValue(); });
            ShowValue();
            return slider;
        }

        void Switch(string name, int y, Func<bool> read, Action toggle)
        {
            Setting(name, y);
            CheckBox(320, y, read, toggle);
        }

        Button CheckBox(int x, int y, Func<bool> read, Action toggle)
        {
            var field = Paint(page.transform, x, y, 140, 40, Color.clear);
            field.raycastTarget = true;
            var face = Paint(field.transform, 10, 10, 20, 20, checkbox ? Color.white : Shade, checkbox);
            var mark = Paint(field.transform, 10, 10, 20, 20, Caption, markerFace);
            face.type = mark.type = Image.Type.Simple;
            var button = field.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.onClick.AddListener(() => { toggle(); mark.enabled = read(); });
            refresh.Add(() => mark.enabled = read());
            return button;
        }

        void Section(string key, int y)
        {
            var label = Text(page.transform, T(key), 0, y, 880, 30, 17, true);
            label.color = ButtonText;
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
            badges.Clear(); refresh.Clear();
            CreateUI();
            if (optionsOpen)
            {
                shade.SetActive(true);
                BuildPage();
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
            var prefab = Menu.instance.m_settingsPrefab;
            settingsPanel = prefab ? prefab.transform.Find("Panel") : null;
            var frame = settingsPanel ? settingsPanel.GetComponent<Image>() : null;
            var wood = frame ? frame.sprite : null;
            settingsTitle = settingsPanel ? settingsPanel.Find("Title")?.GetComponent<TMP_Text>() : null;
            settingsLabel = settingsPanel ? settingsPanel.Find("TabContent/Audio/List/MasterVolume/Label")?.GetComponent<TMP_Text>() : null;
            buttonFace = Skin("Ok") ?? source.image?.sprite;
            tabFace = Skin("TabButtons/Audio");
            selectedFace = Skin("TabButtons/Audio/Selected");
            separator = Skin("HeaderLine");
            checkbox = Skin("TabContent/Audio/List/ContinuosMusic/Background");
            markerFace = Skin("TabContent/Audio/List/MasterVolume/Handle Slide Area/Handle");
            uiRoot = new GameObject("SaltyVoiceUI", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var overlay = uiRoot.GetComponent<Canvas>();
            overlay.renderMode = RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder = 1200;
            var scaler = uiRoot.GetComponent<CanvasScaler>();
            if (wood) scaler.referencePixelsPerUnit = wood.pixelsPerUnit;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1120, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            shortcutText = ButtonAt(uiRoot.transform, "", 24, 28, 300, 76, OpenOptions);
            StyleMenu(shortcutText);
            shortcut = shortcutText.transform.parent.gameObject;
            hud = Paint(uiRoot.transform, 0, 0, 660, 74, Shade).gameObject;
            var anchor = (RectTransform)hud.transform;
            anchor.anchorMin = anchor.anchorMax = anchor.pivot = new Vector2(.5f, 0);
            anchor.anchoredPosition = new Vector2(0, 12);
            Paint(anchor, 0, 0, 660, 2, Gold);
            hudText = Text(anchor, "", 12, 3, 636, 69, 23, true);
            shade = Paint(uiRoot.transform, 0, 0, 0, 0, new Color(0, 0, 0, .459f)).gameObject;
            shade.GetComponent<Image>().raycastTarget = true;
            var cover = (RectTransform)shade.transform;
            cover.anchorMin = Vector2.zero; cover.anchorMax = Vector2.one;
            cover.offsetMin = cover.offsetMax = Vector2.zero;
            card = Paint(cover, 0, 0, PanelWidth, PanelHeight, wood ? Color.white : Shade, wood).gameObject;
            if (frame) card.GetComponent<Image>().material = frame.material;
            var panel = (RectTransform)card.transform;
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(.5f, .5f);
            panel.anchoredPosition = Vector2.zero;
            MatchSettingsScale();
            var title = Text(panel, T("Title"), 270, 7, 460, 45, 32, true);
            title.color = Caption;
            var sizeCaption = Text(panel, T("TextSize"), 734, 10, 104, 35, 14);
            sizeCaption.alignment = TextAlignmentOptions.Right;
            sizeCaption.color = Caption;
            ButtonAt(panel, "−", 844, 12, 32, 32, () => ChangeTextSize(-10), 20);
            sizeText = Text(panel, language.Percent(textSize), 876, 10, 52, 36, 14, true);
            ButtonAt(panel, "+", 928, 12, 32, 32, () => ChangeTextSize(10), 20);
            var interior = Skin("TabContent");
            Paint(panel, 40, 96, 920, 550, interior ? Color.white : Shade, interior);
            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;
                float width = 920f / Tabs.Length;
                var heading = ButtonAt(panel, T(Tabs[i]), 40 + i * width, 54, width, 46, () =>
                {
                    if (tab == index) return;
                    StopTest(); binding = -1; noteKey = null; tab = index; BuildPage();
                });
                tabLabels[i] = heading;
            }
            Paint(panel, 40, 94, 920, 4, separator ? Color.white : Caption, separator).type = Image.Type.Simple;
            nearbyText = Text(panel, "", 60, 603, 430, 38, 14, true);
            worldText = Text(panel, "", 510, 603, 430, 38, 14, true);
            footer = Text(panel, "", 60, 650, 540, 64, 15, true);
            ButtonAt(panel, T("Done"), 610, 659, 180, 46, CloseOptions);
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

        readonly TMP_Text[] tabLabels = new TMP_Text[Tabs.Length];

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
            MatchSettingsScale();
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

        void BuildPage()
        {
            bool focusWasInPage = page && EventSystem.current && EventSystem.current.currentSelectedGameObject &&
                EventSystem.current.currentSelectedGameObject.transform.IsChildOf(page.transform);
            if (page) { page.SetActive(false); Destroy(page); }
            refresh.Clear();
            page = Box(card.transform, "Page", 60, 106, 880, 494).gameObject;
            bindingGuard.transform.SetAsLastSibling();
            for (int i = 0; i < Tabs.Length; i++)
            {
                var label = tabLabels[i];
                label.color = tab == i ? ButtonText : new Color(.721f, .721f, .721f);
                SetTextSize(label, tab == i ? 16 : 15);
                label.transform.parent.GetComponent<Image>().sprite = (tab == i ? selectedFace : tabFace) ?? buttonFace;
            }
            switch (tab)
            {
                case 0: MicrophonePage(); break;
                case 1: SoundPage(); break;
                case 2: PlayersPage(); break;
                case 3: ControlsPage(); break;
                case 4: SpecialPage(); break;
            }
            if (focusWasInPage) EventSystem.current.SetSelectedGameObject(tabLabels[tab].transform.parent.gameObject);
            refreshAt = 0;
        }

        void SpecialPage()
        {
            var root = page.transform;
            Section("Isolation", 0);
            Setting(T("OnlyMe"), 37);
            var enable = CheckBox(320, 37, () => focusEnabled, () =>
            {
                StopTest(); noteKey = null; focusFailed = false;
                focusEnabled = !focusEnabled;
                if (!focusEnabled) ReleaseFocus();
            });
            var status = Text(root, "", 382, 34, 470, 46, 15, true);
            SliderAt(T("Strictness"), 82, 0, 100, 5, strictness, "%", x => strictness = (int)x);
            Text(root, T("FocusHint"), 26, 130, 828, 58, 15, true);
            Text(root, T("ReadAloud"), 32, 199, 816, 82, 18, true).color = Gold;
            Paint(root, 80, 298, 720, 10, Shade);
            var progress = Paint(root, 80, 298, 0, 10, Sage);
            var record = ButtonAt(root, "", 22, 334, 262, 46, () =>
            {
                bool cancel = mic.Sample != null;
                StopTest(); noteKey = null;
                if (cancel) return;
                mic.Sample = new VoiceSample();
                testing = true; micRetry = 0; micFailed = false;
            });
            var preview = ButtonAt(root, "", 309, 334, 262, 46, () =>
            {
                if (testing) { StopTest(); return; }
                noteKey = null; focusFailed = micFailed = false; micRetry = 0;
                if (focus == null) focus = new VoiceFocus(FocusDirectory, ProfilePath);
                previewFocus = testing = true;
            });
            var remove = ButtonAt(root, T("DeleteVoice"), 596, 334, 262, 46, () =>
            {
                StopTest(); ReleaseFocus();
                try
                {
                    File.Delete(ProfilePath);
                    // Keep the mic blocked until the player explicitly switches
                    // off isolation or creates a replacement profile.
                    focusFailed = focusEnabled; noteKey = null;
                }
                catch (Exception ex) { log?.Error("focus_delete", ex); noteKey = "FocusError"; }
            });
            Text(root, T("FocusPrivacy"), 26, 396, 828, 82, 15, true);
            var recordButton = record.transform.parent.GetComponent<Button>();
            var previewButton = preview.transform.parent.GetComponent<Button>();
            var deleteButton = remove.transform.parent.GetComponent<Button>();
            refresh.Add(() =>
            {
                bool exists = File.Exists(ProfilePath);
                var sample = mic?.Sample;
                bool busy = enrolling || focus != null && !focus.Ready && focus.Failure == null;
                status.text = sample != null ? T("Speak") + " · " + Measure((sample.Recording.Length - sample.Count) / 16000f, "Seconds", "0.0") :
                    busy ? T("Isolation") + "…" : T(!exists ? "NoVoice" : focusFailed ? "FocusError" : "VoiceReady");
                status.color = exists && !focusFailed ? Sage : Caption;
                progress.rectTransform.sizeDelta = new Vector2(sample == null ? 0 : 720f * sample.Count / sample.Recording.Length, 10);
                enable.interactable = !testing && !enrolling && (exists || focusEnabled);
                recordButton.interactable = !enrolling && !previewFocus;
                previewButton.interactable = exists && !enrolling && sample == null;
                deleteButton.interactable = exists && !testing && !enrolling;
                record.text = T(sample == null ? "RecordVoice" : "CancelVoice");
                preview.text = T(previewFocus ? "Stop" : "Test");
                record.color = sample != null ? Ember : ButtonText;
                preview.color = !previewButton.interactable ? Color.gray : previewFocus ? Ember : ButtonText;
                remove.color = deleteButton.interactable ? ButtonText : Color.gray;
            });
        }

        void MicrophonePage()
        {
            var root = page.transform;
            Section("Input", 0);
            Setting(T("Source"), 33);
            ButtonAt(root, "<", 330, 30, 46, 46, () => CycleDevice(-1), 28);
            bool customDevice = !string.IsNullOrWhiteSpace(device);
            Paint(root, 380, 33, 260, 40, new Color(0, 0, 0, .466f));
            Text(root, customDevice ? device : T("Default"), 382, 33, 256, 40, 16, true, systemText: customDevice).color = Color.white;
            ButtonAt(root, ">", 644, 30, 46, 46, () => CycleDevice(1), 28);
            SliderAt(T("Gain"), 76, 10, 400, 5, gain * 100, "%", x =>
            {
                if (mic?.Calibration != null) StopTest();
                gain = x / 100;
            });
            SliderAt(T("Noise"), 116, 0, 100, 5, suppression, "%", x =>
            {
                if (mic?.Calibration != null) StopTest();
                suppression = (int)x;
            });
            if (FocusModel.HasNeuralFilter)
            {
                bool available = mic?.Filter != null;
                var engine = CheckBox(736, 116, () => available && neural, () =>
                {
                    StopTest();
                    neural = !neural;
                });
                engine.interactable = available;
                Text(engine.transform, "RNNoise", 36, 0, 100, 40, 14, systemText: true).color = available ? Caption : Color.gray;
            }
            Switch(T("Level"), 156, () => autoLevel, () => autoLevel = !autoLevel);

            Section("Tests", 196);
            Paint(root, 24, 246, 254, 10, Shade);
            var meter = Paint(root, 24, 246, 1, 10, Sage);
            var marker = Paint(root, 24, 240, 2, 22, Caption);
            var level = Text(root, "", 284, 226, 130, 50, 14, true);
            Section("Transmission", 282);
            for (int i = 0; i < Modes.Length; i++)
            {
                var choice = (Mode)i;
                int x = i * 210 + 24;
                var label = ButtonAt(root, T(Modes[i]), x, 314, 202, 46, () =>
                { StopTest(); noteKey = null; mode = choice; mic?.Speech.Reset(); BuildPage(); });
                if (mode == choice)
                {
                    label.color = Caption;
                    if (selectedFace) label.transform.parent.GetComponent<Image>().sprite = selectedFace;
                }
            }
            Text(root, T(Hints[(int)mode]), 30, 362, 820, 50, 14, true);
            SliderAt(T("Threshold"), 412, -65, -10, 1, threshold, "Db", x => threshold = x);
            SliderAt(T("Tail"), 452, 50, 1000, 50, tail, "Ms", x => tail = (int)x);
            var test = ButtonAt(root, "", 420, 228, 216, 46, () =>
            {
                noteKey = null;
                if (testing) StopTest();
                else { testing = true; micRetry = 0; micFailed = false; }
            });
            var calibrate = ButtonAt(root, "", 644, 228, 216, 46, () =>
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
                meter.rectTransform.sizeDelta = new Vector2(254 * Mathf.InverseLerp(-70, 0, db), 10);
                meter.color = db > -3 ? Ember : db >= threshold ? Sage : Bone;
                marker.rectTransform.anchoredPosition = new Vector2(24 + 254 * Mathf.InverseLerp(-70, 0, threshold), -240);
                level.text = testing && !sampling && !micFailed ? Measure(Mathf.RoundToInt(db), "Db") : T("Limit") + "\n" + Measure(threshold, "Db");
                test.text = testing ? T("Stop") : T("Test");
                test.color = testing ? Ember : ButtonText;
                calibrate.text = sampling ? T("Quiet") + " · " + Measure(mic.Calibration.Remaining * .01f, "Seconds", "0.0") : T("Calibrate");
            });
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
            BuildPage();
        }

        float previewStart;
        static readonly string[] Directions = { "Left", "Front", "Right", "Back" };
        int PreviewStep => (int)((Time.realtimeSinceStartup - previewStart) / 2) % 4;

        void SoundPage()
        {
            Section("Playback", 0);
            SliderAt(T("Volume"), 32, 0, 300, 5, volume * 100, "%", x => volume = x / 100);
            Slider near = null;
            SliderAt(T("Range"), 72, VoiceRange.Minimum, VoiceRange.Maximum, 1, radius, "Meters", x =>
            { radius = x; near.maxValue = x - 1; fullRange = near.value; });
            near = SliderAt(T("Near"), 112, 0, radius - 1, 1, fullRange, "Meters", x => fullRange = x);

            Section("Acoustics", 158);
            SliderAt(T("Walls"), 190, 0, 100, 5, walls ? wallStrength * 100 : 0, "%",
                x => { walls = x > 0; wallStrength = x / 100; });
            SliderAt(T("Reflections"), 230, 0, 100, 5, reverb ? roomMix * 100 : 0, "%",
                x => { reverb = x > 0; roomMix = x / 100; });
            Section("Tests", 276);
            var preview = ButtonAt(page.transform, "", 115, 322, 200, 46, () =>
            {
                if (testing) { StopTest(); return; }
                previewStart = Time.realtimeSinceStartup;
                testing = true; micRetry = 0; micFailed = false;
            });
            var hint = Text(page.transform, "", 330, 306, 490, 78, 14);
            refresh.Add(() =>
            {
                preview.text = testing ? T("Stop") : T("Stereo");
                preview.color = testing ? Ember : ButtonText;
                hint.text = testing ? T(Directions[PreviewStep]) + " · " + T("Speak") + (reverb && roomMix > 0 ? "\n" + T("Room") : "") :
                    T("Headphones");
            });
            Section("Advanced", 400);
            SliderAt(T("Buffer"), 432, 10, 80, 10, buffer, "Ms", x => buffer = (int)x);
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
                int y = i * 84;
                Paint(root, 16, y + 80, 848, 1, new Color(1, .643f, 0, .28f));
                SliderAt(peer.Name, y + 2, 0, 200, 5, peer.Level.Value * 100, "%", x => peer.Level.Value = x / 100, systemText: true);
                var mute = ButtonAt(root, "", 736, y + 16, 144, 46, () => peer.Muted.Value = !peer.Muted.Value);
                var status = Text(root, "", 18, y + 42, 695, 36, 14);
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
            if (peers.Count == 0) Text(root, T("Empty"), 20, 120, 840, 140, 18, true);
            int bottom = Math.Max(280, Math.Min(5, peers.Count - playersPage * 5) * 84);
            if (playersPage > 0) ButtonAt(root, "<", 16, bottom + 12, 46, 46, () => { playersPage--; BuildPage(); });
            if (peers.Count > (playersPage + 1) * 5) ButtonAt(root, ">", 818, bottom + 12, 46, 46, () => { playersPage++; BuildPage(); });
            Text(root, T("Saved"), 80, bottom, 720, 70, 14, true);
        }

        void ControlsPage()
        {
            Section("Bindings", 0);
            string[] names = { T("Talk"), T("Settings"), T("MuteMic"), T("MuteAll"), T("Call") };
            for (int i = 0; i < keys.Length; i++)
            {
                int slot = i, y = 30 + i * 46;
                Setting(names[i], y + 2);
                var label = ButtonAt(page.transform, "", 330, y, 300, 44, () =>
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
            Text(page.transform, T("Broadcast") + "\n" + T("Privacy"), 20, 260, 840, 66, 14, true);
            var mute = ButtonAt(page.transform, "", 170, 328, 266, 46, SetMute);
            var incoming = ButtonAt(page.transform, "", 444, 328, 266, 46, SetDeaf);
            Section("Display", 378);
            Switch(T("Hud"), 410, () => showHud, () => showHud = !showHud);
            Switch(T("Markers"), 450, () => markers, () => markers = !markers);
            refresh.Add(() =>
            {
                mute.text = muted ? T("EnableMic") : T("MuteMic");
                incoming.text = deaf ? T("EnableAll") : T("MuteAll");
            });
        }

        static bool Speaking(Peer p) => p.Speaker != null && Time.realtimeSinceStartup - p.Speaker.LastSpeech < .22f;
        static bool Calling(Peer p) => p.Call != null && Time.realtimeSinceStartup - p.Call.LastSpeech < .22f;

        string SettingsStatus()
        {
            if (focusFailed && focusEnabled && mic?.Sample == null) return T("FocusError");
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
            if (focusEnabled && focusFailed) return T("FocusError");
            if (focusEnabled && (enrolling || focus?.Ready != true)) return T("Isolation") + "…";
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
            if (optionsOpen && tab == 2 && drawnVersion != rosterVersion) BuildPage();
            if (optionsOpen)
            {
                if (bindingGuard.activeSelf && binding < 0 && !Input.GetMouseButton(0)) bindingGuard.SetActive(false);
                MatchSettingsScale();
            }
            bool playing = !optionsOpen && !Menu.IsVisible() && Hud.instance && Hud.instance.IsVisible();
            float now = Time.realtimeSinceStartup;
            bool inputAllowed = playing && Application.isFocused && !Console.IsVisible() && !(Chat.instance && Chat.instance.HasFocus());
            bool noOne = inputAllowed && listeners == 0 && (mode == Mode.Hold || mode == Mode.Toggle) && Input.GetKey(key);
            bool callKey = inputAllowed && ShoutPressed();
            bool display = playing && (shout.Active || showHud && (held || muted || deaf || noOne || micFailed || focusFailed && focusEnabled || callKey));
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
                if (!camera || !peer.Point.Available || peer.Gain <= 0 || !Speaking(peer) || peer.Speaker.Hidden)
                {
                    if (badge && badge.gameObject.activeSelf) badge.gameObject.SetActive(false);
                    continue;
                }
                var point = camera.WorldToScreenPoint(peer.Point.Head + Vector3.up * .55f);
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

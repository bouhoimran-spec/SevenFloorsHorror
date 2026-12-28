#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SevenFloorsHorror.Core;
using SevenFloorsHorror.Enemies;
using SevenFloorsHorror.Player;
using SevenFloorsHorror.Systems;
using SevenFloorsHorror.UI;
using SevenFloorsHorror.World;

namespace SevenFloorsHorror.EditorTools
{
    /// <summary>
    /// Automatically builds MainScene with the 7-floor house, player (size 0.12m - 5m + ordinary sword),
    /// Blind Sorcerer, Jinn servant, 3 surreal doors (Black Hole, 11km Ocean, 4D), watching painting,
    /// breakable window, eerie lighting, Android touch UI, System Phone panel, and Elixir Shop.
    /// Adds MainScene to EditorBuildSettings.
    /// </summary>
    public static class AutoSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/MainScene.unity";

        [MenuItem("SevenFloors/Auto Build MainScene")]
        public static void BuildMainScene()
        {
            Directory.CreateDirectory("Assets/Scenes");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Eerie Lighting & Fog
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.05f, 0.03f, 0.06f);
            RenderSettings.fogDensity = 0.035f;
            RenderSettings.ambientLight = new Color(0.12f, 0.10f, 0.14f);

            GameObject moonLightGo = new GameObject("MoonLight");
            Light moonLight = moonLightGo.AddComponent<Light>();
            moonLight.type = LightType.Directional;
            moonLight.color = new Color(0.18f, 0.22f, 0.35f);
            moonLight.intensity = 0.45f;
            moonLightGo.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            // 2. 7-Floor House
            GameObject houseGo = new GameObject("House_7Floors");
            HouseGenerator house = houseGo.AddComponent<HouseGenerator>();
            house.BuildSevenFloors();

            float floor7Y = house.GetFloorCenter(7).y;

            // 3. Managers
            GameObject managersGo = new GameObject("_Managers");
            GameManager gm = managersGo.AddComponent<GameManager>();
            TimeAndMoonManager tm = managersGo.AddComponent<TimeAndMoonManager>();
            tm.DirectionalMoonLight = moonLight;
            SystemPhoneAI phoneAI = managersGo.AddComponent<SystemPhoneAI>();
            ElixirOfLifeManager elixirMgr = managersGo.AddComponent<ElixirOfLifeManager>();
            LanguageManager langMgr = managersGo.AddComponent<LanguageManager>();
            gm.SystemPhone = phoneAI;
            gm.ElixirManager = elixirMgr;

            // 4. Player on Floor 7
            GameObject playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            playerGo.transform.position = new Vector3(0f, floor7Y + 0.1f, -6f);
            CharacterController cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            GameObject camPivot = new GameObject("CameraPivot");
            camPivot.transform.SetParent(playerGo.transform, false);
            camPivot.transform.localPosition = new Vector3(0f, 1.55f, 0f);
            Camera cam = camPivot.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.02f, 0.04f);
            cam.nearClipPlane = 0.05f;
            camPivot.AddComponent<AudioListener>();

            SizeManipulation sizeSys = playerGo.AddComponent<SizeManipulation>();
            PlayerController pc = playerGo.AddComponent<PlayerController>();
            pc.CameraPivot = camPivot.transform;
            pc.SizeSystem = sizeSys;
            OrdinarySword sword = playerGo.AddComponent<OrdinarySword>();
            gm.PlayerTransform = playerGo.transform;

            GameObject safePoint = new GameObject("SafeRespawnPoint");
            safePoint.transform.position = new Vector3(-6f, floor7Y + 0.2f, -6f);
            gm.SafeRespawnPoint = safePoint.transform;

            // 5. Ritual Center & Blind Sorcerer
            GameObject ritualCenter = new GameObject("RitualCenter");
            ritualCenter.transform.position = new Vector3(0f, floor7Y + 0.1f, 0f);

            GameObject sorcererGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            sorcererGo.name = "BlindSorcerer";
            sorcererGo.transform.position = new Vector3(0f, floor7Y + 1.1f, 5f);
            BlindSorcererAI sorcerer = sorcererGo.AddComponent<BlindSorcererAI>();
            sorcerer.PlayerTransform = playerGo.transform;
            sorcerer.RitualCenterPoint = ritualCenter.transform;

            GameObject ritualAuraGo = new GameObject("RitualAuraLight");
            ritualAuraGo.transform.SetParent(ritualCenter.transform, false);
            ritualAuraGo.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            Light ritualAura = ritualAuraGo.AddComponent<Light>();
            ritualAura.type = LightType.Point;
            ritualAura.color = new Color(0.9f, 0.05f, 0.05f);
            ritualAura.range = 16f;
            ritualAura.intensity = 4f;
            ritualAura.enabled = false;
            sorcerer.RitualAuraLight = ritualAura;

            // 6. Jinn Servant
            GameObject jinnGo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            jinnGo.name = "JinnServant";
            jinnGo.transform.position = new Vector3(5f, floor7Y + 1.1f, 3f);
            JinnAI jinn = jinnGo.AddComponent<JinnAI>();
            jinn.PlayerTransform = playerGo.transform;
            sorcerer.JinnPrefab = jinnGo;

            // 7. Breakable Window (for Blood-Red Moon)
            GameObject windowGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            windowGo.name = "BreakableWindow_Floor7";
            windowGo.transform.position = new Vector3(0f, floor7Y + 2.5f, 10.6f);
            windowGo.transform.localScale = new Vector3(3.2f, 2.2f, 0.25f);
            BreakableWindow bw = windowGo.AddComponent<BreakableWindow>();
            bw.BoardsVisual = windowGo;

            GameObject beamGo = new GameObject("RedMoonBeam");
            beamGo.transform.SetParent(windowGo.transform, false);
            Light beam = beamGo.AddComponent<Light>();
            beam.type = LightType.Spot;
            beam.range = 20f;
            beam.spotAngle = 70f;
            beam.enabled = false;
            bw.RedMoonBeamLight = beam;

            // 8. Watching Painting
            GameObject paintingGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            paintingGo.name = "WatchingPainting";
            paintingGo.transform.position = new Vector3(-10.5f, floor7Y + 2.4f, 0f);
            paintingGo.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            paintingGo.transform.localScale = new Vector3(2.2f, 2.6f, 0.15f);
            WatchingPainting wp = paintingGo.AddComponent<WatchingPainting>();
            wp.PlayerTransform = playerGo.transform;

            GameObject leftEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftEye.name = "LeftEye";
            leftEye.transform.SetParent(paintingGo.transform, false);
            leftEye.transform.localPosition = new Vector3(-0.22f, 0.15f, 0.6f);
            leftEye.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
            wp.LeftEye = leftEye.transform;

            GameObject rightEye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightEye.name = "RightEye";
            rightEye.transform.SetParent(paintingGo.transform, false);
            rightEye.transform.localPosition = new Vector3(0.22f, 0.15f, 0.6f);
            rightEye.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
            wp.RightEye = rightEye.transform;

            // 9. Three Surreal Doors
            GameObject oceanWarp = new GameObject("OceanRealmPoint");
            oceanWarp.transform.position = new Vector3(0f, house.GetFloorCenter(5).y + 0.3f, 0f);
            GameObject dim4Warp = new GameObject("FourthDimensionPoint");
            dim4Warp.transform.position = new Vector3(0f, house.GetFloorCenter(3).y + 0.3f, 0f);

            CreateSurrealDoor("Door_BlackHole", new Vector3(-5f, floor7Y + 1.5f, 10.4f), SurrealDoorType.BlackHole, null);
            CreateSurrealDoor("Door_DeepOcean11km", new Vector3(5f, floor7Y + 1.5f, 10.4f), SurrealDoorType.DeepOcean11km, oceanWarp.transform);
            CreateSurrealDoor("Door_4D", new Vector3(10.4f, floor7Y + 1.5f, -3f), SurrealDoorType.FourthDimension, dim4Warp.transform);

            GameObject flashlightGo = new GameObject("Flashlight");
            flashlightGo.transform.SetParent(camPivot.transform, false);
            Light flashlight = flashlightGo.AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.range = 18f;
            flashlight.spotAngle = 55f;
            flashlight.intensity = 2.4f;
            flashlight.color = new Color(1f, 0.94f, 0.80f);

            // 10. Android Canvas & Free Fire-Style Semi-Transparent HUD
            BuildCanvasUI(pc, sizeSys, sword, flashlight, phoneAI, elixirMgr);

            // Save & register in EditorBuildSettings
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("[AutoSceneSetup] MainScene built and added to EditorBuildSettings.");
        }

        private static void CreateSurrealDoor(string name, Vector3 pos, SurrealDoorType type, Transform destination)
        {
            GameObject doorGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            doorGo.name = name;
            doorGo.transform.position = pos;
            doorGo.transform.localScale = new Vector3(1.8f, 3.0f, 0.3f);
            var col = doorGo.GetComponent<BoxCollider>();
            if (col != null) col.isTrigger = true;
            var sd = doorGo.AddComponent<SurrealDoor>();
            sd.DoorType = type;
            sd.DestinationPoint = destination;
            sd.DoorPortalRenderer = doorGo.GetComponent<Renderer>();
        }

        private static void BuildCanvasUI(PlayerController pc, SizeManipulation sizeSys, OrdinarySword sword, Light flashlight, SystemPhoneAI phoneAI, ElixirOfLifeManager elixirMgr, LanguageManager langMgr)
        {
            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasGo = new GameObject("GameHUD_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            canvasGo.AddComponent<GraphicRaycaster>();

            GameHUDController hud = canvasGo.AddComponent<GameHUDController>();
            hud.SystemPhone = phoneAI;
            hud.ElixirManager = elixirMgr;
            hud.SizeSystem = sizeSys;

            TouchControlsUI touch = canvasGo.AddComponent<TouchControlsUI>();
            touch.Player = pc;
            touch.SizeSystem = sizeSys;
            touch.Sword = sword;
            touch.Flashlight = flashlight;
            touch.Hud = hud;

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Color semiDark = new Color(0.06f, 0.06f, 0.08f, 0.35f);

            // 1. Top-Left: Semi-transparent Mini-map + Floor badge
            GameObject miniMap = CreatePanel(canvasGo.transform, "MiniMap", new Vector2(0.015f, 0.77f), new Vector2(0.145f, 0.97f), new Color(0.04f, 0.06f, 0.08f, 0.38f));
            hud.MiniMapFloorText = CreateText(miniMap.transform, "FloorBadge", font, new Vector2(0.04f, 0.02f), new Vector2(0.96f, 0.25f), TextAnchor.MiddleCenter, 13);
            GameObject dot = new GameObject("PlayerDot");
            dot.transform.SetParent(miniMap.transform, false);
            var dotImg = dot.AddComponent<Image>();
            dotImg.color = new Color(0.95f, 0.25f, 0.25f, 0.9f);
            var dotRt = dot.GetComponent<RectTransform>();
            dotRt.sizeDelta = new Vector2(8f, 8f);
            hud.MiniMapPlayerDot = dotRt;

            // Notification Toast (subtle top-center)
            hud.NotificationText = CreateText(canvasGo.transform, "NotificationText", font, new Vector2(0.22f, 0.90f), new Vector2(0.76f, 0.97f), TextAnchor.MiddleCenter, 16);

            // 2. Bottom-Center: Ultra-thin semi-transparent HP & Stamina bars
            GameObject hpBg = CreatePanel(canvasGo.transform, "HP_BarBg", new Vector2(0.32f, 0.032f), new Vector2(0.68f, 0.046f), new Color(0f, 0f, 0f, 0.35f));
            GameObject hpFillGo = CreatePanel(hpBg.transform, "HP_Fill", Vector2.zero, Vector2.one, new Color(0.85f, 0.18f, 0.22f, 0.78f));
            var hpImg = hpFillGo.GetComponent<Image>();
            hpImg.type = Image.Type.Filled;
            hpImg.fillMethod = Image.FillMethod.Horizontal;
            hud.HealthBarFill = hpImg;

            GameObject stamBg = CreatePanel(canvasGo.transform, "Stamina_BarBg", new Vector2(0.32f, 0.016f), new Vector2(0.68f, 0.026f), new Color(0f, 0f, 0f, 0.30f));
            GameObject stamFillGo = CreatePanel(stamBg.transform, "Stamina_Fill", Vector2.zero, Vector2.one, new Color(0.95f, 0.95f, 0.95f, 0.62f));
            var stamImg = stamFillGo.GetComponent<Image>();
            stamImg.type = Image.Type.Filled;
            stamImg.fillMethod = Image.FillMethod.Horizontal;
            hud.StaminaBarFill = stamImg;

            // 3. Bottom-Left: Smooth Virtual Joystick + Backpack button directly above it
            GameObject joyBg = CreatePanel(canvasGo.transform, "Joystick_Bg", new Vector2(0.03f, 0.06f), new Vector2(0.15f, 0.27f), new Color(1f, 1f, 1f, 0.14f));
            GameObject joyHandle = CreatePanel(joyBg.transform, "Joystick_Handle", new Vector2(0.32f, 0.32f), new Vector2(0.68f, 0.68f), new Color(1f, 1f, 1f, 0.38f));
            var joy = joyBg.AddComponent<VirtualJoystickUI>();
            joy.Background = joyBg.GetComponent<RectTransform>();
            joy.Handle = joyHandle.GetComponent<RectTransform>();
            joy.Player = pc;

            CreateButton(canvasGo.transform, "Btn_Backpack", "حقيبة", font, new Vector2(0.035f, 0.295f), new Vector2(0.105f, 0.365f), semiDark, 13, hud.ToggleBackpackPanel);

            // 4. Top-Right: Quick-Switch Item Slots (Sword, Flashlight, Phone, Elixir)
            hud.QuickSlotBackgrounds = new Image[4];
            hud.QuickSlotBackgrounds[0] = CreateButton(canvasGo.transform, "Slot_Sword", "سيف", font, new Vector2(0.79f, 0.89f), new Vector2(0.84f, 0.965f), semiDark, 12, () => touch.OnQuickSlotSelected(0)).GetComponent<Image>();
            hud.QuickSlotBackgrounds[1] = CreateButton(canvasGo.transform, "Slot_Light", "مصباح", font, new Vector2(0.845f, 0.89f), new Vector2(0.895f, 0.965f), semiDark, 12, () => touch.OnQuickSlotSelected(1)).GetComponent<Image>();
            hud.QuickSlotBackgrounds[2] = CreateButton(canvasGo.transform, "Slot_Phone", "هاتف", font, new Vector2(0.90f, 0.89f), new Vector2(0.945f, 0.965f), semiDark, 12, () => touch.OnQuickSlotSelected(2)).GetComponent<Image>();
            hud.QuickSlotBackgrounds[3] = CreateButton(canvasGo.transform, "Slot_Elixir", "إكسير", font, new Vector2(0.95f, 0.89f), new Vector2(0.99f, 0.965f), semiDark, 11, () => touch.OnQuickSlotSelected(3)).GetComponent<Image>();
            hud.ElixirText = CreateText(canvasGo.transform, "ElixirText", font, new Vector2(0.78f, 0.835f), new Vector2(0.99f, 0.885f), TextAnchor.MiddleRight, 12);

            // 5. Bottom-Right: Thumb-arc small semi-transparent action buttons
            CreateButton(canvasGo.transform, "Btn_Attack", "هجوم", font, new Vector2(0.875f, 0.08f), new Vector2(0.96f, 0.23f), new Color(0.75f, 0.15f, 0.20f, 0.42f), 15, touch.OnSwordAttackButton);
            CreateButton(canvasGo.transform, "Btn_Size", "حجم", font, new Vector2(0.79f, 0.08f), new Vector2(0.855f, 0.19f), semiDark, 13, touch.OnCycleSizeButton);
            CreateButton(canvasGo.transform, "Btn_Interact", "تفاعل", font, new Vector2(0.80f, 0.22f), new Vector2(0.865f, 0.33f), semiDark, 13, touch.OnInteractButton);
            CreateButton(canvasGo.transform, "Btn_PhoneArc", "هاتف", font, new Vector2(0.885f, 0.25f), new Vector2(0.95f, 0.36f), semiDark, 13, hud.TogglePhonePanel);

            // Backpack Panel (hidden by default)
            GameObject backpackPanel = CreatePanel(canvasGo.transform, "BackpackPanel", new Vector2(0.03f, 0.38f), new Vector2(0.28f, 0.72f), new Color(0.05f, 0.05f, 0.07f, 0.82f));
            hud.BackpackPanel = backpackPanel;
            hud.BackpackContentsText = CreateText(backpackPanel.transform, "BackpackText", font, new Vector2(0.06f, 0.06f), new Vector2(0.94f, 0.94f), TextAnchor.UpperRight, 15);
            backpackPanel.SetActive(false);

            // Phone Panel (hidden by default)
            GameObject phonePanel = CreatePanel(canvasGo.transform, "PhonePanel", new Vector2(0.28f, 0.20f), new Vector2(0.72f, 0.72f), new Color(0.05f, 0.04f, 0.07f, 0.88f));
            hud.PhonePanel = phonePanel;
            hud.PhoneResponseText = CreateText(phonePanel.transform, "PhoneResponse", font, new Vector2(0.05f, 0.55f), new Vector2(0.95f, 0.95f), TextAnchor.UpperRight, 16);
            CreateButton(phonePanel.transform, "Btn_Hint", "تلميح (2)", font, new Vector2(0.05f, 0.35f), new Vector2(0.48f, 0.50f), semiDark, 14, hud.OnRequestHintClicked);
            CreateButton(phonePanel.transform, "Btn_Train", "تطوير القوة", font, new Vector2(0.52f, 0.35f), new Vector2(0.95f, 0.50f), semiDark, 14, hud.OnTrainClicked);
            CreateButton(phonePanel.transform, "Btn_AskMoon", "سؤال: القمر", font, new Vector2(0.05f, 0.12f), new Vector2(0.48f, 0.28f), semiDark, 14, hud.OnAskAboutMoonClicked);
            CreateButton(phonePanel.transform, "Btn_AskDoor", "سؤال: الأبواب", font, new Vector2(0.52f, 0.12f), new Vector2(0.95f, 0.28f), semiDark, 14, hud.OnAskAboutDoorsClicked);
            phonePanel.SetActive(false);

            // Elixir Shop Panel (hidden by default)
            GameObject elixirPanel = CreatePanel(canvasGo.transform, "ElixirShopPanel", new Vector2(0.56f, 0.42f), new Vector2(0.94f, 0.78f), new Color(0.05f, 0.04f, 0.07f, 0.88f));
            hud.ElixirShopPanel = elixirPanel;
            CreateButton(elixirPanel.transform, "Btn_WatchAd", "مشاهدة إعلان (5 للإكسير)", font, new Vector2(0.05f, 0.65f), new Vector2(0.95f, 0.90f), semiDark, 14, hud.OnWatchAdClicked);
            CreateButton(elixirPanel.transform, "Btn_Buy1", "شراء 1 إكسير ($1)", font, new Vector2(0.05f, 0.35f), new Vector2(0.95f, 0.58f), semiDark, 14, hud.OnBuyOneElixirClicked);
            CreateButton(elixirPanel.transform, "Btn_Buy2", "شراء 2 إكسير ($2)", font, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.28f), semiDark, 14, hud.OnBuyTwoElixirsClicked);
            elixirPanel.SetActive(false);

            // 6. First-Launch Eerie Language Selection Panel
            GameObject langPanel = CreatePanel(canvasGo.transform, "LanguageSelectionPanel", Vector2.zero, Vector2.one, new Color(0.02f, 0.01f, 0.03f, 0.96f));
            Text langTitle = CreateText(langPanel.transform, "LangTitle", font, new Vector2(0.1f, 0.76f), new Vector2(0.9f, 0.90f), TextAnchor.MiddleCenter, 28);
            langTitle.text = "اختر لغتك / Choose Your Language";

            string[] langLabels = { "العربية", "English", "Français", "Español", "Português" };
            for (int i = 0; i < langLabels.Length; i++)
            {
                int idx = i;
                float yMax = 0.70f - i * 0.11f;
                float yMin = yMax - 0.085f;
                CreateButton(langPanel.transform, $"Btn_Lang_{i}", langLabels[i], font, new Vector2(0.32f, yMin), new Vector2(0.68f, yMax), new Color(0.28f, 0.08f, 0.14f, 0.90f), 20, () =>
                {
                    langMgr.SetLanguageByIndex(idx);
                    langPanel.SetActive(false);
                });
            }
            langPanel.SetActive(!langMgr.HasChosenLanguage);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max, Color bgColor)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var img = panel.AddComponent<Image>();
            img.color = bgColor;
            var rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return panel;
        }

        private static Text CreateText(Transform parent, string name, Font font, Vector2 min, Vector2 max, TextAnchor anchor, int fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var txt = go.AddComponent<Text>();
            txt.font = font;
            txt.fontSize = fontSize;
            txt.alignment = anchor;
            txt.color = Color.white;
            txt.text = "";
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return txt;
        }

        private static GameObject CreateButton(Transform parent, string name, string label, Font font, Vector2 min, Vector2 max, Color bgColor, int fontSize, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bgColor;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var txt = CreateText(go.transform, "Label", font, Vector2.zero, Vector2.one, TextAnchor.MiddleCenter, fontSize);
            txt.text = label;
            return go;
        }
    }
}
#endif

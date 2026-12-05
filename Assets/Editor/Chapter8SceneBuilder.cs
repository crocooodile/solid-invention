using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chapter8.EditorTools
{
    /// <summary>
    /// 一键生成第 8 章「避雨游戏」场景。
    /// 菜单：Tools ▸ Chapter 8 ▸ 构建避雨游戏场景
    /// 命令行：-executeMethod Chapter8.EditorTools.Chapter8SceneBuilder.Build
    /// </summary>
    public static class Chapter8SceneBuilder
    {
        const string SceneDir = "Assets/Scenes";
        const string ScenePath = SceneDir + "/Ch8_Raindrop.unity";

        [MenuItem("Tools/Chapter 8/构建避雨游戏场景 (Build Raindrop Scene)")]
        public static void Build()
        {
            EnsureFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();
            CreateBackground();
            CreatePlayer();
            CreateRaindropSystem();
            CreateCanvas();

            var manager = new GameObject("GameManager");
            manager.AddComponent<GameManager>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[Chapter8] 避雨游戏场景已生成：" + ScenePath);
        }

        [MenuItem("Tools/Chapter 8/打开避雨游戏场景")]
        static void OpenScene()
        {
            if (System.IO.File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
            else EditorUtility.DisplayDialog("Chapter 8", "场景还没生成，请先执行 Tools ▸ Chapter 8 ▸ 构建避雨游戏场景。", "好");
        }

        [MenuItem("Tools/Chapter 8/构建 Windows 播放器 (Build Windows Player)")]
        public static void BuildWindowsPlayer()
        {
            Build();

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Build/RainDrop.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("[Chapter8] Build result: " + report.summary.result +
                      ", size: " + report.summary.totalSize + " bytes");
        }

        // ------------------------------------------------------------ 世界

        static Camera CreateCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";

            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.10f, 0.16f, 0.30f);
            go.transform.position = new Vector3(0f, 0f, -10f);

            go.AddComponent<AudioListener>();
            return cam;
        }

        static void CreateBackground()
        {
            var go = new GameObject("Background");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = -10;
            go.transform.position = new Vector3(0f, 0f, 1f);
            go.transform.localScale = new Vector3(3.6f, 3.6f, 1f);
            go.AddComponent<BackgroundView>();
        }

        static void CreatePlayer()
        {
            var go = new GameObject("Player");
            go.transform.position = new Vector3(0f, -3.5f, 0f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;

            var pc = go.AddComponent<PlayerController>();
            pc.speed = 8f;
            pc.fixedY = -3.5f;
        }

        static void CreateRaindropSystem()
        {
            // 先做一个临时对象，把它存成真正的 Prefab 资源，再删掉场景里的临时对象
            var template = new GameObject("RaindropTemplate");
            template.transform.position = new Vector3(0f, 5.8f, 0f);

            var sr = template.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 4;

            template.AddComponent<RaindropController>();

            EnsureFolder("Assets", "Prefabs");

            string prefabPath = "Assets/Prefabs/Raindrop.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(template, prefabPath);
            Object.DestroyImmediate(template);

            var generator = new GameObject("RaindropGenerator");
            var rg = generator.AddComponent<RaindropGenerator>();
            rg.raindropPrefab = prefab;
            rg.interval = 1f;
            rg.minX = -8.2f;
            rg.maxX = 8.2f;
            rg.spawnY = 5.8f;
            rg.minSpeed = 4.5f;
            rg.maxSpeed = 6.5f;
        }

        // ------------------------------------------------------------ UI

        static void CreateCanvas()
        {
            var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            CreateHpBar(canvasGo.transform);
            CreateDirectionButton(canvasGo.transform, "ButtonLeft", -1f);
            CreateDirectionButton(canvasGo.transform, "ButtonRight", 1f);
            CreateGameOver(canvasGo.transform);
        }

        static void CreateHpBar(Transform parent)
        {
            var root = CreateUI("HpBar", parent);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(0f, 1f);
            root.pivot = new Vector2(0f, 1f);
            root.anchoredPosition = new Vector2(40f, -40f);
            root.sizeDelta = new Vector2(600f, 44f);

            var bg = root.gameObject.AddComponent<Image>();
            bg.raycastTarget = false;

            var fillRt = CreateUI("HpFill", root);
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(8f, 8f);
            fillRt.offsetMax = new Vector2(-8f, -8f);

            var fill = fillRt.gameObject.AddComponent<Image>();
            fill.raycastTarget = false;

            var hp = root.gameObject.AddComponent<HpBarUI>();
            hp.background = bg;
            hp.fill = fill;
        }

        static void CreateDirectionButton(Transform parent, string name, float direction)
        {
            bool isLeft = direction < 0f;

            var rt = CreateUI(name, parent);
            rt.anchorMin = new Vector2(isLeft ? 0f : 1f, 0f);
            rt.anchorMax = new Vector2(isLeft ? 0f : 1f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(isLeft ? 180f : -180f, 170f);
            rt.sizeDelta = new Vector2(230f, 230f);

            var img = rt.gameObject.AddComponent<Image>();
            img.raycastTarget = false;
            img.color = new Color(1f, 1f, 1f, 0.9f);

            var btn = rt.gameObject.AddComponent<TouchButton>();
            btn.direction = direction;
        }

        static void CreateGameOver(Transform parent)
        {
            var panelRt = CreateUI("GameOverPanel", parent);
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            var panelImg = panelRt.gameObject.AddComponent<Image>();
            panelImg.color = new Color(0f, 0f, 0f, 0.72f);
            panelImg.raycastTarget = false;

            var textRt = CreateUI("Message", panelRt);
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = new Vector2(120f, 120f);
            textRt.offsetMax = new Vector2(-120f, -120f);

            var text = textRt.gameObject.AddComponent<Text>();
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 64;
            text.color = Color.white;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var ui = parent.gameObject.AddComponent<GameOverUI>();
            ui.panel = panelRt.gameObject;
            ui.message = text;
        }

        static RectTransform CreateUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        // ------------------------------------------------------------ 工具

        static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + child))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}

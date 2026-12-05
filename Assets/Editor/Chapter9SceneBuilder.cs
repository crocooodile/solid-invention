using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Chapter8;

namespace Chapter9.EditorTools
{
    /// <summary>
    /// 生成第 9 章两个场景：Raindrop（游戏 + HP 条 + 手机按钮）和 GameoverScene。
    /// 菜单：Tools ▸ Chapter 9
    /// </summary>
    public static class Chapter9SceneBuilder
    {
        const string SceneDir = "Assets/Scenes";
        const string RaindropScene = SceneDir + "/Raindrop.unity";
        const string GameoverScene = SceneDir + "/GameoverScene.unity";
        const string AnimDir = "Assets/Animations";
        const string ClipPath = AnimDir + "/Bird Animation.anim";
        const string ControllerPath = AnimDir + "/Bird.controller";

        [MenuItem("Tools/Chapter 9/构建全部场景 (Build All Scenes)")]
        public static void BuildAll()
        {
            EnsureFolder("Assets", "Scenes");
            EnsureFolder("Assets", "Animations");
            FixSpriteImports();

            BuildRaindropScene();
            BuildGameoverScene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(RaindropScene, true),
                new EditorBuildSettingsScene(GameoverScene, true),
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Chapter9] 场景已生成：" + RaindropScene + " , " + GameoverScene);
        }

        static void FixSpriteImports()
        {
            string[] files =
            {
                "Assets/Resources/Art/Bird_0.png", "Assets/Resources/Art/Bird_1.png",
                "Assets/Resources/Art/Bird_2.png", "Assets/Resources/Art/Bird_3.png",
                "Assets/Resources/Art/Game_Over.png",
                "Assets/Resources/Art/Button_Left.png", "Assets/Resources/Art/Button_Right.png",
            };

            foreach (var path in files)
            {
                if (!File.Exists(path)) continue;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled = false;
                    importer.spritePixelsPerUnit = 100f;
                    importer.SaveAndReimport();
                }
            }
        }

        // ------------------------------------------------------------ 游戏场景

        static void BuildRaindropScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.10f, 0.16f, 0.30f));

            // 背景（有图用图，没图用代码画的）
            var bg = new GameObject("Background");
            bg.transform.position = new Vector3(0f, 0f, 1f);
            var bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sortingOrder = -10;
            bg.AddComponent<BackgroundView>();

            // 玩家（小鸟）：用 Animator + Bird Animation.anim（对应书本 Animation 窗口的做法）
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, -3.5f, 0f);
            var pSr = player.AddComponent<SpriteRenderer>();
            pSr.sortingOrder = 5;
            pSr.sprite = Resources.Load<Sprite>("Art/Bird_0");

            var animator = player.AddComponent<Animator>();
            animator.runtimeAnimatorController = CreateBirdAnimator();
            animator.applyRootMotion = false;

            var pc = player.AddComponent<PlayerController>();
            pc.speed = 8f;
            pc.fixedY = -3.5f;

            // 雨滴生成器
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Raindrop.prefab");
            var gen = new GameObject("RaindropGenerator");
            var rg = gen.AddComponent<RaindropGenerator>();
            rg.raindropPrefab = prefab;
            rg.interval = 1f;
            rg.intervalJitter = 0.4f;
            rg.minX = -8.2f;
            rg.maxX = 8.2f;
            rg.spawnY = 5.8f;
            rg.minSpeed = 4.5f;
            rg.maxSpeed = 6.5f;

            // Canvas + HP 条 + 手机按钮
            var canvas = CreateCanvas();
            var fill = CreateHpBar(canvas.transform);
            CreateMobileButtons(canvas.transform, pc);
            CreateEventSystem();

            // 导演
            var director = new GameObject("GameDirector");
            var gd = director.AddComponent<GameDirector>();
            gd.hpFill = fill;
            gd.maxHp = 100f;
            gd.damagePercent = 0.1f;
            gd.gameOverSceneName = "GameoverScene";

            SaveScene(scene, RaindropScene);
        }

        // ------------------------------------------------------------ 结束场景

        static void BuildGameoverScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.55f, 0.80f, 0.95f));

            var go = new GameObject("Game_Over");
            go.transform.position = new Vector3(0f, 0f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 1;
            sr.sprite = Resources.Load<Sprite>("Art/Game_Over");

            var director = new GameObject("Game_overDirector");
            var d = director.AddComponent<GameOverDirector>();
            d.gameSceneName = "Raindrop";

            SaveScene(scene, GameoverScene);
        }

        /// <summary>
        /// 生成 Bird Animation.anim（4 帧，0.06 秒一帧，循环）和 AnimatorController，
        /// 等价于书本在 Animation 窗口里 Create 出来的资源。
        /// </summary>
        static RuntimeAnimatorController CreateBirdAnimator()
        {
            var sprites = new Sprite[4];
            for (int i = 0; i < 4; i++)
                sprites[i] = Resources.Load<Sprite>("Art/Bird_" + i);

            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(ClipPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, ClipPath);
            }

            clip.frameRate = 60f;

            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite",
            };

            float[] times = { 0f, 0.06f, 0.12f, 0.18f, 0.24f };
            var keys = new ObjectReferenceKeyframe[times.Length];
            for (int i = 0; i < times.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = times[i],
                    value = sprites[i % sprites.Length],
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            var stateMachine = controller.layers[0].stateMachine;
            AnimatorState state;

            if (stateMachine.states.Length == 0)
            {
                state = stateMachine.AddState("Bird Animation");
                stateMachine.defaultState = state;
            }
            else
            {
                state = stateMachine.states[0].state;
                stateMachine.defaultState = state;
            }

            state.motion = clip;

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        // ------------------------------------------------------------ UI 工具

        static Canvas CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        static Image CreateHpBar(Transform parent)
        {
            // 背景
            var bgRt = CreateUI("Hp_bar_Background", parent);
            bgRt.anchorMin = new Vector2(1f, 1f);
            bgRt.anchorMax = new Vector2(1f, 1f);
            bgRt.pivot = new Vector2(1f, 1f);
            bgRt.anchoredPosition = new Vector2(-300f, -80f);
            bgRt.sizeDelta = new Vector2(500f, 50f);

            var bg = bgRt.gameObject.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.12f, 0.22f, 0.9f);
            bg.raycastTarget = false;
            AddOutline(bgRt.gameObject, new Color(1f, 1f, 1f, 0.5f));

            // 填充
            var fillRt = CreateUI("Hp_bar_Fill", bgRt);
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(6f, 6f);
            fillRt.offsetMax = new Vector2(-6f, -6f);

            var fill = fillRt.gameObject.AddComponent<Image>();
            fill.color = new Color(0.35f, 0.95f, 0.45f, 1f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 1f;
            fill.raycastTarget = false;

            return fill;
        }

        static void EnsureSprite(Image image, string resourcePath)
        {
            var sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite != null) image.sprite = sprite;
        }

        static void CreateMobileButtons(Transform parent, PlayerController player)
        {
            CreateButton(parent, "L_Button", new Vector2(0f, 0f), new Vector2(300f, 200f),
                         "Art/Button_Left", player, true);
            CreateButton(parent, "R_Button", new Vector2(1f, 0f), new Vector2(-300f, 200f),
                         "Art/Button_Right", player, false);
        }

        static void CreateButton(Transform parent, string name, Vector2 anchor, Vector2 position,
                                 string spritePath, PlayerController player, bool left)
        {
            var rt = CreateUI(name, parent);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = new Vector2(350f, 350f);

            var image = rt.gameObject.AddComponent<Image>();
            image.color = Color.white;
            EnsureSprite(image, spritePath);

            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            if (player != null)
            {
                if (left) UnityEventTools.AddPersistentListener(button.onClick, player.MoveLeft);
                else UnityEventTools.AddPersistentListener(button.onClick, player.MoveRight);
            }
        }

        static void AddOutline(GameObject go, Color color)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(2f, -2f);
        }

        static void CreateEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        static RectTransform CreateUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        // ------------------------------------------------------------ 通用

        static Camera CreateCamera(Color background)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";

            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            go.transform.position = new Vector3(0f, 0f, -10f);

            go.AddComponent<AudioListener>();
            return cam;
        }

        static void SaveScene(Scene scene, string path)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, path);
        }

        static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + child))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}

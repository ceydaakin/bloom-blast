using System;
using System.IO;
using System.Linq;
using BlastPuzzle.Client;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BlastPuzzle.Editor
{
    /// <summary>
    /// Generates the theme asset, the scene and player settings from code, then builds players.
    /// Run from the menu, or headless:
    ///   Unity -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.Setup
    ///   Unity -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.BuildIOS
    /// </summary>
    public static class ProjectBuilder
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        const string ThemePath = "Assets/Settings/Theme.asset";
        const string ParticleMaterialPath = "Assets/Settings/Particle.mat";

        [MenuItem("Blast Puzzle/Setup Project")]
        public static void Setup()
        {
            AssetDatabase.Refresh();
            var theme = CreateTheme();
            CreateScene(theme);
            ConfigurePlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("[ProjectBuilder] setup done");
        }

        [MenuItem("Blast Puzzle/Build iOS (Xcode project)")]
        public static void BuildIOS() => Build(BuildTarget.iOS, "Builds/iOS");

        [MenuItem("Blast Puzzle/Build macOS (local preview)")]
        public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Builds/macOS/BloomBlast.app");

        [MenuItem("Blast Puzzle/Build Android (APK)")]
        public static void BuildAndroid() => Build(BuildTarget.Android, "Builds/Android/BloomBlast.apk");

        /// <summary>
        /// The browser demo. Gzip with decompression fallback, so the files play from any static host
        /// (GitHub Pages, itch.io) without server headers; Unity's docs trade a larger loader for that:
        /// https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/deploying
        /// </summary>
        [MenuItem("Blast Puzzle/Build Web (browser demo)")]
        public static void BuildWeb()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.defaultWebScreenWidth = 405;    // a phone-shaped 9:16 canvas on desktop
            PlayerSettings.defaultWebScreenHeight = 720;
            Build(BuildTarget.WebGL, "Builds/Web");
        }

        static Theme CreateTheme()
        {
            Directory.CreateDirectory("Assets/Settings");
            var material = AssetDatabase.LoadAssetAtPath<Material>(ParticleMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Sprites/Default"));
                AssetDatabase.CreateAsset(material, ParticleMaterialPath);
            }
            material.mainTexture = Load<Texture2D>("Assets/Art/Particles/star.png");

            var theme = AssetDatabase.LoadAssetAtPath<Theme>(ThemePath);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<Theme>();
                AssetDatabase.CreateAsset(theme, ThemePath);
            }
            theme.red = Load<Sprite>("Assets/Art/Tiles/red.png");
            theme.green = Load<Sprite>("Assets/Art/Tiles/green.png");
            theme.blue = Load<Sprite>("Assets/Art/Tiles/blue.png");
            theme.yellow = Load<Sprite>("Assets/Art/Tiles/yellow.png");
            theme.rocket = Load<Sprite>("Assets/Art/Tiles/rocket.png");
            theme.crate = Load<Sprite>("Assets/Art/Tiles/crate.png");
            theme.crateTough = Load<Sprite>("Assets/Art/Tiles/crate_tough.png");
            theme.frame = Load<Sprite>("Assets/Art/Tiles/frame.png");
            theme.stone = Load<Sprite>("Assets/Art/Tiles/stone.png");
            theme.cell = Load<Sprite>("Assets/Art/Tiles/cell.png");
            theme.poppyFrames = CharacterFrames("poppy");
            theme.hootFrames = CharacterFrames("hoot");
            theme.backdrop = Load<Sprite>("Assets/Art/World/sky.png");
            theme.cloud1 = Load<Sprite>("Assets/Art/World/cloud1.png");
            theme.cloud2 = Load<Sprite>("Assets/Art/World/cloud2.png");
            theme.treeBare = Load<Sprite>("Assets/Art/World/tree_bare.png");
            theme.treeBloom = Load<Sprite>("Assets/Art/World/tree_bloom.png");
            theme.bush = Load<Sprite>("Assets/Art/World/bush.png");
            theme.fence = Load<Sprite>("Assets/Art/World/fence.png");
            theme.flowers = new[]
            {
                Load<Sprite>("Assets/Art/World/flower_red.png"),
                Load<Sprite>("Assets/Art/World/flower_blue.png"),
                Load<Sprite>("Assets/Art/World/flower_purple.png"),
            };
            theme.storm = Load<Sprite>("Assets/Art/Story/storm.png");
            theme.stormTree = Load<Sprite>("Assets/Art/Story/storm_tree.png");
            theme.morning = Load<Sprite>("Assets/Art/Story/morning.png");
            theme.sunrise = Load<Sprite>("Assets/Art/Story/sunrise.png");
            theme.rain = Load<Sprite>("Assets/Art/Story/rain.png");
            theme.journeyPath = Load<Sprite>("Assets/Art/Story/journey_path.png");
            theme.panel = Load<Sprite>("Assets/Art/UI/panel.png");
            theme.card = Load<Sprite>("Assets/Art/UI/card.png");
            theme.tile = Load<Sprite>("Assets/Art/UI/tile.png");
            theme.bubble = Load<Sprite>("Assets/Art/UI/bubble.png");
            theme.bubbleCream = Load<Sprite>("Assets/Art/UI/bubble_cream.png");
            theme.pill = Load<Sprite>("Assets/Art/UI/pill.png");
            theme.button = Load<Sprite>("Assets/Art/UI/button.png");
            theme.pillDark = Load<Sprite>("Assets/Art/UI/pill_dark.png");
            theme.pillOutline = Load<Sprite>("Assets/Art/UI/pill_outline.png");
            theme.pip = Load<Sprite>("Assets/Art/UI/pip.png");
            theme.scene = Load<Sprite>("Assets/Art/UI/scene.png");
            theme.shadow = Load<Sprite>("Assets/Art/UI/shadow.png");
            theme.halo = Load<Sprite>("Assets/Art/UI/halo.png");
            theme.disc = Load<Sprite>("Assets/Art/UI/disc.png");
            theme.iconPause = Load<Sprite>("Assets/Art/UI/icon_pause.png");
            theme.iconBack = Load<Sprite>("Assets/Art/UI/icon_back.png");
            theme.iconClose = Load<Sprite>("Assets/Art/UI/icon_close.png");
            theme.iconCheck = Load<Sprite>("Assets/Art/UI/icon_check.png");
            theme.iconLock = Load<Sprite>("Assets/Art/UI/icon_lock.png");
            theme.iconMoves = Load<Sprite>("Assets/Art/UI/icon_moves.png");
            theme.rays = Load<Sprite>("Assets/Art/UI/rays.png");
            theme.star = Load<Sprite>("Assets/Art/UI/star.png");
            theme.starWhite = Load<Sprite>("Assets/Art/UI/star_white.png");
            theme.starBig = Load<Sprite>("Assets/Art/UI/star_big.png");
            theme.sans = Load<Font>("Assets/Art/UI/DMSans-Regular.ttf");
            theme.sansSemiBold = Load<Font>("Assets/Art/UI/DMSans-SemiBold.ttf");
            theme.sansBold = Load<Font>("Assets/Art/UI/DMSans-Bold.ttf");
            theme.serif = Load<Font>("Assets/Art/UI/YoungSerif-Regular.ttf");
            theme.mono = Load<Font>("Assets/Art/UI/DMMono-Medium.ttf");
            theme.particleMaterial = material;
            theme.pop = Load<AudioClip>("Assets/Art/Audio/pop.ogg");
            theme.rocketSound = Load<AudioClip>("Assets/Art/Audio/rocket.ogg");
            theme.crateBreak = Load<AudioClip>("Assets/Art/Audio/crate.ogg");
            theme.invalid = Load<AudioClip>("Assets/Art/Audio/invalid.ogg");
            theme.win = Load<AudioClip>("Assets/Art/Audio/win.ogg");
            theme.lose = Load<AudioClip>("Assets/Art/Audio/lose.ogg");
            EditorUtility.SetDirty(theme);
            EditorUtility.SetDirty(material);
            return theme;
        }

        static void CreateScene(Theme theme)
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraShake));
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.GetComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = theme.sky;
            cameraGo.transform.position = new Vector3(0, 0, -10);

            var game = new GameObject("Game", typeof(GameController));
            var so = new SerializedObject(game.GetComponent<GameController>());
            so.FindProperty("theme").objectReferenceValue = theme;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        static void ConfigurePlayer()
        {
            PlayerSettings.companyName = "Ceyda Akin";
            PlayerSettings.productName = "Bloom Blast";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.iOS, "com.ceydaakin.bloomblast");
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.ceydaakin.bloomblast");
            // Default icon for every platform; tools/make_logo.py renders it.
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { Load<Texture2D>("Assets/Art/UI/icon.png") }, IconKind.Any);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // Local macOS preview window in a phone shape.
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            // Keep running when the window loses focus; otherwise `-capture` recordings stall at frame 1.
            PlayerSettings.runInBackground = true;
        }

        static void Build(BuildTarget target, string path)
        {
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = path,
                target = target,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"[ProjectBuilder] {target}: {summary.result}, {summary.totalSize / 1024} KB, {summary.totalErrors} errors");
            // Fail loudly in batch mode so CI and scripts see a non-zero exit code.
            if (summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        /// <summary>
        /// A character's frames in CharacterView.Index order. A mood or frame the character doesn't have
        /// (Hoot never talks) stays null; CharacterView falls back to the open frame. Fails loudly when a
        /// character has no frames at all, so a missing tools/make_characters.py run can't ship.
        /// </summary>
        static Sprite[] CharacterFrames(string who)
        {
            var moods = CharacterView.MoodNames;
            var frames = CharacterView.FrameNames;
            var sprites = new Sprite[moods.Length * frames.Length];
            var found = 0;
            for (var m = 0; m < moods.Length; m++)
                for (var f = 0; f < frames.Length; f++)
                {
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Character/{who}_{moods[m]}_{frames[f]}.png");
                    sprites[CharacterView.Index((Mood)m, (CharacterView.Frame)f)] = sprite;
                    if (sprite != null) found++;
                }
            if (found == 0) throw new InvalidOperationException($"No frames for {who}. Run tools/make_characters.py first.");
            return sprites;
        }

        static T Load<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new InvalidOperationException($"Missing asset {path}. Run tools/fetch_assets.py first.");
            return asset;
        }
    }
}

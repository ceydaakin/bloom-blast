using System;
using System.Collections;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Thin entry layer and screen flow: Map -> Intro (Poppy talks) -> Playing -> Won/Lost -> Map.
    /// Reads taps, asks Core for the result, hands it to the views. Game rules live only in BlastPuzzle.Core.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        const string ProgressKey = "bloom-blast.cleared";
        const float AutoPlayDelay = 0.35f;
        const float AutoReadDelay = 2.2f;

        // Not "Screen": that name is taken by UnityEngine.Screen.
        enum Phase { Map, Intro, Playing, Won, Lost }

        [SerializeField] Theme theme;

        BoardView _view;
        MapView _map;
        Backdrop _backdrop;
        Hud _hud;
        AudioSource _audio;
        CameraShake _shake;
        Camera _camera;
        LevelData[] _levels;
        IRandom _rng;
        Core.Game _game;
        Phase _phase;
        int _levelIndex;
        int _cleared;          // patches restored so far (saved)
        bool _busy;
        bool _autoPlay;
        float _nextAuto;

        void Awake()
        {
            _camera = Camera.main;
            _camera.backgroundColor = theme.sky;
            // TryGetComponent, not `??`: Unity's fake-null objects defeat the null-coalescing operator.
            if (!_camera.TryGetComponent(out _shake)) _shake = _camera.gameObject.AddComponent<CameraShake>();
            _audio = gameObject.AddComponent<AudioSource>();
            _levels = LevelData.LoadAll();
            _rng = new SystemRandom(Environment.TickCount);

            _backdrop = new GameObject("Backdrop").AddComponent<Backdrop>();
            _backdrop.Build(theme, _camera);
            _view = new GameObject("Board").AddComponent<BoardView>();
            _view.Init(theme);
            _map = new GameObject("Map").AddComponent<MapView>();
            _map.Build(theme, _levels.Length);
            _hud = gameObject.AddComponent<Hud>();
            _hud.Build(theme);

            // `-autoplay` plays by itself and `-capture <dir>` records frames: used for the README GIF.
            _autoPlay = Array.IndexOf(Environment.GetCommandLineArgs(), "-autoplay") >= 0;
            gameObject.AddComponent<DemoCapture>();
        }

        void Start()
        {
            Application.targetFrameRate = 60;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-reset-progress") >= 0) PlayerPrefs.DeleteKey(ProgressKey);
            _cleared = Mathf.Clamp(PlayerPrefs.GetInt(ProgressKey, 0), 0, _levels.Length);
            ShowMap();
        }

        void Update()
        {
            if (_busy) return;
            var autoTurn = _autoPlay && Time.time >= _nextAuto;

            if (_phase == Phase.Playing)
            {
                if (autoTurn)
                {
                    if (AutoPlayer.TryPickMove(_game.Board, out var auto)) StartCoroutine(Play(auto));
                    return;
                }
                if (!PointerInput.TryGetTap(out var screen)) return;
                var world = _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));
                if (_view.TryGetCell(world, out var cell)) StartCoroutine(Play(cell));
                return;
            }

            if (!PointerInput.TryGetTap(out _) && !autoTurn) return;
            switch (_phase)
            {
                case Phase.Map: StartLevel(NextLevel()); break;
                case Phase.Intro: BeginPlay(); break;
                case Phase.Won: StartCoroutine(ReturnToMap()); break;
                case Phase.Lost: StartLevel(_levelIndex); break;
            }
        }

        int NextLevel() => _cleared % _levels.Length;

        string MapHint() => _cleared >= _levels.Length
            ? "The garden is in full bloom! Tap to replay"
            : $"Tap to play: {_levels[NextLevel()].patch}";

        void ShowMap(int restoredShown)
        {
            _phase = Phase.Map;
            _view.gameObject.SetActive(false);
            _map.gameObject.SetActive(true);
            _map.Show(restoredShown, Mathf.Min(restoredShown, _levels.Length - 1));
            FitCameraToMap();
            _hud.HideBanner();
            _hud.HideStory();
            _hud.ShowMap(true);
            _hud.SetHint(MapHint());
            _nextAuto = Time.time + AutoReadDelay;
        }

        void ShowMap() => ShowMap(_cleared);

        void StartLevel(int index)
        {
            _levelIndex = index;
            var level = _levels[index];
            _game = Core.Game.Start(BoardText.Parse(level.rows, _rng), level.moves, _rng);
            _map.gameObject.SetActive(false);
            _view.gameObject.SetActive(true);
            _view.Show(_game.Board);
            FitCameraToBoard(_game.Board);
            _hud.ShowMap(false);
            _hud.HideBanner();
            _hud.SetLevel(index + 1, level.patch);
            _hud.SetMoves(_game.MovesLeft);
            UpdateGoals();
            _phase = Phase.Intro;
            _hud.ShowStory(level.intro);
            _nextAuto = Time.time + AutoReadDelay;
        }

        void BeginPlay()
        {
            _hud.HideStory();
            _phase = Phase.Playing;
            _nextAuto = Time.time + AutoPlayDelay;
        }

        IEnumerator Play(Cell cell)
        {
            var before = _game.Board;
            var outcome = _game.Tap(cell, _rng);
            if (!outcome.Move.Valid)
            {
                _view.Nudge(cell);
                _audio.PlayOneShot(theme.invalid);
                yield break;
            }

            _busy = true;
            _game = outcome.Game;
            _hud.SetMoves(_game.MovesLeft);
            yield return _view.Play(outcome.Move, before, _audio, _shake);

            // Core rerolled a stuck board: redraw it as it is now.
            if (_game.Board != outcome.Move.Next) _view.Show(_game.Board);
            UpdateGoals();

            if (_game.Status == GameStatus.Won)
            {
                _audio.PlayOneShot(theme.win);
                yield return _view.Celebrate();
                _cleared = Mathf.Max(_cleared, _levelIndex + 1);
                PlayerPrefs.SetInt(ProgressKey, _cleared);
                PlayerPrefs.Save();
                _hud.ShowBanner($"{_levels[_levelIndex].patch} restored!");
                _hud.ShowStory(_levels[_levelIndex].outro);
                _phase = Phase.Won;
            }
            else if (_game.Status == GameStatus.Lost)
            {
                _audio.PlayOneShot(theme.lose);
                _hud.ShowBanner("Out of moves");
                _hud.ShowStory("So close! Let's try again, I believe in you!");
                _phase = Phase.Lost;
            }

            _nextAuto = Time.time + (_phase == Phase.Playing ? AutoPlayDelay : AutoReadDelay);
            _busy = false;
        }

        // The patch just won is shown bare first, then blooms, and Poppy hops to the next one.
        IEnumerator ReturnToMap()
        {
            _busy = true;
            var won = _levelIndex;
            ShowMap(won);
            yield return _map.Bloom(won, Mathf.Min(won + 1, _levels.Length - 1));
            _map.Show(_cleared, Mathf.Min(_cleared, _levels.Length - 1));
            _hud.SetHint(MapHint());
            _nextAuto = Time.time + AutoReadDelay;
            _busy = false;
        }

        void UpdateGoals()
        {
            int crates = 0, stones = 0;
            var b = _game.Board;
            for (var y = 0; y < b.Height; y++)
                for (var x = 0; x < b.Width; x++)
                {
                    var k = b.At(new Cell(x, y)).Kind;
                    if (k == TileKind.Crate) crates++;
                    else if (k == TileKind.Stone) stones++;
                }
            _hud.SetGoals(crates, stones);
        }

        // Portrait phones: fit the board's width with a margin, leave room for the level bar and Poppy.
        void FitCameraToBoard(Board board)
        {
            const float sideMargin = 0.5f;
            const float topSpace = 3.4f;
            const float bottomSpace = 1.0f;
            var byWidth = (board.Width + sideMargin * 2f) / _camera.aspect / 2f;
            var byHeight = (board.Height + topSpace + bottomSpace) / 2f;
            _camera.orthographicSize = Mathf.Max(byWidth, byHeight);
            _camera.transform.position = new Vector3(0f, (topSpace - bottomSpace) / 2f, -10f);
            _backdrop.Fit();
        }

        void FitCameraToMap()
        {
            var height = _map.Height(_levels.Length) + 5.2f;   // room for the logo on top and the hint below
            _camera.orthographicSize = Mathf.Max(height / 2f, 6f / _camera.aspect / 2f);
            _camera.transform.position = new Vector3(0f, 1.2f, -10f);
            _backdrop.Fit();
        }
    }
}

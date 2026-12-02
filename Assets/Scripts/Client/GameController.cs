using System;
using System.Collections;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Thin entry layer and screen flow (the design mockups):
    ///   Home -> Level start -> Playing -> Win -> Home      Home -> Tasks (spend stars) -> Home
    ///                                  -> Lose -> Try again (straight back to Playing)
    /// Reads taps, asks Core for results, hands them to the views. Rules live only in BlastPuzzle.Core.
    /// </summary>
    public sealed class GameController : MonoBehaviour
    {
        const string SaveKey = "bloom-blast.garden";
        const float AutoPlayDelay = 0.35f;
        const float AutoReadDelay = 2.2f;

        // Not "Screen": that name is taken by UnityEngine.Screen.
        enum Phase { Home, Tasks, LevelStart, Playing, Won, Lost }

        [SerializeField] Theme theme;

        BoardView _view;
        Backdrop _backdrop;
        AudioSource _audio;
        CameraShake _shake;
        Camera _camera;
        Ui _ui;
        HomeScreen _home;
        LevelStartScreen _levelStart;
        GameHud _hud;
        WinScreen _win;
        LoseScreen _lose;
        TasksScreen _tasks;

        LevelData[] _levels;
        GardenBook _book;
        Garden _garden;
        IRandom _rng;
        Core.Game _game;
        Goals _goals;
        Phase _phase;
        int _levelIndex;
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
            _book = GardenBook.Load(_levels.Length);
            _rng = new SystemRandom(Environment.TickCount);

            _backdrop = new GameObject("Backdrop").AddComponent<Backdrop>();
            _backdrop.Build(theme, _camera);
            _view = new GameObject("Board").AddComponent<BoardView>();
            _view.Init(theme);

            _ui = Ui.Create(theme, transform);
            _home = new HomeScreen(_ui);
            _tasks = new TasksScreen(_ui);
            _hud = new GameHud(_ui);
            _levelStart = new LevelStartScreen(_ui);
            _win = new WinScreen(_ui);
            _lose = new LoseScreen(_ui);

            // `-autoplay` plays by itself and `-capture <dir>` records frames: used for the README GIF.
            _autoPlay = Array.IndexOf(Environment.GetCommandLineArgs(), "-autoplay") >= 0;
            gameObject.AddComponent<DemoCapture>();
        }

        void Start()
        {
            Application.targetFrameRate = 60;
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-reset-progress") >= 0) PlayerPrefs.DeleteKey(SaveKey);
            _garden = Garden.Load(PlayerPrefs.GetString(SaveKey, ""));
            // `-progress cleared,stars,tasks` starts from a given save: QA and recordings of later levels.
            var args = Environment.GetCommandLineArgs();
            var at = Array.IndexOf(args, "-progress");
            if (at >= 0 && at + 1 < args.Length) _garden = Garden.Load(args[at + 1]);
            ShowHome();
        }

        void Update()
        {
            if (_busy) return;
            if (_autoPlay && Time.time >= _nextAuto)
            {
                AutoStep();
                return;
            }
            if (!PointerInput.TryGetTap(out var screen)) return;
            if (_ui.TryTap(screen) || _phase != Phase.Playing) return;
            var world = _camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -_camera.transform.position.z));
            if (_view.TryGetCell(world, out var cell)) StartCoroutine(Play(cell));
        }

        // ---- screens ------------------------------------------------------------------------------

        void HideAll()
        {
            _home.Hide();
            _tasks.Hide();
            _hud.Hide();
            _levelStart.Hide();
            _win.Hide();
            _lose.Hide();
        }

        void Enter(Phase phase)
        {
            _phase = phase;
            _nextAuto = Time.time + (phase == Phase.Playing ? AutoPlayDelay : AutoReadDelay);
        }

        void ShowHome()
        {
            HideAll();
            _view.gameObject.SetActive(false);
            FitCameraToScreen();
            _home.Show(_book, _garden, _levels.Length, OpenLevel, () => ShowTasks(Lines.HootAtHome(_book, _garden, _levels.Length), -1));
            Enter(Phase.Home);
        }

        void ShowTasks(string hootLine, int justDone)
        {
            HideAll();
            _tasks.Show(_book, _garden, hootLine, justDone, DoTask, ShowHome);
            Enter(Phase.Tasks);
        }

        void DoTask(int cost)
        {
            if (!_garden.CanAfford(cost))
            {
                _audio.PlayOneShot(theme.invalid);
                ShowTasks(Lines.HootNeedsStars(cost - _garden.Stars), -1);
                return;
            }
            var done = _garden.TasksDone;
            var area = _book.Locate(done).area;
            _garden = _garden.DoTask(cost);
            Save();
            _audio.PlayOneShot(theme.win);
            var finishedArea = _book.Locate(_garden.TasksDone).area != area || _garden.TasksDone == _book.TaskCount;
            var line = finishedArea
                ? $"Hoo! The {_book.areas[area].name.ToLowerInvariant()} is restored! Poppy is doing a happy dance."
                : Lines.HootAtHome(_book, _garden, _levels.Length);
            ShowTasks(line, done);
        }

        /// <summary>The next new level, or the last one again once all are cleared.</summary>
        void OpenLevel()
        {
            _levelIndex = Mathf.Min(_garden.Cleared, _levels.Length - 1);
            var level = _levels[_levelIndex];
            NewGame();
            _levelStart.Show(_levelIndex + 1, _book.AreaOfLevel(_levelIndex), _goals, level.moves, level.intro, BeginPlay, ShowHome);
            Enter(Phase.LevelStart);
        }

        void NewGame()
        {
            var level = _levels[_levelIndex];
            _game = Core.Game.Start(BoardText.Parse(level.rows, _rng), level.moves, _rng);
            _goals = Goals.Start(_game.Board);
        }

        void BeginPlay()
        {
            HideAll();
            _view.gameObject.SetActive(true);
            _view.Show(_game.Board);
            FitCameraToBoard(_game.Board);
            var opener = _levels[_levelIndex].hard ? "This one is tricky. Let's be clever!" : "You've got this!";
            _hud.Show(_levelIndex + 1, _game.MovesLeft, _goals, opener, ShowHome);
            Enter(Phase.Playing);
        }

        void Retry()
        {
            NewGame();
            BeginPlay();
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
            _goals = _goals.Recount(_game.Board);
            _hud.SetGoals(_goals);
            _hud.Say(Lines.PoppyInGame(_game, outcome.Move, _goals.Total), Lines.IsWorried(_game));

            if (_game.Status == GameStatus.Won)
            {
                _audio.PlayOneShot(theme.win);
                yield return _view.Celebrate();
                var earned = _levelIndex == _garden.Cleared;
                _garden = _garden.Win(_levelIndex);
                Save();
                HideAll();
                _win.Show(_levelIndex + 1, earned, _levels[_levelIndex].outro, ShowHome);
                Enter(Phase.Won);
            }
            else if (_game.Status == GameStatus.Lost)
            {
                _audio.PlayOneShot(theme.lose);
                HideAll();
                _lose.Show(_goals, Retry, ShowHome);
                Enter(Phase.Lost);
            }
            else
            {
                Enter(Phase.Playing);
            }
            _busy = false;
        }

        void Save()
        {
            PlayerPrefs.SetString(SaveKey, _garden.Save());
            PlayerPrefs.Save();
        }

        // Autoplay presses the same buttons a player would, so the recording shows the real flow.
        void AutoStep()
        {
            switch (_phase)
            {
                case Phase.Home:
                    var task = _book.Task(_garden.TasksDone);
                    if (task != null && _garden.CanAfford(task.cost)) ShowTasks(Lines.HootAtHome(_book, _garden, _levels.Length), -1);
                    else OpenLevel();
                    break;
                case Phase.Tasks:
                    var next = _book.Task(_garden.TasksDone);
                    if (next != null && _garden.CanAfford(next.cost)) DoTask(next.cost);
                    else ShowHome();
                    break;
                case Phase.LevelStart: BeginPlay(); break;
                case Phase.Playing:
                    if (GreedyBot.TryPickMove(_game.Board, out var move)) StartCoroutine(Play(move));
                    break;
                case Phase.Won: ShowHome(); break;
                case Phase.Lost: Retry(); break;
            }
        }

        // ---- camera -------------------------------------------------------------------------------

        /// <summary>Fits the board between the HUD's top and bottom bands, with a small margin.</summary>
        void FitCameraToBoard(Board board)
        {
            const float margin = 0.45f;   // frame plus a little air, in cells
            var screenPoints = Ui.DesignHeight;
            var top = GameHud.TopSpace / screenPoints;
            var bottom = GameHud.BottomSpace / screenPoints;
            var free = 1f - top - bottom;
            var byHeight = (board.Height + margin * 2f) / free;
            var byWidth = (board.Width + margin * 2f) / _camera.aspect;
            var height = Mathf.Max(byHeight, byWidth);
            _camera.orthographicSize = height / 2f;
            // Centre the board in the free band: shift the camera up by half the band difference.
            _camera.transform.position = new Vector3(0f, height * (top - bottom) / 2f, -10f);
            _backdrop.Fit();
        }

        void FitCameraToScreen()
        {
            _camera.orthographicSize = 8f;
            _camera.transform.position = new Vector3(0f, 0f, -10f);
            _backdrop.Fit();
        }
    }
}

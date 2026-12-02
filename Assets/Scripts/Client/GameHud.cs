using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Design screen 3, In game: moves (pink) and goals at the top, Poppy reacting at the bottom,
    /// pause back to the garden. The board itself is drawn in the world by BoardView.
    /// </summary>
    public sealed class GameHud
    {
        public const float TopSpace = 132f;      // design points the HUD covers at the top
        public const float BottomSpace = 128f;   // and at the bottom

        readonly Ui _ui;
        readonly RectTransform _layer;
        Text _moves;
        Text _line;
        Image _poppy;
        RectTransform _goalPanel;
        Motion _poppyMotion;

        public GameHud(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("GameHud");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(int number, int moves, Goals goals, string line, Action onPause)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;

            var badge = Ui.Top(_ui.Image(_layer, t.badgePink, "Moves").rectTransform, 12, 16, 104, 110);
            Ui.InCentre(_ui.Label(badge, "MOVES", 13, Color.white).rectTransform, 16, 100, 18);
            _moves = _ui.Label(badge, "", 46, Color.white);
            Ui.Ink(_moves, t.pinkDark, 0f, 3f);
            Ui.InCentre(_moves.rectTransform, 34, 100, 56);

            _goalPanel = Ui.Top(_ui.Image(_layer, t.panel, "Goals").rectTransform, 126, 16, 252, 104);
            Ui.In(_ui.Label(_goalPanel, $"GOALS · LEVEL {number}", 13, t.inkSoft, TextAnchor.MiddleLeft).rectTransform, 16, 10, 220, 18);

            _poppy = Widgets.Character(_ui, _layer, t.poppy, "Poppy");
            Ui.Bottom(_poppy.rectTransform, 14, 26, 88, 88);
            _poppyMotion = Motion.Add(_poppy, Motion.Kind.Bob);
            var bubble = Ui.Bottom(Ui.New("PoppySays", _layer), 108, 30, 206, 84);
            _line = Widgets.Bubble(_ui, bubble, line, 16);

            var pause = Widgets.IconButton(_ui, _layer, t.iconPause, onPause);
            Ui.Bottom(pause.rectTransform, 324, 34, 52, 56);

            SetMoves(moves);
            SetGoals(goals);
        }

        public void SetMoves(int moves) => _moves.text = moves.ToString();

        public void SetGoals(Goals goals)
        {
            for (var i = _goalPanel.childCount - 1; i >= 1; i--) UnityEngine.Object.Destroy(_goalPanel.GetChild(i).gameObject);
            var t = _ui.Theme;
            var x = 16f;
            foreach (var (kind, count) in goals.Kinds())
            {
                Ui.In(_ui.Image(_goalPanel, kind == Goals.Kind.Crate ? t.crate : t.stone, "Icon").rectTransform, x, 42, 40, 40);
                if (count == 0) Ui.In(_ui.Image(_goalPanel, t.iconCheck, "Done").rectTransform, x + 46, 48, 28, 28);
                else Ui.In(_ui.Label(_goalPanel, count.ToString(), 28, t.ink, TextAnchor.MiddleLeft).rectTransform, x + 46, 42, 50, 40);
                x += 110f;
            }
        }

        /// <summary>Poppy says a new line; worried Poppy trembles instead of bobbing.</summary>
        public void Say(string line, bool worried)
        {
            if (!string.IsNullOrEmpty(line) && line != _line.text)
            {
                _line.text = line;
                _ui.PopIn(_line.transform.parent, 0.25f);
            }
            _poppyMotion.kind = worried ? Motion.Kind.Worry : Motion.Kind.Bob;
            if (!worried) _poppy.transform.localRotation = Quaternion.identity;
        }
    }
}

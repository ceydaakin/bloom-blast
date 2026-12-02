using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// In game: moves on the left, goals on the right, Poppy reacting at the bottom, pause back to the
    /// garden. Moves turn orange and pulse at 5 or fewer, and Poppy's face turns worried with them.
    /// The board itself is drawn in the world by BoardView.
    /// </summary>
    public sealed class GameHud
    {
        public const float TopSpace = 132f;      // design points the HUD covers at the top
        public const float BottomSpace = 140f;   // and at the bottom

        const int LowMoves = 5;

        readonly Ui _ui;
        readonly RectTransform _layer;
        Text _moves;
        Motion _movesPulse;
        Text _line;
        CharacterView _poppy;
        RectTransform _goalRow;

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

            var movesCard = Ui.Top(_ui.Image(_layer, t.card, "Moves").rectTransform, 16, 20, 112, 96);
            _ui.LabelIn(movesCard, "MOVES", 11, t.muted, 0, 16, 112, 16, TextAnchor.MiddleCenter, Ui.Face.Mono);
            _moves = _ui.LabelIn(movesCard, "", 46, t.ink, 0, 34, 112, 52, TextAnchor.MiddleCenter, Ui.Face.Serif);
            _movesPulse = Motion.Add(_moves, Motion.Kind.Pulse, 2f);

            var goalsCard = Ui.Top(_ui.Image(_layer, t.card, "Goals").rectTransform, 138, 20, 236, 96);
            _ui.LabelIn(goalsCard, "GOALS", 11, t.muted, 16, 12, 100, 16, TextAnchor.MiddleLeft, Ui.Face.Mono);
            _ui.LabelIn(goalsCard, $"LEVEL {number}", 11, t.muted, 100, 12, 120, 16, TextAnchor.MiddleRight, Ui.Face.Mono);
            _goalRow = Ui.In(Ui.New("Row", goalsCard), 16, 40, 210, 44);

            var poppyBox = Ui.Bottom(Ui.New("Poppy", _layer), 16, 40, 72, 86);
            _poppy = Widgets.Character(_ui, poppyBox, Who.Poppy, Mood.Talk);
            var bubble = Ui.Bottom(Ui.New("PoppySays", _layer), 98, 44, 214, 78);
            _line = Widgets.Bubble(_ui, bubble, null, line, 15, cream: true);

            var pause = Widgets.IconButton(_ui, _layer, t.iconPause, onPause);
            Ui.Bottom(pause.rectTransform, 322, 56, 52, 52);

            SetMoves(moves);
            SetGoals(goals);
        }

        public void SetMoves(int moves)
        {
            var low = moves <= LowMoves;
            _moves.text = moves.ToString();
            _moves.color = low ? _ui.Theme.orange : _ui.Theme.ink;
            _movesPulse.enabled = low;
            if (!low) _moves.transform.localScale = Vector3.one;
        }

        public void SetGoals(Goals goals)
        {
            for (var i = _goalRow.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(_goalRow.GetChild(i).gameObject);
            var t = _ui.Theme;
            var x = 0f;
            foreach (var (kind, count) in goals.Kinds())
            {
                Ui.In(_ui.Image(_goalRow, kind == Goals.Kind.Crate ? t.crate : t.stone, "Icon").rectTransform, x, 3, 38, 38);
                if (count == 0)
                {
                    var tick = Ui.In(_ui.Image(_goalRow, t.pillDark, "Done").rectTransform, x + 44, 9, 26, 26);
                    Ui.In(_ui.Image(tick, t.iconCheck, "Check").rectTransform, 5, 5, 16, 16).GetComponent<Image>().color = t.cream;
                }
                else
                {
                    _ui.LabelIn(_goalRow, count.ToString(), 26, t.ink, x + 44, 0, 50, 44, TextAnchor.MiddleLeft, Ui.Face.Serif);
                }
                x += 100f;
            }
        }

        /// <summary>Poppy says a new line (null keeps the old one); worried Poppy shivers with a worried face.</summary>
        public void Say(string line, bool worried)
        {
            if (!string.IsNullOrEmpty(line) && line != _line.text)
            {
                _line.text = line;
                _ui.PopIn(_line.transform.parent.parent, 0.25f);
            }
            var mood = worried ? Mood.Worried : Mood.Talk;
            if (_poppy.Mood != mood) _poppy.Set(mood);
        }
    }
}

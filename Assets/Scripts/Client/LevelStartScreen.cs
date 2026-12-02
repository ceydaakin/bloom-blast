using System;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>Level start: where we are in the story, what to clear, how many moves, Poppy's tip, Play.</summary>
    public sealed class LevelStartScreen
    {
        const float PanelWidth = 350f;
        const float TileWidth = 148f;

        readonly Ui _ui;
        readonly RectTransform _layer;

        public LevelStartScreen(Ui ui)
        {
            _ui = ui;
            _layer = ui.Layer("LevelStart");
        }

        public void Hide() => _layer.gameObject.SetActive(false);

        public void Show(int number, string area, Goals goals, int moves, string tip, Action onPlay, Action onClose)
        {
            _ui.Clear(_layer);
            _layer.gameObject.SetActive(true);
            var t = _ui.Theme;
            _ui.Shade(_layer, new Color(0.18f, 0.125f, 0.024f, 0.48f));

            var kinds = goals.Kinds();
            var tiles = kinds.Count + 1;   // every obstacle kind, then the moves
            var rows = (tiles + 1) / 2;
            var goalsTop = 124f;
            var tipTop = goalsTop + 22f + rows * 82f + 4f;
            var playTop = tipTop + 100f;
            var height = playTop + 72f + 22f;

            var panel = Ui.Top(_ui.Image(_layer, t.panel, "Panel").rectTransform, 20, 132, PanelWidth, height);
            var inArea = (number - 1) % GardenBook.LevelsPerArea + 1;
            _ui.LabelIn(panel, $"{area.ToUpperInvariant()} · {inArea} OF {GardenBook.LevelsPerArea}", 12, t.muted,
                0, 30, PanelWidth, 18, TextAnchor.MiddleCenter, Ui.Face.Mono);
            _ui.LabelIn(panel, $"Level {number}", 44, t.ink, 0, 50, PanelWidth, 54, TextAnchor.MiddleCenter, Ui.Face.Serif);

            _ui.LabelIn(panel, "GOALS", 11, t.muted, 22, goalsTop, 200, 16, TextAnchor.MiddleLeft, Ui.Face.Mono);
            for (var i = 0; i < tiles; i++)
            {
                var x = 22f + i % 2 * (TileWidth + 10f);
                var y = goalsTop + 22f + i / 2 * 82f;
                if (i < kinds.Count)
                {
                    var (kind, count) = kinds[i];
                    var crate = kind == Goals.Kind.Crate;
                    Widgets.GoalTile(_ui, panel, x, y, TileWidth, crate ? t.crate : t.stone, count, crate ? "crates" : "boulders");
                }
                else
                {
                    Widgets.MovesTile(_ui, panel, x, y, TileWidth, moves);
                }
            }

            Widgets.Character(_ui, Ui.In(Ui.New("Poppy", panel), 22, tipTop, 64, 77), Who.Poppy, Mood.Talk);
            var bubble = Ui.In(Ui.New("Tip", panel), 98, tipTop, 230, 88);
            Widgets.Bubble(_ui, bubble, "Poppy", tip, 14);
            _ui.PopIn(bubble, 0.4f, 0.35f);

            var play = Widgets.Primary(_ui, panel, "Play", 28, onPlay);
            Ui.In(play.rectTransform, 22, playTop, PanelWidth - 44, 72);
            Motion.Add(play, Motion.Kind.Pulse, 0.5f);

            var close = Widgets.IconButton(_ui, panel, t.iconClose, onClose);
            Ui.In(close.rectTransform, PanelWidth - 56, 12, 44, 44);
            _ui.PopIn(panel);
        }
    }
}

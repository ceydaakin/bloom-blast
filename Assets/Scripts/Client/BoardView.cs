using System.Collections;
using System.Collections.Generic;
using BlastPuzzle.Core;
using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// Draws a Board with sprites and plays a MoveResult as animation. Holds no game rules:
    /// everything it shows comes from Core.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        const float TileFill = 0.88f;      // share of a cell the tile sprite covers
        const float CellFill = 0.95f;      // soil squares leave a thin gap, like the design's 3 pt grid gap
        const float FrameMargin = 0.28f;   // wooden frame around the board, in cells
        const float PopTime = 0.16f;
        const float MergeTime = 0.12f;
        const float FallSpeed = 0.07f;     // seconds per cell fallen
        const float MinFallTime = 0.18f;

        Theme _theme;
        ParticleSystem _particles;
        Transform _cells;
        Transform _tilesRoot;
        readonly Dictionary<Cell, SpriteRenderer> _tiles = new Dictionary<Cell, SpriteRenderer>();
        int _width;
        int _height;
        int _running;

        public float BoardTop => (_height - 1) / 2f + 0.5f;
        public float BoardWidth => _width;

        public void Init(Theme theme)
        {
            _theme = theme;
            _particles = CreateParticles(theme.particleMaterial);
        }

        public void Show(Board board)
        {
            if (_cells != null) Destroy(_cells.gameObject);
            if (_tilesRoot != null) Destroy(_tilesRoot.gameObject);
            _tiles.Clear();
            _width = board.Width;
            _height = board.Height;

            _cells = new GameObject("Cells").transform;
            _cells.SetParent(transform, false);
            _tilesRoot = new GameObject("Tiles").transform;
            _tilesRoot.SetParent(transform, false);

            // New cubes fall in from above the board; the mask hides them until they cross the top edge.
            var mask = new GameObject("Mask").AddComponent<SpriteMask>();
            mask.transform.SetParent(_cells, false);
            mask.sprite = _theme.cell;
            var maskSize = _theme.cell.bounds.size;
            mask.transform.localScale = new Vector3(_width / maskSize.x, _height / maskSize.y, 1f);

            var frame = MakeSprite("Frame", _theme.frame, _cells, -1);
            frame.drawMode = SpriteDrawMode.Sliced;
            frame.size = new Vector2(_width + FrameMargin * 2f, _height + FrameMargin * 2f);

            for (var y = 0; y < _height; y++)
                for (var x = 0; x < _width; x++)
                {
                    var c = new Cell(x, y);
                    var bg = MakeSprite("cell", _theme.cell, _cells, 0);
                    bg.color = (x + y) % 2 == 0 ? _theme.cellLight : _theme.cellDark;   // the design's checkered tray
                    bg.transform.localPosition = Pos(c);
                    Fit(bg, CellFill);
                    var tile = board.At(c);
                    if (!tile.IsEmpty) _tiles[c] = MakeTile(tile, c);
                }
        }

        public bool TryGetCell(Vector3 world, out Cell cell)
        {
            var local = transform.InverseTransformPoint(world);
            var x = Mathf.RoundToInt(local.x + (_width - 1) / 2f);
            var y = Mathf.RoundToInt(local.y + (_height - 1) / 2f);
            cell = new Cell(x, y);
            return x >= 0 && y >= 0 && x < _width && y < _height;
        }

        /// <summary>Plays one move: pop, damage, rocket, fall, refill. Yields until every tween ends.</summary>
        public IEnumerator Play(MoveResult move, Board before, AudioSource audio, CameraShake shake)
        {
            var tappedRocket = false;
            foreach (var c in move.Cleared)
                if (TileKinds.IsRocket(before.At(c).Kind)) tappedRocket = true;

            if (tappedRocket)
            {
                audio.PlayOneShot(_theme.rocketSound);
                shake.Shake(0.25f, 0.18f);
            }
            else
            {
                audio.PlayOneShot(_theme.pop);
            }

            // Cubes that will form a rocket slide into the tapped cell first.
            if (move.RocketSpawned.HasValue)
            {
                var target = Pos(move.RocketSpawned.Value);
                foreach (var c in move.Cleared) Launch(MoveTo(_tiles[c].transform, target, MergeTime, Tween.InQuad));
                yield return WaitAll();
            }

            foreach (var c in move.Cleared)
            {
                var tile = _tiles[c];
                _tiles.Remove(c);
                Burst(tile.transform.position, Theme.ParticleColour(before.At(c).Kind), 8);
                Launch(PopAndDestroy(tile));
            }

            foreach (var d in move.Damaged)
            {
                if (!_tiles.TryGetValue(d.Cell, out var tile)) continue;
                if (d.HpLeft > 0)
                {
                    // A tough crate cracks: it loses its straps and becomes a plain crate.
                    tile.sprite = _theme.SpriteFor(new Tile(TileKind.Crate, d.HpLeft));
                    Fit(tile, TileFill);
                    audio.PlayOneShot(_theme.crateBreak);
                    Burst(tile.transform.position, Theme.ParticleColour(TileKind.Crate), 6);
                    Launch(Wiggle(tile.transform));
                    continue;
                }
                _tiles.Remove(d.Cell);
                audio.PlayOneShot(_theme.crateBreak);
                Burst(tile.transform.position, Theme.ParticleColour(before.At(d.Cell).Kind), 14);
                Launch(PopAndDestroy(tile));
            }
            yield return WaitAll();

            if (move.RocketSpawned.HasValue)
            {
                var c = move.RocketSpawned.Value;
                // The rocket may fall with gravity: read its kind where it lands, not where it was made
                // (that cell can hold a gem by the end of the move).
                var landed = c;
                foreach (var f in move.Falls)
                    if (f.From == c) landed = f.To;
                var rocket = MakeTile(move.Next.At(landed), c);
                _tiles[c] = rocket;
                Launch(ScaleIn(rocket.transform));
            }

            // Falls are reported in column order, bottom up, so a tile's target is always free.
            foreach (var f in move.Falls)
            {
                var tile = _tiles[f.From];
                _tiles.Remove(f.From);
                _tiles[f.To] = tile;
                Launch(Drop(tile.transform, Pos(f.To), f.From.Y - f.To.Y));
            }

            // New cubes start stacked above the board in the order they fill each column.
            var spawnRank = new Dictionary<int, int>();
            foreach (var s in move.Spawned)
            {
                spawnRank.TryGetValue(s.Cell.X, out var rank);
                spawnRank[s.Cell.X] = rank + 1;
                var tile = MakeTile(new Tile(s.Kind), s.Cell);
                var start = Pos(new Cell(s.Cell.X, _height + rank));
                tile.transform.localPosition = start;
                _tiles[s.Cell] = tile;
                Launch(Drop(tile.transform, Pos(s.Cell), _height + rank - s.Cell.Y));
            }
            yield return WaitAll();
        }

        public void Nudge(Cell cell)
        {
            if (_tiles.TryGetValue(cell, out var tile)) Launch(Wiggle(tile.transform));
        }

        public IEnumerator Celebrate()
        {
            foreach (var tile in _tiles.Values)
            {
                Burst(tile.transform.position, Color.white, 3);
                Launch(Wiggle(tile.transform));
            }
            yield return WaitAll();
        }

        Vector3 Pos(Cell c) => new Vector3(c.X - (_width - 1) / 2f, c.Y - (_height - 1) / 2f, 0f);

        SpriteRenderer MakeTile(Tile tile, Cell c)
        {
            var kind = tile.Kind;
            var sr = MakeSprite(kind.ToString(), _theme.SpriteFor(tile), _tilesRoot, 1);
            sr.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            sr.transform.localPosition = Pos(c);
            Fit(sr, TileFill);
            if (kind == TileKind.RocketV) sr.transform.localRotation = Quaternion.Euler(0, 0, 90);
            return sr;
        }

        static SpriteRenderer MakeSprite(string name, Sprite sprite, Transform parent, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        // Scales a sprite so its longest side covers `fill` of one cell.
        static void Fit(SpriteRenderer sr, float fill)
        {
            var size = sr.sprite.bounds.size;
            var s = fill / Mathf.Max(size.x, size.y);
            sr.transform.localScale = new Vector3(s, s, 1f);
        }

        void Launch(IEnumerator routine) => StartCoroutine(Track(routine));

        IEnumerator Track(IEnumerator routine)
        {
            _running++;
            yield return routine;
            _running--;
        }

        IEnumerator WaitAll()
        {
            while (_running > 0) yield return null;
        }

        static IEnumerator MoveTo(Transform t, Vector3 target, float time, System.Func<float, float> ease)
        {
            var from = t.localPosition;
            yield return Tween.Run(time, ease, k => t.localPosition = Vector3.LerpUnclamped(from, target, k));
        }

        static IEnumerator Drop(Transform t, Vector3 target, int cells)
        {
            var time = Mathf.Max(MinFallTime, cells * FallSpeed);
            yield return MoveTo(t, target, time, Tween.OutBounce);
        }

        static IEnumerator PopAndDestroy(SpriteRenderer sr)
        {
            var t = sr.transform;
            var from = t.localScale;
            yield return Tween.Run(PopTime, Tween.InBack, k => t.localScale = from * (1f - k));
            Destroy(sr.gameObject);
        }

        static IEnumerator ScaleIn(Transform t)
        {
            var to = t.localScale;
            yield return Tween.Run(0.25f, Tween.OutBack, k => t.localScale = to * k);
        }

        static IEnumerator Wiggle(Transform t)
        {
            var baseRot = t.localRotation;
            yield return Tween.Run(0.25f, Tween.Linear,
                k => t.localRotation = baseRot * Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI * 4f) * 12f * (1f - k)));
        }

        void Burst(Vector3 at, Color colour, int count)
        {
            for (var i = 0; i < count; i++)
            {
                var dir = Random.insideUnitCircle.normalized * Random.Range(2f, 4.5f) + Vector2.up * 2f;
                _particles.Emit(new ParticleSystem.EmitParams
                {
                    position = at,
                    velocity = dir,
                    startColor = colour,
                    startSize = Random.Range(0.18f, 0.35f),
                    startLifetime = Random.Range(0.35f, 0.6f),
                    rotation = Random.Range(0f, 360f),
                }, 1);
            }
        }

        ParticleSystem CreateParticles(Material material)
        {
            var go = new GameObject("Particles");
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1.2f;
            main.maxParticles = 512;
            var emission = ps.emission;
            emission.enabled = false;
            var shape = ps.shape;
            shape.enabled = false;
            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = material;
            renderer.sortingOrder = 5;
            return ps;
        }
    }
}

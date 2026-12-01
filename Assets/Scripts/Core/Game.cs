namespace BlastPuzzle.Core
{
    public enum GameStatus { Playing, Won, Lost }

    /// <summary>A level in progress: the board, the moves left and whether it is over. Immutable.</summary>
    public sealed class Game
    {
        public readonly Board Board;
        public readonly int MovesLeft;
        public readonly GameStatus Status;

        public Game(Board board, int moves)
            : this(board, moves, board.ObstacleCount == 0 ? GameStatus.Won : GameStatus.Playing) { }

        Game(Board board, int moves, GameStatus status)
        {
            Board = board;
            MovesLeft = moves;
            Status = status;
        }

        /// <summary>Starts a level, making sure the first board has a move.</summary>
        public static Game Start(Board board, int moves, IRandom rng) => new Game(Unstick(board, rng), moves);

        public TapOutcome Tap(Cell cell, IRandom rng)
        {
            if (Status != GameStatus.Playing) return new TapOutcome(this, MoveResult.Invalid(Board));

            var move = Board.Tap(cell, rng);
            if (!move.Valid) return new TapOutcome(this, move);

            var moves = MovesLeft - 1;
            var status = move.Next.ObstacleCount == 0 ? GameStatus.Won
                : moves == 0 ? GameStatus.Lost
                : GameStatus.Playing;
            var board = status == GameStatus.Playing ? Unstick(move.Next, rng) : move.Next;
            return new TapOutcome(new Game(board, moves, status), move);
        }

        const int RerollAttempts = 10;

        // A board with no valid tap would soft-lock the level. Reroll the cube colours a few times,
        // then force a pair, so the player always has a move. The view redraws Board after a reroll.
        static Board Unstick(Board board, IRandom rng)
        {
            for (var i = 0; i < RerollAttempts && !board.HasMove; i++) board = board.RerollCubes(rng);
            return board.HasMove ? board : board.ForcePair();
        }
    }

    public readonly struct TapOutcome
    {
        public readonly Game Game;
        public readonly MoveResult Move;
        public TapOutcome(Game game, MoveResult move) { Game = game; Move = move; }
    }
}

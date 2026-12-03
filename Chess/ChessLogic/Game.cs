using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class Game
    {
        public Board Board { get; private set; }
        public bool IsWhiteTurn { get; private set; }
        public GameState CurrentState { get; private set; }

        public Game(bool FENGame = false, Board? board = null, bool isWhiteTurn = true)
        {
            if (!FENGame)
            {
                Board = SetupBoard.Setup();
                IsWhiteTurn = true;
                CurrentState = GameState.Playing;
            }
            else
            {
                Board = board == null ? SetupBoard.Setup() : board;
                IsWhiteTurn = isWhiteTurn;
                CurrentState = CheckState();
            }
        }
        /// <summary>
        /// Attempts to move a piece between two board positions.
        /// </summary>
        /// <remarks>The turn changes to the opposing player only after a successful move.</remarks>
        /// <param name="startPosition">The starting position of the piece.</param>
        /// <param name="endPosition">The destination position of the piece.</param>
        /// <returns><see langword="true"/> if the piece moved successfully; otherwise, <see langword="false"/>.</returns>
        public bool TryMove(Position startPosition, Position endPosition)
        {
            Piece? startPiece = Board.GetPiece(startPosition);
            if (startPiece == null || startPiece.IsWhite != IsWhiteTurn)
            {
                return false;
            }
            if (Board.MovePiece(startPosition, endPosition))
            {
                for (int row = 0; row < 8; row++)
                {
                    for (int column = 0; column < 8; column++)
                    {
                        if (Board.GetPiece(new Position(row, column)) is Pawn toEditPawn)
                        {
                            toEditPawn.EnPassantable = false;
                        }
                    }
                }

                if (startPiece is King king)
                {
                    king.HasMoved = true;
                }
                if (startPiece is Rook rook)
                {
                    rook.HasMoved = true;
                }
                if (startPiece is Pawn pawn && Math.Abs(startPosition.Row - endPosition.Row) == 2)
                {
                    pawn.EnPassantable = true;
                }

                IsWhiteTurn = !IsWhiteTurn;
                CurrentState = CheckState();
                return true;
            }
            return false;
        }
        /// <summary>
        /// Gets the legal moves for the piece at the specified position.
        /// </summary>
        /// <param name="position">The position containing the piece.</param>
        /// <returns>The legal moves for the piece when it belongs to the player whose turn it is; otherwise, <see
        /// langword="null"/>.</returns>
        public List<Position>? GetLegalMovesFrom(Position position)
        {
            Piece? piece = Board.GetPiece(position);
            if (piece == null || piece.IsWhite != IsWhiteTurn)
            {
                return null;
            }
            return GetLegalMoves.GetMoves(piece, Board);
        }
        /// <summary>
        /// Determines the current state of the chess game.
        /// </summary>
        /// <returns>The game state based on the presence of legal moves and whether the current player's king is in check.</returns>
        private GameState CheckState()
        {
            return (IsCheck.Check(Board, IsWhiteTurn), HasLegalMoves.Check(IsWhiteTurn, Board)) switch
            {
                (true, false) => GameState.Checkmate,
                (false, false) => GameState.Stalemate,
                (true, true) => GameState.Check,
                (false, true) => GameState.Playing
            };
        }
        public void RefreshState()
        {
            CurrentState = CheckState();
        }

        public Piece? CheckPromotions()
        {
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = Board.GetPiece(new Position(row, column));
                    if (piece?.Type == PieceType.Pawn && piece?.Position.Row == (piece?.IsWhite == true ? 0 : 7))
                    {
                        return piece;
                    }
                }
            }
            return null;
        }
    }
}
// hello peak
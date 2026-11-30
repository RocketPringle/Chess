using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    public class Board
    {
        public Piece?[,] BoardState { get; private set; }

        public Board(Piece?[,] initialState)
        {
            BoardState = initialState;
        }
        /// <summary>
        /// Gets the piece at the specified position.
        /// </summary>
        /// <param name="position">The position on the board.</param>
        /// <returns>The piece at the specified position, or <see langword="null"/> if the position is empty.</returns>
        // ty cop[ilot
        public Piece? GetPiece(Position position)
        {
            if (position.Row < 0 || position.Row >= 8 || position.Column < 0 || position.Column >= 8)
            {
                return null;
            }

            return BoardState[position.Row, position.Column];
        }

        public bool MovePiece(Position start, Position end)
        {
            Piece? piece = GetPiece(start);
            if (piece == null || start.Equals(end) || GetPiece(end)?.IsWhite == piece.IsWhite)
            {
                return false;
            }

            if (!MoveLegalityChecker.Check(start, end, piece, this))
            {
                return false;
            }

            BoardState[start.Row, start.Column] = null;
            BoardState[end.Row, end.Column] = piece;
            piece.SetPosition(end);
            return true;
        }

        public void MovePieceUnchecked(Position start, Position end)
        {
            Piece? piece = GetPiece(start);
            if (piece == null)
            {
                return;
            }

            BoardState[start.Row, start.Column] = null;
            BoardState[end.Row, end.Column] = piece;
            piece.SetPosition(end);
        }

        public Board Clone()
        {
            Piece?[,] state = new Piece?[8, 8];

            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = BoardState[row, column];
                    if (piece == null)
                    {
                        continue;
                    }

                    Position position = new Position(row, column);
                    state[row, column] = piece.Type switch
                    {
                        PieceType.Pawn => new Pawn(position, piece.IsWhite),
                        PieceType.Knight => new Knight(position, piece.IsWhite),
                        PieceType.Bishop => new Bishop(position, piece.IsWhite),
                        PieceType.Rook => new Rook(position, piece.IsWhite),
                        PieceType.Queen => new Queen(position, piece.IsWhite),
                        PieceType.King => new King(position, piece.IsWhite),
                        _ => null
                    };
                }
            }

            return new Board(state);
        }
    }
}

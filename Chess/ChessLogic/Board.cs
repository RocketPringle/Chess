using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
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

        internal bool MovePiece(Position start, Position end, Game game)
        {
            Piece? piece = GetPiece(start);
            if (piece == null || start.Equals(end) || GetPiece(end)?.IsWhite == piece.IsWhite)
            {
                return false;
            }
            else if ((object)piece is King king && start.Row == end.Row && Math.Abs(start.Column - end.Column) == 2)
            {
                bool kingside = end.Column > start.Column;
                int homeRow = king.IsWhite ? 7 : 0;
                Position rookStart = new Position(homeRow, kingside ? 7 : 0);
                Position rookEnd = new Position(homeRow, kingside ? 5 : 3);

                if (GetPiece(rookStart) is not Rook rook ||
                    !MoveLegalityChecker.CanCastle(king, rook, start, end, this))
                {
                    return false;
                }

                MovePieceUnchecked(rookStart, rookEnd);
                rook.HasMoved = true;
            }
            else if (!MoveLegalityChecker.Check(start, end, piece, this))
            {
                return false;
            }
            else if (piece is Pawn && GetPiece(new Position(start.Row, end.Column)) is Pawn adjacentPawn && adjacentPawn.EnPassantable)
            {
                Position capturedPawnPosition = new Position(start.Row, end.Column);
                BoardState[capturedPawnPosition.Row, capturedPawnPosition.Column] = null;
            }

            if (piece is Pawn || GetPiece(end) != null)
            {
                game.The50MoveRuleCounter = 0;
            }
            else if (!game.IsWhiteTurn)
            {
                game.The50MoveRuleCounter++;
            }

            BoardState[start.Row, start.Column] = null;
            BoardState[end.Row, end.Column] = piece;
            piece.SetPosition(end);

            if (piece is King movedKing)
            {
                movedKing.HasMoved = true;
            }
            else if (piece is Rook movedRook)
            {
                movedRook.HasMoved = true;
            }

            return true;
        }

        public void MovePieceUnchecked(Position start, Position end)
        {
            Piece? piece = GetPiece(start);
            if (piece == null)
            {
                return;
            }
            else if (piece is Pawn && GetPiece(new Position(start.Row, end.Column)) is Pawn adjacentPawn && adjacentPawn.EnPassantable)
            {
                Position capturedPawnPosition = new Position(start.Row, end.Column);
                BoardState[capturedPawnPosition.Row, capturedPawnPosition.Column] = null;
            }

            BoardState[start.Row, start.Column] = null;
            BoardState[end.Row, end.Column] = piece;
            piece.SetPosition(end);
        }

        public void SetPiece(Position position, PieceType type, bool isWhite)
        {
            Piece? piece = type switch
            {
                PieceType.Queen => new Queen(position, isWhite),
                PieceType.Bishop => new Bishop(position, isWhite),
                PieceType.Knight => new Knight(position, isWhite),
                PieceType.Rook => new Rook(position, isWhite),
                PieceType.Pawn => new Pawn(position, isWhite),
                _ => null
            };
            BoardState[position.Row, position.Column] = piece;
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
                        PieceType.Pawn => new Pawn(position, piece.IsWhite)
                        {
                            EnPassantable = piece is Pawn pawn && pawn.EnPassantable
                        },
                        PieceType.Knight => new Knight(position, piece.IsWhite),
                        PieceType.Bishop => new Bishop(position, piece.IsWhite),
                        PieceType.Rook => new Rook(position, piece.IsWhite)
                        {
                            HasMoved = piece is Rook rook && rook.HasMoved
                        },
                        PieceType.Queen => new Queen(position, piece.IsWhite),
                        PieceType.King => new King(position, piece.IsWhite)
                        {
                            HasMoved = piece is King king && king.HasMoved
                        },
                        _ => null
                    };
                }
            }

            return new Board(state);
        }
    }
}

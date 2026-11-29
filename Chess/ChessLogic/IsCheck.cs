using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class IsCheck
    {
        public static bool Check(Board board, bool isWhiteTurn)
        {
            Position kingPosition = GetKing.Find(board, isWhiteTurn).Position;

            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = board.GetPiece(new Position(row, column));
                    if (piece != null && piece.IsWhite != isWhiteTurn && Attacks(board, piece, kingPosition))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool Attacks(Board board, Piece piece, Position target)
        {
            Position start = piece.Position;

            return piece.Type switch
            {
                PieceType.Pawn => Math.Abs(target.Column - start.Column) == 1 &&
                                   target.Row - start.Row == (piece.IsWhite ? 1 : -1),
                PieceType.Knight => (Math.Abs(target.Row - start.Row) + Math.Abs(target.Column - start.Column) == 3) &&
                                    target.Row != start.Row && target.Column != start.Column,
                PieceType.Rook => IsClearLine(board, start, target) &&
                                  (start.Row == target.Row || start.Column == target.Column),
                PieceType.Bishop => IsClearLine(board, start, target) &&
                                    Math.Abs(start.Row - target.Row) == Math.Abs(start.Column - target.Column),
                PieceType.Queen => IsClearLine(board, start, target) &&
                                   (start.Row == target.Row || start.Column == target.Column ||
                                    Math.Abs(start.Row - target.Row) == Math.Abs(start.Column - target.Column)),
                PieceType.King => Math.Abs(start.Row - target.Row) <= 1 &&
                                  Math.Abs(start.Column - target.Column) <= 1,
                _ => false
            };
        }

        private static bool IsClearLine(Board board, Position start, Position target)
        {
            int rowDirection = Math.Sign(target.Row - start.Row);
            int columnDirection = Math.Sign(target.Column - start.Column);

            if (start.Row != target.Row && start.Column != target.Column &&
                Math.Abs(start.Row - target.Row) != Math.Abs(start.Column - target.Column))
            {
                return false;
            }

            int row = start.Row + rowDirection;
            int column = start.Column + columnDirection;
            while (row != target.Row || column != target.Column)
            {
                if (board.GetPiece(new Position(row, column)) != null)
                {
                    return false;
                }

                row += rowDirection;
                column += columnDirection;
            }

            return true;
        }
    }
}

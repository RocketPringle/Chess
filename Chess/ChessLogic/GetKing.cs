using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class GetKing
    {
        public static Piece Find(Board board, bool isWhite)
        {
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = board.GetPiece(new Position(row, column));
                    if (piece != null && piece.Type == PieceType.King && piece.IsWhite == isWhite)
                    {
                        return piece;
                    }
                }
            }

            throw new InvalidOperationException("The board does not contain a king for the specified side.");
        }
    }
}

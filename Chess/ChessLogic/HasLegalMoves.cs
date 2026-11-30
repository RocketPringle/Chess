using Chess.ChessLogic.Pieces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic
{
    internal class HasLegalMoves
    {
        public static bool Check(bool isWhiteTurn, Board board)
        {
            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = board.GetPiece(new Position(row, column));
                    if (piece != null && piece.IsWhite == isWhiteTurn &&
                        GetLegalMoves.GetMoves(piece, board).Count > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}

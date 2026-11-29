using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class IsCheckmate
    {
        public static bool Check(Board board, bool isWhiteTurn)
        {
            if (!IsCheck.Check(board, isWhiteTurn))
            {
                return false;
            }

            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = board.GetPiece(new Position(row, column));
                    if (piece != null && piece.IsWhite == isWhiteTurn &&
                        GetLegalMoves.GetMoves(piece, board).Count > 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}

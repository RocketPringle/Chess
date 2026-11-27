using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class IsCheck
    {
        public bool Check(Board board, bool isWhiteTurn)
        {
            Position kingPos = GetKing.Find(board, !isWhiteTurn)

            for (int x = 0; x < 8; i++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece piece = board.GetPiece(new Position(y,x));
                    if (piece != null && piece.IsWhite == isWhiteTurn)
                    {
                        return (GetLegalMoves.GetLeagalMoves(piece, board).Contains(kingPos));
                    }
                }
            }
        }
    }
}
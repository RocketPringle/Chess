using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class IsCheckmate
    {
        public bool Check(Board board, isWhiteTurn)
        {
            return (IsCheck.Check(board, !isWhiteTurn) && GetLegalMoves.GetLegalMoves(GetKing.GetKing(board, isWhiteTurn), board).Count == 0);
        }
    }
}
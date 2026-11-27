using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class GetKing
    {
        public Piece GetKing(Board board, bool isWhite)
        {
            for (int x = 0; x < 8; i++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece piece = board.GetPiece(new Position(y,x));
                    if (piece.Type == PieceType.King && piece.IsWhite == isWhite)
                    {
                        return = piece;
                    }
                }
            }
        }
    }
}
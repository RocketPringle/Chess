using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Bishop : Piece
    {
        public Bishop(Position position, bool isWhite)
            : base(PieceType.Bishop, position, isWhite)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Queen : Piece
    {
        public Queen(Position position, bool isWhite)
            : base(PieceType.Queen, position, isWhite)
        {
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Knight : Piece
    {
        public Knight(Position position, bool isWhite)
            : base(PieceType.Knight, position, isWhite)
        {
        }
    }
}

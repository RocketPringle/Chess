using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Rook : Piece
    {
        public Rook(Position position, bool isWhite)
            : base(PieceType.Rook, position, isWhite)
        {
        }
    }
}

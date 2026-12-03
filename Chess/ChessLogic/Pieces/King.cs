using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class King : Piece
    {
        public bool HasMoved { get; set; }
        public King(Position position, bool isWhite, bool hasMoved = false)
            : base(PieceType.King, position, isWhite)
        {
            HasMoved = hasMoved;
        }
    }
}

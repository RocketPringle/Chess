using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Rook : Piece
    {
        public bool HasMoved { get; set; }
        public Rook(Position position, bool isWhite, bool hasMoved = false)
            : base(PieceType.Rook, position, isWhite)
        {
            HasMoved = hasMoved;
        }
    }
}

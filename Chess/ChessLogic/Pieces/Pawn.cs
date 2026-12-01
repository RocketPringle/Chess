using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Pawn : Piece
    {
        public bool EnPassantable { get; set; }
        public Pawn(Position position, bool isWhite)
            : base(PieceType.Pawn, position, isWhite)
        {
            EnPassantable = false;
        }
    }
}

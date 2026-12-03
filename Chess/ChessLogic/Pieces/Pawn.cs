using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic.Pieces
{
    public class Pawn : Piece
    {
        public bool EnPassantable { get; set; }
        public Pawn(Position position, bool isWhite, bool enPassantable = false)
            : base(PieceType.Pawn, position, isWhite)
        {
            EnPassantable = enPassantable;
        }
    }
}

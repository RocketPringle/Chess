using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    public class SetupBoard
    {
        public static Board Setup()
        {
            return new Board(
                new Piece?[,] 
                {
                    { new Rook(new Position(0, 0), false), new Knight(new Position(0, 1), false), new Bishop(new Position(0, 2), false), new Queen(new Position(0, 3), false), new King(new Position(0, 4), false), new Bishop(new Position(0, 5), false), new Knight(new Position(0, 6), false), new Rook(new Position(0, 7), false) },
                    { new Pawn(new Position(1, 0), false), new Pawn(new Position(1, 1), false), new Pawn(new Position(1, 2), false), new Pawn(new Position(1, 3), false), new Pawn(new Position(1, 4), false), new Pawn(new Position(1, 5), false), new Pawn(new Position(1, 6), false), new Pawn(new Position(1, 7), false) },
                    { null, null, null, null, null, null, null, null },
                    { null, null, null, null, null, null, null, null },
                    { null, null, null, null, null, null, null, null },
                    { null, null, null, null, null, null, null, null },
                    { new Pawn(new Position(6, 0), true), new Pawn(new Position(6, 1), true), new Pawn(new Position(6, 2), true), new Pawn(new Position(6, 3), true), new Pawn(new Position(6, 4), true), new Pawn(new Position(6, 5), true), new Pawn(new Position(6, 6), true), new Pawn(new Position(6, 7), true) },
                    { new Rook(new Position(7, 0), true), new Knight(new Position(7, 1), true), new Bishop(new Position(7, 2), true), new Queen(new Position(7, 3), true), new King(new Position(7, 4), true), new Bishop(new Position(7, 5), true), new Knight(new Position(7, 6), true), new Rook(new Position(7, 7), true) }
                });
        }
    }
}

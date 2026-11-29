using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class GetLegalMoves
    {
        public static List<Position> GetMoves(Piece piece, Board board)
        {
            List<Position> legalMoves = new List<Position>();

            for (int row = 0; row < 8; row++)
            {
                for (int column = 0; column < 8; column++)
                {
                    Position position = new Position(row, column);
                    if (MoveLegalityChecker.Check(piece.Position, position, piece, board))
                    {
                        legalMoves.Add(position);
                    }
                }
            }

            return legalMoves;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic
{
    internal class GetLegalMoves
    {
        // ok so look at squares somehwere probably not all of them idk how ud filter that figure it out bozo and then just do movelegalitychecker for those squares and BOOOM u checked a move then append to list.

        

        // this is inneficient af
        public List<Position> GetLegalMoves(Piece piece, Board board)
        {
            List<Position> legalMoves = new List<Position>();

            for (int x = 0; x < 8; i++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (MoveLegalityChecker.Check(piece.Position, new Position(y,x), piece, board,))
                    {
                        legalMoves.Add(new Position(x,y))
                    }
                }
            }
        }
    }
}

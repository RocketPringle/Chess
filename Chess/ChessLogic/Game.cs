using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic
{
    internal class Game
    {
        bool isWhiteTurn;
        //GameState gameState;

        Board board = SetupBoard.Setup();

        while ((IsStalemate.Check(board, isWhiteTurn) != true) && (IsCheckmate.Check(board, isWhiteTurn) != true))
        {
            /* 
            * tell gui who's turn it is

            * do: wait for them to click a piece
            * make GetLegalMoves and make sure when they enter their move its from that list
            * while: !trymove

            * update turn
            * while loop happens again make sure to update it to accept check as that isnt gg
            */
        }
        /*
        * only way to get here is mate/stalemate therefore tell the gui which it was and get it to update and tell the user
        */
    }
}

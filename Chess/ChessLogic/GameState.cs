using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic
{
    /// <summary>
    /// Identifies the state of the game.
    /// </summary>
    /// <remarks>Specifies whether a game has check, checkmate, stalemate or base.</remarks>   
    // ty copy pasting + edit
    public enum GameState
    {
        Playing,
        Check,
        Checkmate,
        Stalemate,
        Draw
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class Board
    {
        public Piece[,] BoardState { get; private set; }

        public Board(Piece[,] initialState)
        {
            BoardState = initialState;
        }
        /// <summary>
        /// Gets the piece at the specified position.
        /// </summary>
        /// <param name="position">The position on the board.</param>
        /// <returns>The piece at the specified position, or <see langword="null"/> if the position is empty.</returns>
        // ty cop[ilot
        public Piece? GetPiece(Position position)
        {
            return BoardState[position.Row, position.Column];
        }
    }
}

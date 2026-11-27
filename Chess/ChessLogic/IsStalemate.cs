using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class IsStalemate
    {
        // also super inefficient fix it NOW (when u see ts)
        public bool CheckStaleMate(Board board, bool isWhiteTurn)
        {
            for (int x = 0; x < 8; i++)
            {
                for (int y = 0; y < 8; y++)
                {
                    Piece piece = board.GetPiece(new Position(y,x));
                    if (piece != null)
                    {
                        if (GetLegalMoves.GetLegalMoves(piece, board).Count > 0)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }
    }
}
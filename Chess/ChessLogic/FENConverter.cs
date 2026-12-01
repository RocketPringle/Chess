using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class FENConverter
    {
        public static Game Convert(string fenString)
        {
            string[] fields = fenString.Split(' ');
            string[] rows = fields[0].Split('/');
            Piece?[,] boardState = new Piece?[8, 8];
            for (int row = 0; row < 8; row++)
            {
                string currentRow = rows[row];
                int currentColumn = 0;

                foreach (char pieceChar in currentRow)
                {
                    if (pieceChar is >= '1' && pieceChar <= '8')
                    {
                        currentColumn += pieceChar - 48;
                    }
                    else
                    {
                        bool isWhite = char.IsUpper(pieceChar);
                        PieceType pieceType = Char.ToUpper(pieceChar) switch
                        {
                            'P' => PieceType.Pawn,
                            'R' => PieceType.Rook,
                            'N' => PieceType.Knight,
                            'B' => PieceType.Bishop,
                            'Q' => PieceType.Queen,
                            'K' => PieceType.King,
                            _ => throw new Exception("") // write this
                        };
                        Position position = new Position(row, currentColumn);
                        boardState[row, currentColumn] = pieceType switch
                        {
                            PieceType.Pawn => new Pawn(position, isWhite),
                            PieceType.Rook => new Rook(position, isWhite),
                            PieceType.Knight => new Knight(position, isWhite),
                            PieceType.Bishop => new Bishop(position, isWhite),
                            PieceType.Queen => new Queen(position, isWhite),
                            PieceType.King => new King(position, isWhite),
                            _ => null
                        };
                        currentColumn++;
                    }
                    
                }
            }
            Board board = new Board(boardState);
            return new Game(true, board, isWhiteTurn: fields[1] == "w");
        }
    }
}

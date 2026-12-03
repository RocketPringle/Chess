using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using Chess.ChessLogic.Pieces;
using System.Windows;

namespace Chess.ChessLogic
{
    internal class FENConverter
    {
        public static Game Convert(string fenString)
        {
            try
            {
                string[] fields = fenString.Split(' ');
                string[] rows = fields[0].Split('/');

                if (fields[3] != "-")
                {
                    Position enPassition = new Position(7 - fields[3][0] - 'a', fields[3][1] - (fields[1] == "w" ? 1 : -1));
                }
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
                            /*
                            if (boardState[row, currentColumn]?.Type == PieceType.Pawn)
                            {
                                string e = $"{(8 - fields[3][1] + (isWhite ? -1 : +1), fields[3][0] - 'a')}";
                                MessageBox.Show(e);
                                MessageBox.Show("eeee");
                            }
                            */
                            boardState[row, currentColumn] = pieceType switch
                            {
                                PieceType.Pawn => new Pawn(position,
                                                           isWhite,
                                                           fields[3] != "-" &&
                                                           position.Equals(new Position('8' - fields[3][1] + (isWhite ? -1 : +1), fields[3][0] - 'a'))),
                                PieceType.Rook => new Rook(position,
                                                           isWhite,
                                                           !((position.Row == 0 && position.Column == 0 && fields[2].Contains('q')) || (position.Row == 7 && position.Column == 0 && fields[2].Contains('Q')) ||
                                                           (position.Row == 0 && position.Column == 7 && fields[2].Contains('k')) || (position.Row == 7 && position.Column == 7 && fields[2].Contains('K')))),
                                PieceType.Knight => new Knight(position, isWhite),
                                PieceType.Bishop => new Bishop(position, isWhite),
                                PieceType.Queen => new Queen(position, isWhite),
                                PieceType.King => new King(position,
                                                           isWhite,
                                                           !((position.Row == 7 && (fields[2].Contains('K') || fields[2].Contains('Q'))) ||
                                                           (position.Row == 0 && (fields[2].Contains('k') || fields[2].Contains('q'))))),
                                _ => null
                            };
                            /*
                            if (pieceType == PieceType.Pawn)
                            {
                                string e = $"{('8' - fields[3][1] + (isWhite ? -1 : +1), fields[3][0] - 'a')}";
                                MessageBox.Show(e);
                                MessageBox.Show("eeee");
                            }
                            */
                            currentColumn++;
                        }

                    }
                }
                Board board = new Board(boardState);
                return new Game(true, board, isWhiteTurn: fields[1] == "w");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ur fen is wrong stupid: {ex.Message}\nGet a default board bozo");
                return new Game();
            }
        }
    }
}

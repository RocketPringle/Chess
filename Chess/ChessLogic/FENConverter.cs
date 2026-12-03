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
        public static Game ConvertFrom(string fenString)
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
                return new Game(true, board, isWhiteTurn: fields[1] == "w", the50MoveRuleCounter: Convert.ToInt32(fields[4]) / 2);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ur fen is wrong stupid: {ex.Message}\nGet a default board bozo");
                return new Game();
            }
        }
        public static string ConvertTo(Game game)
        {
            StringBuilder fenBuilder = new StringBuilder();
            for (int row = 0; row < 8; row++)
            {
                int emptyCount = 0;
                for (int column = 0; column < 8; column++)
                {
                    Piece? piece = game.Board.GetPiece(new Position(row, column));
                    if (piece == null)
                    {
                        emptyCount++;
                    }
                    else
                    {
                        if (emptyCount > 0)
                        {
                            fenBuilder.Append(emptyCount);
                            emptyCount = 0;
                        }
                        char pieceChar = piece.Type switch
                        {
                            PieceType.Pawn => 'P',
                            PieceType.Rook => 'R',
                            PieceType.Knight => 'N',
                            PieceType.Bishop => 'B',
                            PieceType.Queen => 'Q',
                            PieceType.King => 'K',
                            _ => throw new Exception("") // also write ts
                        };
                        fenBuilder.Append(piece.IsWhite ? pieceChar : char.ToLower(pieceChar));

                    }
                }
                fenBuilder.Append(emptyCount > 0 ? emptyCount : "");
                fenBuilder.Append(row < 7 ? '/' : ' ');
            }
            fenBuilder.Append(game.IsWhiteTurn ? 'w' : 'b');
            fenBuilder.Append(' ');
            // queenside white
            if (game.Board.GetPiece(new Position(7, 0)) is Rook whiteQueensideRook && !whiteQueensideRook.HasMoved &&
                game.Board.GetPiece(new Position(7, 4)) is King whiteKing && !whiteKing.HasMoved)
            {
                fenBuilder.Append('Q');
            }
            // kingside white
            if (game.Board.GetPiece(new Position(7, 7)) is Rook whiteKingsideRook && !whiteKingsideRook.HasMoved &&
                game.Board.GetPiece(new Position(7, 4)) is King whiteKing2 && !whiteKing2.HasMoved)
            {
                fenBuilder.Append('K');
            }
            // queenside black
            if (game.Board.GetPiece(new Position(0, 0)) is Rook blackQueensideRook && !blackQueensideRook.HasMoved &&
                game.Board.GetPiece(new Position(0, 4)) is King blackKing && !blackKing.HasMoved)
            {
                fenBuilder.Append('q');
            }
            // kingside black
            if (game.Board.GetPiece(new Position(0, 7)) is Rook blackKingsideRook && !blackKingsideRook.HasMoved &&
                game.Board.GetPiece(new Position(0, 4)) is King blackKing2 && !blackKing2.HasMoved)
            {
                fenBuilder.Append('k');
            }

            if (fenBuilder[fenBuilder.Length - 1] == ' ')
            {
                fenBuilder.Append('-');
            }

            // en croissant tba



            // add move counts when they matter and get rid of a dash when u did en pannast
            fenBuilder.Append(" - - -");
            return fenBuilder.ToString();
        }
    }
}

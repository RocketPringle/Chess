using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class MoveLegalityChecker
    {
        public static bool Check(Position start, Position end, Piece piece, Board board)
        {
            if (start.Row < 0 || start.Row >= 8 || start.Column < 0 || start.Column >= 8 ||
                end.Row < 0 || end.Row >= 8 || end.Column < 0 || end.Column >= 8 ||
                start.Equals(end) || board.GetPiece(end)?.IsWhite == piece.IsWhite)
            {
                return false;
            }

            bool geometryLegal = piece.Type switch
            {
                PieceType.Pawn => CheckPawn(start, end, piece.IsWhite, board),
                PieceType.Knight => CheckKnight(start, end),
                PieceType.Rook => CheckRook(start, end, board),
                PieceType.Bishop => CheckBishop(start, end, board),
                PieceType.Queen => CheckQueen(start, end, board),
                PieceType.King => CheckKing(start, end, board, (King)piece),
                _ => false
            };

            if (!geometryLegal)
            {
                return false;
            }

            Board testBoard = board.Clone();
            if (piece is King && start.Row == end.Row && Math.Abs(start.Column - end.Column) == 2)
            {
                bool kingside = end.Column > start.Column;
                Position rookStart = new Position(start.Row, kingside ? 7 : 0);
                Position rookEnd = new Position(start.Row, kingside ? 5 : 3);
                testBoard.MovePieceUnchecked(rookStart, rookEnd);
                testBoard.MovePieceUnchecked(start, end);
            }
            else
            {
                testBoard.MovePieceUnchecked(start, end);
            }
            return !IsCheck.Check(testBoard, piece.IsWhite);
        }
        public static bool CanCastle(King king, Rook? rook, Position start, Position end, Board board)
        {
            int homeRow = king.IsWhite ? 7 : 0;
            bool kingside = end.Column > start.Column;
            int rookColumn = kingside ? 7 : 0;
            int rookDestinationColumn = kingside ? 5 : 3;

            if (rook == null ||
                rook.IsWhite != king.IsWhite ||
                !start.Equals(new Position(homeRow, 4)) ||
                !end.Equals(new Position(homeRow, kingside ? 6 : 2)) ||
                !rook.Position.Equals(new Position(homeRow, rookColumn)) ||
                king.HasMoved || rook.HasMoved ||
                board.GetPiece(end) != null)
            {
                return false;
            }

            int[] emptyColumns = kingside ? new[] { 5, 6 } : new[] { 1, 2, 3 };
            foreach (int column in emptyColumns)
            {
                if (board.GetPiece(new Position(homeRow, column)) != null)
                {
                    return false;
                }
            }

            if (IsCheck.Check(board, king.IsWhite))
            {
                return false;
            }

            int transitColumn = kingside ? 5 : 3;
            Board transitBoard = board.Clone();
            transitBoard.MovePieceUnchecked(start, new Position(homeRow, transitColumn));
            if (IsCheck.Check(transitBoard, king.IsWhite))
            {
                return false;
            }

            Board finalBoard = board.Clone();
            finalBoard.MovePieceUnchecked(new Position(homeRow, rookColumn),
                                          new Position(homeRow, rookDestinationColumn));
            finalBoard.MovePieceUnchecked(start, end);
            return !IsCheck.Check(finalBoard, king.IsWhite);
        }
        private static bool CheckPawn(Position start, Position end, bool isWhite, Board board)
        {
            int direction = isWhite ? -1 : 1;

            if (Math.Abs(start.Column - end.Column) == 1 && end.Row - start.Row == direction)
            {
                if (board.GetPiece(end) != null && board.GetPiece(end)!.IsWhite != isWhite)
                {
                    return true;
                }
                if (board.GetPiece(new Position(start.Row, end.Column)) is Pawn adjacentPawn &&
                    adjacentPawn.IsWhite != isWhite &&
                    adjacentPawn.EnPassantable
                    && board.GetPiece(end) == null)
                {
                    return true;
                }
            }
            if (start.Column == end.Column &&
                end.Row - start.Row == direction &&
                board.GetPiece(end) == null)
            {
                return true;
            }

            int startingRow = isWhite ? 6 : 1;
            if (start.Column == end.Column &&
                start.Row == startingRow &&
                end.Row - start.Row == 2 * direction &&
                board.GetPiece(end) == null &&
                board.GetPiece(new Position(start.Row + direction, start.Column)) == null)
            {
                return true;
            }

            return false;
        }

        private static bool CheckKnight(Position start, Position end)
        {
            int rowDiff = Math.Abs(end.Row - start.Row);
            int columnDiff = Math.Abs(end.Column - start.Column);
            return rowDiff > 0 && columnDiff > 0 && rowDiff + columnDiff == 3;
        }

        private static bool CheckRook(Position start, Position end, Board board)
        {
            if (start.Row == end.Row)
            {
                int direction = Math.Sign(end.Column - start.Column);

                for (int i = start.Column + direction;
                     i != end.Column;
                     i += direction)
                {
                    if (board.GetPiece(new Position(start.Row, i)) != null)
                    {
                        return false;
                    }
                }

                return true;
            }

            if (start.Column == end.Column)
            {
                int direction = Math.Sign(end.Row - start.Row);

                for (int i = start.Row + direction;
                     i != end.Row;
                     i += direction)
                {
                    if (board.GetPiece(new Position(i, start.Column)) != null)
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        private static bool CheckBishop(Position start, Position end, Board board)
        {
            int rowDiff = Math.Abs(start.Row - end.Row);
            int columnDiff = Math.Abs(start.Column - end.Column);

            if (rowDiff == columnDiff)
            {
                int x = start.Column < end.Column ? 1 : -1;
                int y = start.Row < end.Row ? 1 : -1;
                int[] checkPosition = {start.Column, start.Row };

                while (checkPosition[0] + x != end.Column)
                {
                    checkPosition[0] += x;
                    checkPosition[1] += y;
                    if (board.GetPiece(new Position(checkPosition[1], checkPosition[0])) != null)
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        private static bool CheckQueen(Position start, Position end, Board board)
        {
            return CheckRook(start, end, board) ||
                   CheckBishop(start, end, board);
        }

        private static bool CheckKing(Position start, Position end, Board board, King piece) 
        {
            int rowDiff = Math.Abs(start.Row - end.Row);
            int columnDiff = Math.Abs(start.Column - end.Column);
            
            if (columnDiff != 2)
            {
                return (columnDiff <= 1 && rowDiff <= 1);
            }
            else if (rowDiff == 0 && start.Equals(new Position(piece.IsWhite ? 7 : 0, 4))) // castling attempt
            {
                return CanCastle(piece, board.GetPiece(new Position(piece.IsWhite ? 7 : 0, start.Column - end.Column < 0 ? 7 : 0)) as Rook, start, end, board);
            }
            else
            {
                return false;
            }
        }
    }
}

// will maybe delete this entire file one day and shift to polymorphism methods in the subclasses for each piece so i can just use piece.Validate(move) or smth in Move.cs
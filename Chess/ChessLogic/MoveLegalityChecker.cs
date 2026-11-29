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
                PieceType.King => CheckKing(start, end),
                _ => false
            };

            if (!geometryLegal)
            {
                return false;
            }

            Board testBoard = board.Clone();
            testBoard.MovePieceUnchecked(start, end);
            return !IsCheck.Check(testBoard, piece.IsWhite);
        }

        private static bool CheckPawn(Position start, Position end, bool isWhite, Board board)
        {
            int direction = isWhite ? 1 : -1;

            if (Math.Abs(start.Column - end.Column) == 1 &&
                end.Row - start.Row == direction &&
                board.GetPiece(end) != null && board.GetPiece(end)!.IsWhite != isWhite)
            {
                return true;
            }

            if (start.Column == end.Column &&
                end.Row - start.Row == direction &&
                board.GetPiece(end) == null)
            {
                return true;
            }

            int startingRow = isWhite ? 1 : 6;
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

        private static bool CheckKing(Position start, Position end)  // NOTE: IN FUTURE PREVENT MOVING INTO CHECK + ADD CASTLE
        {
            int rowDiff = Math.Abs(start.Row - end.Row);
            int columnDiff = Math.Abs(start.Column - end.Column);

            return (columnDiff <= 1 && rowDiff <= 1);
        }
    }
}

// will maybe delete this entire file one day and shift to polymorphism methods in the subclasses for each piece so i can just use piece.Validate(move) or smth in Move.cs
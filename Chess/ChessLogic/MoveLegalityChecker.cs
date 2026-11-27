using System;
using System.Collections.Generic;
using System.Text;
using Chess.ChessLogic.Pieces;

namespace Chess.ChessLogic
{
    internal class MoveLegalityChecker
    {
        public bool Check(Position start, Position end, Piece piece, Board board)
        {
            Board checkBoard = board;
            Piece testPiece = checkBoard.GetPiece(start);
            testPiece.SetPosition(end);
            bool notCheck = !IsCheck.Check(board, piece.IsWhite);
            // chance this can have OutOfRangeException if like trying to calc rook on open file or something that could technically move off the board so must make sure end.Row < 8
            if (board.GetPiece(end)?.IsWhite != piece.IsWhite && notCheck) // this once contained board.GetPiece(end) == null || ... but board.GetPiece(end)?.IsWhite != piece.IsWhite returns true if board.GetPiece(end)?.IsWhite is null 'f' in chat for lost board.GetPiece(end) == null :(
            {
                switch (piece.Type)
                {
                    case PieceType.Pawn:
                        return CheckPawn(start, end, piece.IsWhite, board);
                    case PieceType.Knight:
                        return CheckKnight(start, end);
                    case PieceType.Rook:
                        return CheckRook(start, end, board);
                    case PieceType.Bishop:
                        return CheckBishop(start, end, board);
                    case PieceType.Queen:
                        return CheckQueen(start, end, board);
                    case PieceType.King:
                        return CheckKing(start, end);
                    default:
                        return false;
                }
            }

            return false;
        }

        private bool CheckPawn(Position start, Position end, bool isWhite, Board board)
        {
            if (Math.Abs(start.Column - end.Column) == 1 &&
                Math.Abs(start.Row - end.Row) == 1 &&
                board.GetPiece(end) != null)
            {
                return true;
            }

            if (start.Column == end.Column &&
                (start.Row - end.Row == (isWhite ? 1 : -1) ||
                (start.Row - end.Row == (isWhite ? 2 : -2) &&
                start.Row == (isWhite ? 1 : 6))) &&
                board.GetPiece(
                    new Position(
                        start.Row + (isWhite ? 1 : -1),
                        start.Column
                    )
                ) == null)
            {
                return true;
            }

            return false;
        }

        private bool CheckKnight(Position start, Position end)
        {
            int rowDiff = Math.Abs(end.Row - start.Row);
            int columnDiff = Math.Abs(end.Column - start.Column);
            return rowDiff > 0 && columnDiff > 0 && rowDiff + columnDiff == 3;
        }

        private bool CheckRook(Position start, Position end, Board board)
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

        private bool CheckBishop(Position start, Position end, Board board)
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

        private bool CheckQueen(Position start, Position end, Board board)
        {
            return CheckRook(start, end, board) ||
                   CheckBishop(start, end, board);
        }

        private bool CheckKing(Position start, Position end)  // NOTE: IN FUTURE PREVENT MOVING INTO CHECK + ADD CASTLE
        {
            int rowDiff = Math.Abs(start.Row - end.Row);
            int columnDiff = Math.Abs(start.Column - end.Column);

            return (columnDiff <= 1 && rowDiff <= 1);
        }
    }
}

// will maybe delete this entire file one day and shift to polymorphism methods in the subclasses for each piece so i can just use piece.Validate(move) or smth in Move.cs
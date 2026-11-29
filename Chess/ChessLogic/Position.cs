using System;
using System.Collections.Generic;
using System.Text;

namespace Chess.ChessLogic
{
    public class Position : IEquatable<Position>
    {
        public int Row { get; }
        public int Column { get; }

        public Position(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public bool Equals(Position? other)
        {
            return other != null && Row == other.Row && Column == other.Column;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Position);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }
    }
}

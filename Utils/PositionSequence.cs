using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public readonly struct PositionSequence : IEquatable<PositionSequence>
    {
        private readonly Vector2Int[] _positions;
        private readonly int _hashCode;

        public int Count => _positions?.Length ?? 0;
        public Vector2Int this[int index] => (_positions ?? Array.Empty<Vector2Int>())[index];

        public PositionSequence(IReadOnlyList<Vector2Int> positions)
        {
            if (positions == null || positions.Count == 0)
            {
                _positions = Array.Empty<Vector2Int>();
                _hashCode = 0;
                return;
            }

            _positions = new Vector2Int[positions.Count];
            var hash = new HashCode();

            // Single pass: copy in exact order and compute an order-sensitive hash
            for (int i = 0; i < positions.Count; i++)
            {
                Vector2Int pos = positions[i];
                _positions[i] = pos;
                hash.Add(pos.x);
                hash.Add(pos.y);
            }

            _hashCode = hash.ToHashCode();
        }

        public bool Equals(PositionSequence other)
        {
            if (_hashCode != other._hashCode) return false;

            var a = _positions ?? Array.Empty<Vector2Int>();
            var b = other._positions ?? Array.Empty<Vector2Int>();
            if (a.Length != b.Length) return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        public override bool Equals(object? obj) => obj is PositionSequence other && Equals(other);
        public override int GetHashCode() => _hashCode;

        public static bool operator ==(PositionSequence left, PositionSequence right) => left.Equals(right);
        public static bool operator !=(PositionSequence left, PositionSequence right) => !left.Equals(right);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class NodeAs : IComparable<NodeAs>
    {
        public NodeAs(Vector2Int pos, NodeAs parent, int Gcost = 0, int Hcost = 0, int straightCount = 0)
        {
            this.pos = pos;
            this.seq = new PositionSequence(new Vector2Int[] { pos });
            this.Gcost = Gcost;
            this.parent = parent;
            this.Hcost = Hcost;
            this.Fcost = Gcost + Hcost;
            this.straightCount = straightCount;
        }
        public NodeAs(Vector2Int pos, int Gcost = 0, int Hcost = 0, int straightCount = 0)
        {
            this.pos = pos;
            this.seq = new PositionSequence(new Vector2Int[] { pos });
            this.Gcost = Gcost;
            this.Hcost = Hcost;
            this.Fcost = Gcost + Hcost;
            this.straightCount = straightCount;
            parent = this;
        }

        public NodeAs(PositionSequence seq, int Gcost = 0, int Hcost = 0)
        {
            this.pos = Vector2Int.Zero;
            this.seq = seq;
            this.Gcost = Gcost;
            this.Hcost = Hcost;
            this.Fcost = Gcost + Hcost;
            this.straightCount = 0;
            this.parent = this;
        }

        public NodeAs(PositionSequence seq, NodeAs parent, int Gcost = 0, int Hcost = 0)
        {
            this.pos = Vector2Int.Zero;
            this.seq = seq;
            this.Gcost = Gcost;
            this.Hcost = Hcost;
            this.Fcost = Gcost + Hcost;
            this.straightCount = 0;
            this.parent = parent;
        }

        public NodeAs parent { get; private set; }
        public Vector2Int pos { get; private set; }
        public PositionSequence seq { get; private set; }
        public int Gcost { get; private set; }
        public int Hcost { get; private set; }
        public int Fcost { get; private set; }
        public int straightCount { get; private set; }

        public int CompareTo(NodeAs? other)
        {
            if (other == null) { throw new Exception("Can't compare to null Node"); }
            if (this.Fcost < other.Fcost) { return -1; }
            if (this.Fcost > other.Fcost) { return 1; }
            if (this.Hcost < other.Hcost) { return -1; }
            if (this.Hcost > other.Hcost) { return 1; }
            if (this.Gcost < other.Gcost) { return -1; }
            if (this.Gcost > other.Gcost) { return 1; }
            return this.pos.CompareTo(other.pos);
        }
    }
}

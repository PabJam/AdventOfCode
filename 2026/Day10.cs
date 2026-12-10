using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace _2026
{
    internal class Day10 : IDay
    {
        private static Vector2Int[] directions = { Vector2Int.Right, Vector2Int.Down, Vector2Int.Left, Vector2Int.Up };
        public static long Part_1(string input)
        {
            string[] gridStrings = input.Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Grid[] grids = new Grid[gridStrings.Length];
            List<Grid>[] subGrids = new List<Grid>[gridStrings.Length];
            for (int i = 0; i < gridStrings.Length; i++)
            {
                grids[i] = Grid.Create(gridStrings[i]);
                subGrids[i] = GetSubGrids(grids[i]);
            }

            long result = 1;
            for (int i = 0; i < subGrids.Length; i++)
            {
                long count = 0;
                for(int j = 0; j < subGrids[i].Count; j++)
                {
                    Grid grid = subGrids[i][j];
                    List<Vector2Int> path = AStar(grid, new Vector2Int(1, grid.height - 2), new Vector2Int(grid.width - 2, 1));
                    count += path.Count - 1;
                }
                result *= count;
            }
            return result;
        }

        public static long Part_2(string input)
        {
            string[] gridStrings = input.Split(Environment.NewLine + Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Grid[] grids = new Grid[gridStrings.Length];
            List<Grid>[] subGrids = new List<Grid>[gridStrings.Length];
            for (int i = 0; i < gridStrings.Length; i++)
            {
                grids[i] = Grid.Create(gridStrings[i]);
                subGrids[i] = GetSubGrids(grids[i]);
            }

            long result = 1;
            for (int i = 0; i < subGrids.Length; i++)
            {
                List<Vector2Int> starts = new List<Vector2Int>();
                List<Vector2Int> goals = new List<Vector2Int>();
                for (int j = 0; j < subGrids[i].Count; j++)
                {
                    Grid grid = subGrids[i][j];
                    starts.Add(new Vector2Int(1, grid.height - 2));
                    goals.Add(new Vector2Int(grid.width - 2, 1));
                }
                List<PositionSequence> path = MultiGridAStar(subGrids[i], starts, goals);
                result *= (path.Count - 1);
            }
            return result;
        }

        private static List<Vector2Int> AStar(Grid grid, Vector2Int startPos, Vector2Int goal)
        {
            Heap<NodeAs> open = new Heap<NodeAs>();
            Dictionary<Vector2Int, NodeAs> explored = new Dictionary<Vector2Int,NodeAs>(); 
            Dictionary<Vector2Int, NodeAs> closed = new Dictionary<Vector2Int, NodeAs>();
            NodeAs start = new NodeAs(startPos, 0, (int)Vector2Int.DistanceManhatten(startPos, goal));
            open.Add(start);
            explored.Add(start.pos, start);
            NodeAs current;
            while (true)
            {
                if (open.Count() == 0) { throw new Exception("Exhausted all Paths"); }
                current = open.Pop();
                if (current.pos == goal) { break; }
                explored.Remove(current.pos);
                bool found = false;
                foreach (Vector2Int direction in directions)
                {
                    Vector2Int neighbourPos = current.pos + direction;
                    if (grid.map.ContainsKey(neighbourPos) == false || grid.map[neighbourPos] == '#') { continue; }
                    NodeAs neighbour = new NodeAs(neighbourPos, current, current.Gcost + 1, (int)Vector2Int.DistanceManhatten(neighbourPos, goal));
                    if (explored.ContainsKey(neighbour.pos) && explored[neighbourPos].Fcost <= neighbour.Fcost) { continue; } 
                    if (closed.ContainsKey(neighbour.pos) && closed[neighbourPos].Fcost <= neighbour.Fcost) { continue; }
                    open.Add(neighbour);
                    explored.Add(neighbour.pos, neighbour);
                }
                if (found) { break; }
                closed.Add(current.pos, current);
            }

            List<Vector2Int> path = new List<Vector2Int>(); 
            path.Add(current.pos);
            while (current.parent.pos != current.pos)
            {
                path.Add(current.parent.pos);
                current = current.parent;
            }
            return path;
        }

        private static List<PositionSequence> MultiGridAStar(List<Grid> grids, List<Vector2Int> starts, List<Vector2Int> goals)
        {
            List<Dictionary<Vector2Int, int>> distCosts = new List<Dictionary<Vector2Int, int>>();
            for (int i = 0; i < grids.Count; i++)
            {
                Grid grid = grids[i];
                distCosts.Add(new Dictionary<Vector2Int, int>());
                foreach (var (pos, tile) in grid.map)
                {
                    if (tile == '#') { continue; }
                    distCosts[i][pos] = AStar(grid, pos, goals[i]).Count() - 1;
                }
            }
            Heap<NodeAs> open = new Heap<NodeAs>();
            Dictionary<PositionSequence, NodeAs> explored = new Dictionary<PositionSequence, NodeAs>();
            Vector2Int[] neighbourPositions = new Vector2Int[grids.Count];
            PositionSequence goalSeq = new PositionSequence(goals);
            PositionSequence startSeq = new PositionSequence(starts);
            int hCost = 0;
            for (int i = 0; i < startSeq.Count; i++)
            {
                hCost = Math.Max(hCost, distCosts[i][startSeq[i]]);
            }
            NodeAs start = new NodeAs(startSeq, 0, hCost);
            open.Add(start);
            explored.Add(startSeq, start);
            NodeAs current;
            while (true)
            {
                if (open.Count() == 0) { throw new Exception("Exhausted all Paths"); }
                current = open.Pop();
                if (current.seq == goalSeq) { break; }
                if (current.Fcost > explored[current.seq].Fcost) { continue; }
                
                foreach (Vector2Int direction in directions)
                {
                    for (int i = 0; i < neighbourPositions.Length; i++)
                    {
                        Vector2Int oriPos = current.seq[i];
                        Vector2Int neighbourPos = oriPos + direction;
                        if (grids[i].map[neighbourPos] == '#')
                        {
                            neighbourPositions[i] = oriPos;
                        }
                        else
                        {
                            neighbourPositions[i] = neighbourPos;
                        }
                    }
                    PositionSequence neighbourSeq = new PositionSequence(neighbourPositions);
                    hCost = 0;
                    for (int i = 0; i < neighbourSeq.Count; i++)
                    {
                        hCost = Math.Max(hCost, distCosts[i][neighbourSeq[i]]);
                    }
                    NodeAs neighbour = new NodeAs(neighbourSeq, current, current.Gcost + 1, hCost);
                    if (explored.ContainsKey(neighbourSeq) && explored[neighbourSeq].Fcost <= neighbour.Fcost) { continue; }
                    open.Add(neighbour);
                    explored[neighbour.seq] = neighbour;
                }
            }

            List<PositionSequence> path = new List<PositionSequence>();
            path.Add(current.seq);
            while (current.parent.seq != current.seq)
            {
                path.Add(current.parent.seq);
                current = current.parent;
            }
            return path;
        }

        private static int GetDist(PositionSequence seq, List<Vector2Int> goals)
        {
            int sum = 0;
            for (int i = 0; i < goals.Count; i++)
            {
                sum += (int)Vector2Int.DistanceManhatten(seq[i], goals[i]);
            }
            return sum;
        }

        private static List<Grid> GetSubGrids(Grid grid)
        {
            int leftBorderX = 0, rightBorderX = 0;
            List<Grid> grids = new List<Grid>();
            for (int x = 1; x < grid.width; x++)
            {
                bool border = true;
                for (int y = 0; y < grid.height; y++)
                {
                    if (grid.map[new Vector2Int(x,y)] != '#') { border = false; break; }
                }
                if (border == true)
                {
                    rightBorderX = x;
                    StringBuilder subGridStr = new StringBuilder();
                    for (int _y = grid.height - 1; _y >= 0; _y--)
                    {
                        for (int _x = leftBorderX; _x <= rightBorderX; _x++)
                        {
                            subGridStr.Append(grid.map[new Vector2Int(_x, _y)]);
                        }
                        subGridStr.Append(Environment.NewLine);
                    }
                    grids.Add(Grid.Create(subGridStr.ToString()));
                    leftBorderX = rightBorderX;
                }
            }

            return grids;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace _2026
{
    internal class Day06 : IDay
    {
        public static long Part_1(string input)
        {
            string[] connectionStr = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<int, HashSet<int>> connections = new Dictionary<int, HashSet<int>>();
            for (int i = 0; i < connectionStr.Length; i++)
            {
                string[] split = connectionStr[i].Split("-", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                int root = int.Parse(split[0]);
                string[] connected = split[1].Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (connections.ContainsKey(root) == false) { connections.Add(root, new HashSet<int>()); }
                foreach (string connectStr in connected)
                {
                    int connect = int.Parse(connectStr);
                    connections[root].Add(connect);
                    if (connections.ContainsKey(connect) == false) { connections.Add(connect, new HashSet<int>()); }
                    connections[connect].Add(root);
                }
            }
            HashSet<int> placed = new HashSet<int>();
            while (true)
            {
                List<int> border = new List<int>();
                foreach (var (root, neighbours) in connections)
                {
                    if (neighbours.Count < 4) { border.Add(root); }
                }
                foreach (int edge in border)
                {
                    foreach (int neighbour in connections[edge])
                    {
                        connections[neighbour].Remove(edge);
                    }
                    connections.Remove(edge);
                }
                if (connections.Count == 1) { break; }
            }
            foreach(var connection in connections)
            {
                return connection.Key;
            }
            return 0;
        }

        public static long Part_2(string input)
        {
            string[] connectionStr = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<int, HashSet<int>> connections = new Dictionary<int, HashSet<int>>();
            for (int i = 0; i < connectionStr.Length; i++)
            {
                string[] split = connectionStr[i].Split("-", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                int root = int.Parse(split[0]);
                string[] connected = split[1].Split(",", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (connections.ContainsKey(root) == false) { connections.Add(root, new HashSet<int>()); }
                foreach (string connectStr in connected)
                {
                    int connect = int.Parse(connectStr);
                    connections[root].Add(connect);
                    if (connections.ContainsKey(connect) == false) { connections.Add(connect, new HashSet<int>()); }
                    connections[connect].Add(root);
                }
            }

            Dictionary<int, Vector2Int> grid = new Dictionary<int, Vector2Int>();
            Dictionary<Vector2Int, int> gridbyPos = new Dictionary<Vector2Int, int>();
            int center = 1;
            Vector2Int startPos = new Vector2Int(47, 30);
            grid.Add(center, startPos);
            gridbyPos.Add(startPos, center);
            int up, left = -1, right = -1, bottom = -1;
            up = connections[center].First();
            foreach (int neighbour in connections[center])
            {
                if (neighbour == up) { continue; }
                bool opposite = true;
                foreach (int connected in connections[neighbour])
                {
                    if (connections[up].Contains(connected) && connected != center)
                    {
                        opposite = false;
                        if (left == -1) { left = neighbour; }
                        else { right = neighbour; }
                        break;
                    }
                }
                if (opposite == true) { bottom = neighbour; }
            }

            grid.Add(up, startPos + Vector2Int.Up);
            gridbyPos.Add(startPos + Vector2Int.Up, up);
            grid.Add(left, startPos + Vector2Int.Left);
            gridbyPos.Add(startPos + Vector2Int.Left, left);
            grid.Add(right, startPos + Vector2Int.Right);
            gridbyPos.Add(startPos + Vector2Int.Right, right);
            grid.Add(bottom, startPos + Vector2Int.Down);
            gridbyPos.Add(startPos + Vector2Int.Down, bottom);

            while (true)
            {
                PlaceCorners(connections, ref grid, ref gridbyPos);
                ExpandStraights(connections, ref grid, ref gridbyPos);
                if (grid.Count == connections.Count) { break; }
            }
            Console.WriteLine(grid[2026].ToString());
            return 0;
        }

        private static void PlaceCorners(Dictionary<int, HashSet<int>> connections, ref Dictionary<int, Vector2Int> grid, ref Dictionary<Vector2Int, int> gridbyPos)
        {
            Dictionary<int, HashSet<int>> border = new Dictionary<int, HashSet<int>>();
            foreach (int number in grid.Keys)
            {
                foreach (int connected in connections[number])
                {
                    if (grid.ContainsKey(connected)) { continue; }
                    if (border.ContainsKey(connected) == false) { border.Add(connected, new HashSet<int>()); }
                    border[connected].Add(number);
                }
            }
            foreach (var (number, gridConnections) in border)
            {
                if (gridConnections.Count != 2) { continue; }
                int[] gridArr = gridConnections.ToArray();
                Vector2Int pos1 = grid[gridArr[0]];
                Vector2Int pos2 = grid[gridArr[1]];
                if (pos1.x != pos2.x && pos1.y != pos2.y)
                {
                    Vector2Int corner1 = new Vector2Int(pos1.x, pos2.y);
                    Vector2Int corner2 = new Vector2Int(pos2.x, pos1.y);
                    if (gridbyPos.ContainsKey(corner1))
                    {
                        grid.Add(number, corner2);
                        gridbyPos.Add(corner2, number);
                    }
                    else
                    {
                        grid.Add(number, corner1);
                        gridbyPos.Add(corner1, number);
                    }
                }
            }
        }

        private static void ExpandStraights(Dictionary<int, HashSet<int>> connections, ref Dictionary<int, Vector2Int> grid, ref Dictionary<Vector2Int, int> gridbyPos)
        {
            Dictionary<int, Vector2Int> additions = new Dictionary<int, Vector2Int>();
            foreach (int number in grid.Keys)
            {
                int inGridConnections = 0;
                foreach (int connected in connections[number])
                {
                    if (grid.ContainsKey(connected) == false) { continue; }
                    inGridConnections++;
                }
                if (inGridConnections == 3 && connections[number].Count == 4)
                {
                    int other = -1;
                    Vector2Int offset = Vector2Int.Zero;
                    foreach (int connected in connections[number])
                    {
                        if (grid.ContainsKey(connected) == false) { other = connected; continue; }
                        offset += grid[connected] - grid[number];
                    }
                    if (additions.ContainsKey(other) == false)
                    {
                        additions.Add(other, grid[number] - offset);
                    }
                    
                }
            }
            foreach (var (num, pos) in additions)
            {
                grid.Add(num, pos);
                gridbyPos.Add(pos, num);
            }
        }

        //private static void AddClosed(ref Dictionary<int, HashSet<int>> connections, int removed)
        //{
        //    foreach (int neighbour in connections[removed])
        //    {
        //        connections[neighbour].Remove(removed);
        //    }
        //    connections.Remove(removed);
        //}
        //
        //private static void RemovePlacedConnections(ref Dictionary<int, HashSet<int>> connections, Dictionary<int, Vector2Int> grid, int self)
        //{
        //    foreach (int neighbour in connections[self])
        //    {
        //        if (grid.ContainsKey(neighbour))
        //        {
        //            connections[self].Remove(neighbour);
        //        }
        //        
        //    }
        //}


    }
}

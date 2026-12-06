using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Swift;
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
            int center = (int)Part_1(input);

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
            grid.Add(center, Vector2Int.Zero);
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

            grid.Add(up, Vector2Int.Up);
            grid.Add(left, Vector2Int.Left);
            grid.Add(right, Vector2Int.Right);
            grid.Add(bottom, Vector2Int.Down);

            while (true)
            {
                PlaceCorners(connections, ref grid);
                ExpandStraights(connections, ref grid);
                if (grid.Count == connections.Count) { break; }
            }

            return 0;
        }

        private static void PlaceCorners(Dictionary<int, HashSet<int>> connections, ref Dictionary<int, Vector2Int> grid)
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
                    grid.Add(number, pos1 + pos2);
                }
            }
        }

        private static void ExpandStraights(Dictionary<int, HashSet<int>> connections, ref Dictionary<int, Vector2Int> grid)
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

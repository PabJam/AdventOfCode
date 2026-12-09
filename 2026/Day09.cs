using Microsoft.Z3;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using Utils;
using static System.Net.WebRequestMethods;

namespace _2026
{
    internal class Day09 : IDay
    {
        private static Vector2Int[] directions = { Vector2Int.Right, Vector2Int.Down, Vector2Int.Left, Vector2Int.Up };
        private static Dictionary<char, long> costs = new Dictionary<char, long> { { '|', 2 }, { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 }, { '.', 0 }, { '#', 0 } };
        public static long Part_1(string input)
        {
            Grid grid = Grid.Create(input);
            List<Vector2Int> legalDirections = new List<Vector2Int>();
            List<Vector2Int> legalForcedDirections = new List<Vector2Int>();
            bool placed = false;
            while (true)
            {
                placed = false;
                foreach (var (pos, tile) in grid.map)
                {
                    if (tile != '.') { continue; }
                    legalDirections.Clear();
                    legalForcedDirections.Clear();
                    foreach (var direction in directions)
                    {
                        (bool, bool) check = CheckPassable(pos, direction, grid);
                        if (check.Item1 == true)
                        {
                            legalDirections.Add(direction);
                        }
                        if (check.Item2 == true)
                        {
                            legalForcedDirections.Add(direction);
                        }
                    }
                    Vector2Int dir1 = Vector2Int.Zero;
                    Vector2Int dir2 = Vector2Int.Zero;
                    if (legalDirections.Count == 2)
                    { 
                        dir1 = legalDirections[0];
                        dir2 = legalDirections[1];
                    }
                    else if (legalForcedDirections.Count == 2) 
                    {
                        dir1 = legalForcedDirections[0];
                        dir2 = legalForcedDirections[1];
                    }
                    else
                    {
                        continue;
                    }
                    if (dir1 == Vector2Int.Down && dir2 == Vector2Int.Up) { grid.map[pos] = '|'; }
                    else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Left) { grid.map[pos] = '-'; }
                    else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Down) { grid.map[pos] = 'F'; }
                    else if (dir1 == Vector2Int.Down && dir2 == Vector2Int.Left) { grid.map[pos] = '7'; }
                    else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Up) { grid.map[pos] = 'L'; }
                    else if (dir1 == Vector2Int.Left && dir2 == Vector2Int.Up) { grid.map[pos] = 'J'; }
                    else { throw new Exception("??"); }
                    placed = true;
                }
                if (placed == false) { break; }
            }
            long cost = 0;
            foreach (var (pos, tile) in grid.map)
            {
                cost += GetCost(new Vector2Int(pos.x, Math.Abs(pos.y - (grid.height - 1))), tile);
            }
            grid.Print();
            return cost;
        }

        public static long Part_2(string input)
        {
            Grid grid = Grid.Create(input);

            int len = 0;
            foreach (var (pos, tile) in grid.map)
            {
                if (tile != '#') { len++; }
                
            }

            Dictionary<Vector2Int, HashSet<char>> possibilities = new Dictionary<Vector2Int, HashSet<char>>();
            foreach (var (pos, tile) in grid.map)
            {
                if (tile != '.') { continue; }
                HashSet<char> options = new HashSet<char>() { '|', '-', 'F', '7', 'L', 'J'};
                ReducePosibilities(grid, pos, options, len);
                possibilities.Add(pos, options);
            }


            Solve(ref grid, ref possibilities, len);

            long cost = 0;
            foreach (var (pos, tile) in grid.map)
            {
                cost += GetCost(new Vector2Int(pos.x, Math.Abs(pos.y - (grid.height - 1))), tile);
            }
            grid.Print();
            return cost;
        }

        private static bool Solve(ref Grid grid, ref Dictionary<Vector2Int, HashSet<char>> possibilities, int len)
        {
            
            while (true)
            {
                if (possibilities.Count == 0)
                {
                    Vector2Int startPos = Vector2Int.Zero;
                    foreach (var (pos, tile) in grid.map)
                    {
                        if (tile != '#')
                        {
                            startPos = pos;
                            break;
                        }
                    }
                    (bool, int) trace = CheckValid(grid, startPos);
                    if (trace.Item1 == true && trace.Item2 == len) { return true; }
                    return false;
                }
                HashSet<Vector2Int> updated = new HashSet<Vector2Int>();
                foreach (var (pos, options) in possibilities)
                {
                    if (options.Count == 1)
                    {
                        updated.Add(pos);
                        grid.map[pos] = options.First();
                    }
                }
                foreach (Vector2Int pos in updated)
                {
                    possibilities.Remove(pos);
                }
                foreach (Vector2Int pos in possibilities.Keys)
                {
                    HashSet<char> options = possibilities[pos];
                    if (ReducePosibilities(grid, pos, options, len) == false) { return false; }
                }
                if (updated.Count == 0)
                {
                    bool solved = TakeGuess(ref grid, ref possibilities, len);
                    if (solved) { return true; }
                    else
                    {
                        if (possibilities.Count == 0)
                        {
                            throw new Exception("???");
                        }
                    }
                }
            }
            
        }

        private static bool TakeGuess(ref Grid grid, ref Dictionary<Vector2Int, HashSet<char>> possibilities, int len)
        {
            Vector2Int testPos = possibilities.First().Key;
            foreach (var (pos, options) in possibilities)
            {
                if (options.Count < possibilities[testPos].Count)
                {
                    testPos = pos;
                }
                if (possibilities[testPos].Count == 2) { break; }
            }
            char testing = possibilities[testPos].First();
            Grid copy = (Grid)grid.Clone();
            Dictionary<Vector2Int, HashSet<char>> posCopy = new Dictionary<Vector2Int, HashSet<char>>();
            foreach (var (pos, options) in possibilities)
            {
                posCopy.Add(pos, new HashSet<char>(options));
            }
            posCopy[testPos].Clear();
            posCopy[testPos].Add(testing);
            bool result = Solve(ref copy, ref posCopy, len);
            if (result == false)
            {
                possibilities[testPos].Remove(testing);
                return false;
            }
            else
            {
                grid = copy;
                possibilities = posCopy;
                return true;
            }
        }

        private static bool ReducePosibilities(Grid grid, Vector2Int pos, HashSet<char> posibilities, int len)
        {
            Vector2Int dir1 = Vector2Int.Zero;
            Vector2Int dir2 = Vector2Int.Zero;
            foreach (Vector2Int direction in directions)
            {
                (bool, bool) check = CheckPassable(pos, direction, grid);
                if (check.Item1 == true && check.Item2 == false) { continue; }
                if (direction == Vector2Int.Right)
                {
                    if (check.Item1 == false) { posibilities.Remove('-'); posibilities.Remove('F'); posibilities.Remove('L'); }
                    else { posibilities.Remove('|'); posibilities.Remove('7'); posibilities.Remove('J'); }
                }
                else if (direction == Vector2Int.Down)
                {
                    if (check.Item1 == false) { posibilities.Remove('|'); posibilities.Remove('F'); posibilities.Remove('7'); }
                    else { posibilities.Remove('-'); posibilities.Remove('L'); posibilities.Remove('J'); }
                }
                else if (direction == Vector2Int.Left)
                {
                    if (check.Item1 == false) { posibilities.Remove('-'); posibilities.Remove('7'); posibilities.Remove('J'); }
                    else { posibilities.Remove('|'); posibilities.Remove('L'); posibilities.Remove('F'); }
                }
                else if (direction == Vector2Int.Up)
                {
                    if (check.Item1 == false) { posibilities.Remove('|'); posibilities.Remove('L'); posibilities.Remove('J'); }
                    else { posibilities.Remove('-'); posibilities.Remove('F'); posibilities.Remove('7'); }
                }
                if (check.Item2 == true)
                {
                    if (dir1 == Vector2Int.Zero) { dir1 = direction; }
                    else if (dir2 == Vector2Int.Zero) { dir2 = direction; }
                    else { return false; }
                }

            }
            if (dir1 != Vector2Int.Zero && dir2 != Vector2Int.Zero) { posibilities.Clear(); }
            if (dir1 == Vector2Int.Down && dir2 == Vector2Int.Up) { posibilities.Add('|'); }
            else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Left) { posibilities.Add('-'); }
            else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Down) { posibilities.Add('F'); }
            else if (dir1 == Vector2Int.Down && dir2 == Vector2Int.Left) { posibilities.Add('7'); }
            else if (dir1 == Vector2Int.Right && dir2 == Vector2Int.Up) { posibilities.Add('L'); }
            else if (dir1 == Vector2Int.Left && dir2 == Vector2Int.Up) { posibilities.Add('J'); }

            HashSet<char> removed = new HashSet<char>();
            foreach (char option in posibilities)
            {
                char ori = grid.map[pos];
                grid.map[pos] = option;
                (bool, int) trace = CheckValid(grid, pos);
                grid.map[pos] = ori;
                if (trace.Item1 == true && trace.Item2 < len) { removed.Add(option); }
                
            }
            foreach (char option in removed)
            {
                posibilities.Remove(option);
            }
            if (posibilities.Count == 0) { return false; }
            return true;
        }

        private static (bool, int) CheckValid(Grid grid, Vector2Int startPos)
        {
            Vector2Int direction = Vector2Int.Zero;
            Vector2Int currentPos = startPos;

            switch (grid.map[startPos])
            {
                case '|' :
                    direction = Vector2Int.Up;
                    break;
                case '-':
                    direction = Vector2Int.Right;
                    break;
                case 'F':
                    direction = Vector2Int.Right;
                    break;
                case '7':
                    direction = Vector2Int.Left;
                    break;
                case 'L':
                    direction = Vector2Int.Right;
                    break;
                case 'J':
                    direction = Vector2Int.Up;
                    break;
            }

            int count = 0;

            while (true)
            {
                (bool, bool) check = CheckPassable(currentPos, direction, grid);
                if (check.Item1 == false || check.Item2 == false) { return (false, count); }
                currentPos = currentPos + direction;
                switch (grid.map[currentPos])
                {
                    case '|':
                        if (direction == Vector2Int.Up) { direction = Vector2Int.Up; } else { direction = Vector2Int.Down; }
                        break;
                    case '-':
                        if (direction == Vector2Int.Right) { direction = Vector2Int.Right; } else { direction = Vector2Int.Left; }
                        break;
                    case 'F':
                        if (direction == Vector2Int.Up) { direction = Vector2Int.Right; } else { direction = Vector2Int.Down; }
                        break;
                    case '7':
                        if (direction == Vector2Int.Up) { direction = Vector2Int.Left; } else { direction = Vector2Int.Down; }
                        break;
                    case 'L':
                        if (direction == Vector2Int.Down) { direction = Vector2Int.Right; } else { direction = Vector2Int.Up; }
                        break;
                    case 'J':
                        if (direction == Vector2Int.Right) { direction = Vector2Int.Up; } else { direction = Vector2Int.Left; }
                        break;
                }
                count++;
                if (currentPos == startPos) { break; }
            }

            return (true, count);
        }

        private static long GetCost(Vector2Int pos, char tile)
        {
            return costs[tile] * (1 + pos.y + pos.x * 1000);
        }

        private static (bool, bool) CheckPassable(Vector2Int pos, Vector2Int direction, Grid grid)
        {
            Vector2Int neighbour = pos + direction;
            if (grid.map.ContainsKey(neighbour) == false) { return (false, false); }
            if (grid.map[neighbour] == '#') { return (false, false); }
            if (grid.map[neighbour] == '.') { return (true, false); }
            switch (grid.map[neighbour])
            {
                case '|':
                    if (direction.x == 0) { return (true, true); } else { return (false, false); }
                case '-':
                    if (direction.y == 0) { return (true, true); } else { return (false, false); }
                case 'F':
                    if (direction == Vector2Int.Up || direction == Vector2Int.Left) {  return (true, true); } else { return (false, false); }
                case '7':
                    if (direction == Vector2Int.Up || direction == Vector2Int.Right) { return (true, true); } else { return (false, false); }
                case 'L':
                    if (direction == Vector2Int.Down || direction == Vector2Int.Left) { return (true, true); } else { return (false, false); }
                case 'J':
                    if (direction == Vector2Int.Down || direction == Vector2Int.Right) { return (true, true); } else { return (false, false); }
            }

            return (false, false);
        }
    }
}

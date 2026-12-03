using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace _2026
{
    internal class Day03 : IDay
    {
        private static Vector2Int[] diagonals = { Vector2Int.UpRight, Vector2Int.DownRight, Vector2Int.DownLeft, Vector2Int.UpLeft };
        public static long Part_1(string input)
        {
            Grid grid = Grid.Create(input);
            List<Vector2Int> treePositions = new List<Vector2Int>();
            foreach (var (key, value) in grid.map)
            {
                if (value == '#') { treePositions.Add(key); }
            }
            HashSet<(Vector2Int blCorner, Vector2Int urDiagonal)> squares = new HashSet<(Vector2Int blCorner, Vector2Int urDiagonal)>();
            foreach(Vector2Int treePos in treePositions)
            {
                foreach (Vector2Int diagonal in diagonals)
                {
                    var localSquares = ScanDirection(grid, treePos, diagonal);
                    foreach(var square in localSquares)
                    {
                        squares.Add(square);
                    }
                }
            }

            return squares.Count;
        }
        
        public static long Part_2(string input)
        {
            Grid grid = Grid.Create(input);
            List<Vector2Int> treePositions = new List<Vector2Int>();
            foreach (var (key, value) in grid.map)
            {
                if (value == '#') { treePositions.Add(key); }
            }
            HashSet<(Vector2Int blCorner, Vector2Int urDiagonal)> squares = new HashSet<(Vector2Int blCorner, Vector2Int urDiagonal)>();
            foreach (Vector2Int treePos in treePositions)
            {
                foreach (Vector2Int otherTreePos in treePositions)
                {
                    if (otherTreePos == treePos) { continue; }
                    (Vector2Int blCorner, Vector2Int urDiagonal) square;
                    if (CheckSquare(grid, treePos, otherTreePos, true, out square))
                    {
                        squares.Add(square);
                    }
                    if (CheckSquare(grid, treePos, otherTreePos, false, out square))
                    {
                        squares.Add(square);
                    }
                }
            }

            return squares.Count;
        }

        private static bool CheckSquare(Grid grid, Vector2Int startPos, Vector2Int other, bool clockWise, out (Vector2Int blCorner, Vector2Int urDiagonal) square)
        {
            Vector2Int[] corners = new Vector2Int[] { startPos, other, Vector2Int.Zero, Vector2Int.Zero };
            square = (Vector2Int.Zero, Vector2Int.Zero);
            Vector2Int line = other - startPos;
            Vector2Int rotated;
            //cw (y,-x) 90°
            //ccw (-y,x) 90°
            if (clockWise)
            {
                rotated = new Vector2Int(line.y, -line.x);
            }
            else
            {
                rotated = new Vector2Int(-line.y, line.x);
            }
            Vector2Int next = other + rotated;
            if (grid.map.ContainsKey(next) == false) { return false; }
            if (grid.map[next] != '#') { return false; }
            corners[2] = next;
            if (clockWise)
            {
                rotated = new Vector2Int(rotated.y, -rotated.x);
            }
            else
            {
                rotated = new Vector2Int(-rotated.y, rotated.x);
            }
            next = next + rotated;
            if (grid.map.ContainsKey(next) == false) { return false; }
            if (grid.map[next] != '#') { return false; }
            corners[3] = next;

            int blId = 0;
            for (int i = 1; i < corners.Length; i++)
            {
                if (corners[i].y > corners[blId].y) { continue; }
                if (corners[i].y < corners[blId].y) { blId = i; continue; }
                if (corners[i].x < corners[blId].x) { blId = i; }
            }
            int diagId = (blId + 2) % 4;
            square.blCorner = corners[blId];
            square.urDiagonal = corners[diagId] - corners[blId];
            return true;
        }

        private static List<(Vector2Int blCorner, Vector2Int urDiagonal)> ScanDirection(Grid grid,  Vector2Int startPos, Vector2Int direction)
        {
            List<(Vector2Int blCorner, Vector2Int urDiagonal)> squares = new List<(Vector2Int blCorner, Vector2Int urDiagonal)>();
            Vector2Int currentPos = startPos;
            while (true)
            {
                currentPos += direction;
                if (currentPos.x < 0 || currentPos.y < 0) { break; }
                if (currentPos.x >= grid.width || currentPos.y >= grid.height) { break; }
                if (grid.map[currentPos] != '#') { continue; }
                Vector2Int cornerX = new Vector2Int(startPos.x, currentPos.y);
                Vector2Int cornerY = new Vector2Int(currentPos.x, startPos.y);
                if (grid.map[cornerX] != '#') { continue; }
                if (grid.map[cornerY] != '#') { continue; }
                long len = long.Abs(currentPos.x - startPos.x);
                (Vector2Int blCorner, Vector2Int urDiagonal) square = (Vector2Int.Zero, Vector2Int.Zero);
                square.urDiagonal = new Vector2Int(len, len);
                switch ((direction.x, direction.y))
                {
                    case (1,1):
                        square.blCorner = startPos;
                        break;
                    case (1, -1):
                        square.blCorner = cornerX;
                        break;
                    case (-1, -1):
                        square.blCorner = currentPos;
                        break;
                    case (-1, 1):
                        square.blCorner = cornerY;
                        break;
                }
                squares.Add(square);
            }
            return squares;
        }
    }
}

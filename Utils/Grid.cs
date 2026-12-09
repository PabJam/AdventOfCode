using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class Grid : ICloneable
    {
        public Dictionary<Vector2Int, char> map;
        public int width;
        public int height;

        public Grid(Dictionary<Vector2Int, char> map, int width, int height)
        {
            this.map = map;
            this.width = width;
            this.height = height;
        }

        public void Print()
        {
            Console.WriteLine();
            Console.WriteLine(GenerateInput());
            Console.WriteLine();
        }
        public static Grid Create(string input)
        {
            Dictionary<Vector2Int , char> _map = DataUtils.StringToGrid(input, out (int width, int height) dimensions);
            return new Grid(_map, dimensions.width, dimensions.height);
        }

        private string GenerateInput()
        {
            StringBuilder sb = new StringBuilder();
            for (int y = height - 1; y >= 0; y--)
            {
                for (int x = 0; x < width; x++)
                {
                    sb.Append(map[new Vector2Int(x, y)]);
                }
                sb.Append(Environment.NewLine);
            }
            return sb.ToString();
        }
        public object Clone()
        {
            return Create(GenerateInput());
        }
    }
}

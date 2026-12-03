using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utils
{
    public class Grid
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

        public static Grid Create(string input)
        {
            Dictionary<Vector2Int , char> _map = DataUtils.StringToGrid(input, out (int width, int height) dimensions);
            return new Grid(_map, dimensions.width, dimensions.height);
        }
    }
}

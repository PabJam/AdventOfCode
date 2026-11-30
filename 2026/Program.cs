using System.Diagnostics;
using Utils;

namespace _2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var inputPath = Path.Combine(AppContext.BaseDirectory, "input.txt");
            long result = DayHelper.Solve(Day01.Part_1, inputPath, out Stopwatch timer);
            Console.WriteLine(result);
            Console.WriteLine(timer.ElapsedMilliseconds.ToString() + "ms");
        }
    }
}

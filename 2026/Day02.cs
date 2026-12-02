using System;
using System.Collections.Generic;
using System.Text;
using Utils;

namespace _2026
{
    internal class Day02 : IDay
    {
        private static readonly Dictionary<char, int> Waypoints = new Dictionary<char, int> { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };
        public static long Part_1(string input)
        {
            input = input.Trim();
            long dist = 0;
            char waypoint = 'r';
            for (int i = 0; i < input.Length; i++)
            {
                char instruction = input[i];
                int pos = Waypoints[waypoint];
                int nextPos = Waypoints[instruction];
                if (nextPos == pos)
                {
                    dist += Waypoints.Count;
                }
                else if (nextPos > pos)
                {
                    dist += nextPos - pos;
                }
                else
                {
                    dist += (Waypoints.Count - pos) + nextPos;
                }
                waypoint = instruction;
            }
            return dist;
        }

        public static long Part_2(string input)
        {
            input = input.Trim();

            Dictionary<char, int> instructions = new Dictionary<char, int>();
            for (int i = 0; i < input.Length; i++)
            {
                char instruction = input[i];
                if (instructions.ContainsKey(input[i]))
                {
                    instructions[instruction]++;
                }
                else
                {
                    instructions.Add(instruction, 1);
                }
            }

            StringBuilder orderedInstructions = new StringBuilder();
            if (instructions.ContainsKey('r'))
            {
                orderedInstructions.Append(new string('r', instructions['r']));
            }
            if (instructions.ContainsKey('v'))
            {
                orderedInstructions.Append(new string('v', instructions['v']));
            }
            if (instructions.ContainsKey('b'))
            {
                orderedInstructions.Append(new string('b', instructions['b']));
            }
            if (instructions.ContainsKey('g'))
            {
                orderedInstructions.Append(new string('g', instructions['g']));
            }
            if (instructions.ContainsKey('y'))
            {
                orderedInstructions.Append(new string('y', instructions['y']));
            }
            if (instructions.ContainsKey('o'))
            {
                orderedInstructions.Append(new string('o', instructions['o']));
            }

            input = orderedInstructions.ToString();
            long dist = 0;
            char waypoint = 'r';
            for (int i = 0; i < input.Length; i++)
            {
                char instruction = input[i];
                int pos = Waypoints[waypoint];
                int nextPos = Waypoints[instruction];
                if (nextPos == pos)
                {
                    dist += Waypoints.Count;
                }
                else if (nextPos > pos)
                {
                    dist += nextPos - pos;
                }
                else
                {
                    dist += (Waypoints.Count - pos) + nextPos;
                }
                waypoint = instruction;
            }
            return dist;
        }
    }
}

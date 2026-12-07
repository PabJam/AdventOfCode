using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Utils;

namespace _2026
{
    internal class Day07 : IDay
    {
        public static long Part_1(string input)
        {
            string name = "SHOVEL";
            Console.WriteLine(GetPosition(input, name)[name].ToString());
            return 0;
        }

        public static long Part_2(string input)
        {
            string name = "X";
            Console.WriteLine(GetPosition(input, name)[name].ToString());
            return 0;
        }

        private static Dictionary<string, Vector2Int> GetPosition(string input, string name)
        {
            string[] instructions = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, Vector2Int> positions = new Dictionary<string, Vector2Int>();
            List<Dictionary<string, (string, Vector2Int)>> connections = new List<Dictionary<string, (string, Vector2Int)>>();
            List<string> unusedInstructions = new List<string>();
            while (true)
            {
                unusedInstructions.Clear();
                int count = instructions.Length;
                foreach (string instruction in instructions)
                {
                    bool used = false;
                    if (instruction.Contains(" at "))
                    {
                        Match match = Regex.Match(instruction, @"^([A-Z]+) is at (\d+),(\d+)$");
                        string target = match.Groups[1].Value;
                        if (positions.ContainsKey(target) == false)
                        {
                            positions.Add(target, new Vector2Int(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)));
                        }
                        used = true;
                    }
                    else if (instruction.Contains(" from "))
                    {
                        Match match = Regex.Match(instruction, @"^([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)$");
                        string target = match.Groups[1].Value;
                        string from = match.Groups[4].Value;
                        Vector2Int offset = new Vector2Int(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));
                        if (positions.ContainsKey(from) && positions.ContainsKey(target) == false)
                        {
                            positions.Add(target, positions[from] + offset);
                            used = true;
                        }
                        else if (positions.ContainsKey(target) && positions.ContainsKey(from) == false)
                        {
                            positions.Add(from, positions[target] - offset);
                            used = true;
                        }
                    }
                    else if (instruction.Contains(" between "))
                    {
                        Match match = Regex.Match(instruction, @"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$");
                        string target = match.Groups[1].Value;
                        string a = match.Groups[2].Value;
                        string b = match.Groups[3].Value;
                        if (positions.ContainsKey(a) && positions.ContainsKey(b))
                        {
                            
                            if (positions.ContainsKey(target) == false)
                            {
                                Vector2Int pos1 = positions[a];
                                Vector2Int pos2 = positions[b];
                                positions.Add(target, new Vector2Int((pos1.x + pos2.x) / 2, (pos1.y + pos2.y) / 2));
                            }
                            used = true;
                        }
                        else if (positions.ContainsKey(target) && positions.ContainsKey(a))
                        {
                            Vector2Int pos1 = positions[target];
                            Vector2Int pos2 = positions[a];
                            positions.Add(b, new Vector2Int(pos1.x * 2 - pos2.x, pos1.y * 2 - pos2.y));
                            used = true;
                        }
                        else if (positions.ContainsKey(target) && positions.ContainsKey(b))
                        {
                            Vector2Int pos1 = positions[target];
                            Vector2Int pos2 = positions[b];
                            positions.Add(a, new Vector2Int(pos1.x * 2 - pos2.x, pos1.y * 2 - pos2.y));
                            used = true;
                        }
                    }

                    if (used == false) { unusedInstructions.Add(instruction); }
                }
                if (positions.ContainsKey(name)) { return positions; }
                if (count == unusedInstructions.Count) 
                { 
                    break;
                }
                instructions = unusedInstructions.ToArray();
            }

            // No further positions could be found 

            // X is between A and B
            // B is at 1000,1000
            // A is +10,+10 from C
            // C is between D and A
            // D is at 1111,1111
            unusedInstructions.Clear();
            foreach (string instruction in instructions)
            {
                if (instruction.Contains(" from "))
                {
                    Match match = Regex.Match(instruction, @"^([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)$");
                    string target = match.Groups[1].Value;
                    string from = match.Groups[4].Value;
                    Vector2Int offset = new Vector2Int(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value));

                    bool newConnection = true;
                    foreach (var connection in connections)
                    {
                        if (connection.ContainsKey(target) && connection.ContainsKey(from))
                        {
                            newConnection = false;
                            break;
                        }
                        else if (connection.ContainsKey(target) && connection.ContainsKey(from) == false)
                        {
                            connection.Add(from, (target, -1 * offset));
                            newConnection = false;
                            break;
                        }
                        else if (connection.ContainsKey(target) == false && connection.ContainsKey(from))
                        {
                            connection.Add(target, (from, offset));
                            newConnection = false;
                            break;
                        }
                    }
                    if (newConnection)
                    {
                        connections.Add(new Dictionary<string, (string, Vector2Int)>());
                        connections[connections.Count - 1].Add(target, (from, offset));
                        connections[connections.Count - 1].Add(from, (target, -1 * offset));
                    }
                }
                else if (instruction.Contains(" between "))
                {
                    unusedInstructions.Add(instruction);
                }
            }

            instructions = unusedInstructions.ToArray();

            while (true)
            {
                unusedInstructions.Clear();
                foreach (string instruction in instructions)
                {
                    bool used = false;
                    bool found = false;
                    Match match = Regex.Match(instruction, @"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$");
                    string target = match.Groups[1].Value;
                    string a = match.Groups[2].Value;
                    string b = match.Groups[3].Value;
                    Vector2Int offset = Vector2Int.Zero;
                    if (positions.ContainsKey(a) && positions.ContainsKey(b))
                    {

                        if (positions.ContainsKey(target) == false)
                        {
                            Vector2Int pos1 = positions[a];
                            Vector2Int pos2 = positions[b];
                            positions.Add(target, new Vector2Int((pos1.x + pos2.x) / 2, (pos1.y + pos2.y) / 2));
                        }
                        used = true;
                    }
                    else if (positions.ContainsKey(target) && positions.ContainsKey(a))
                    {
                        Vector2Int pos1 = positions[target];
                        Vector2Int pos2 = positions[a];
                        positions.Add(b, new Vector2Int(pos1.x * 2 - pos2.x, pos1.y * 2 - pos2.y));
                        used = true;
                    }
                    else if (positions.ContainsKey(target) && positions.ContainsKey(b))
                    {
                        Vector2Int pos1 = positions[target];
                        Vector2Int pos2 = positions[b];
                        positions.Add(a, new Vector2Int(pos1.x * 2 - pos2.x, pos1.y * 2 - pos2.y));
                        used = true;
                    }
                    else if (positions.ContainsKey(a))
                    {
                        
                        foreach (var connection in connections)
                        {
                            if (connection.ContainsKey(b) && connection.ContainsKey(target))
                            {
                                offset = GetOffset(connection, target, b);
                                found = true;
                                break;
                            }
                        }
                        // c = (a + b) / 2
                        // c = (a + c + offset) / 2
                        // c = a + offset
                        if (found)
                        {
                            Vector2Int position = positions[a] + offset;
                            positions.Add(target, position);
                        }
                        
                    }
                    else if (positions.ContainsKey(b))
                    {
                        foreach (var connection in connections)
                        {
                            if (connection.ContainsKey(a) && connection.ContainsKey(target))
                            {
                                offset = GetOffset(connection, target, a);
                                found = true;
                                break;
                            }
                        }

                        if (found)
                        {
                            Vector2Int position = positions[b] + offset;
                            positions.Add(target, position);
                        }
                        
                    }
                    else if (positions.ContainsKey(target))
                    {
                        foreach (var connection in connections)
                        {
                            if (connection.ContainsKey(a) && connection.ContainsKey(b))
                            {
                                offset = GetOffset(connection, b, a);
                                found = true;
                                break;
                            }
                        }

                        // c = (a + b) / 2
                        // c = (2*b + offset) / 2
                        // 2c = 2b + offset
                        // b = (2c - offset) / 2
                        if (found)
                        {
                            Vector2Int position = (2 * positions[target]) - offset;
                            position.x = position.x / 2;
                            position.y = position.y / 2;
                            positions.Add(b, position);
                        }      
                    }

                    if (used == false) { unusedInstructions.Add(instruction); }
                }
                if (positions.ContainsKey(name)) 
                { 
                    return positions;
                }
                instructions = unusedInstructions.ToArray();
            }

            // x = (d + e) / 2
            // x = (c + offC + b + offB) / 2
            //return positions;
        }

        private static Vector2Int GetOffset(Dictionary<string, (string, Vector2Int)> connections, string from, string to)
        {
            (string, Vector2Int) tuple = connections[to];
            if (tuple.Item1 == from) { return tuple.Item2; }
            else
            {
                return GetOffset(connections, from, tuple.Item1) + tuple.Item2;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Utils;
using static System.Net.Mime.MediaTypeNames;

namespace _2026
{
    internal class Day04 : IDay
    {
        public static long Part_1(string input)
        {
            string[] barcodes = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            long totalInstructions = 0;

            Dictionary<char, List<int>> requiredInstructions = new Dictionary<char, List<int>>();
            foreach (string barcode in barcodes)
            {
                requiredInstructions.Clear();
                for (int i = 0; i < barcode.Length; i++)
                {
                    if (barcode[i] == '?') { continue; }
                    if (requiredInstructions.ContainsKey(barcode[i]) == false)
                    {
                        requiredInstructions.Add(barcode[i], new List<int>());
                    }
                    requiredInstructions[barcode[i]].Add(i);
                }
                if (requiredInstructions.Count < 2)
                {
                    totalInstructions++;
                    continue;
                }

                int minLen = requiredInstructions.Count;
                while (true)
                {
                    StringBuilder instrucion = new StringBuilder(new string('?', minLen));
                    foreach (var (chr, positions) in requiredInstructions)
                    {
                        foreach (var pos in positions)
                        {
                            int instructionPos = pos % minLen;
                            if (instrucion[instructionPos] == '?') { instrucion[instructionPos] = chr; }
                            if (instrucion[instructionPos] == chr) { continue; }
                            minLen++;
                            goto _break;
                        }
                    }
                    if (CheckInstruction(instrucion.ToString(), barcode))
                    {
                        totalInstructions += minLen;
                        break;
                    }
                    else
                    {
                        // should not be hit but lets me check
                        minLen++;
                    }
                _break: { }
                }
                
            }


            return totalInstructions;
        }

        public static long Part_2(string input)
        {
            string[] barcodes = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            string barcode = string.Join("", barcodes);
            return Part_1(barcode);
        }

        private static bool CheckInstruction(string instruction, string barcode)
        {
            int repeted = barcode.Length / instruction.Length + 1;
            string instructions = DataUtils.RepeatStrBuilder(instruction, (uint)repeted);
            for (int i = 0; i < barcode.Length; i++)
            {
                if (barcode[i] == '?') { continue; }
                if (instructions[i] != barcode[i]) { return false; }
            }
            return true;
        }
    }
}

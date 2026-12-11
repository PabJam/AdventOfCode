using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Utils;

namespace _2026
{
    internal class Day11 : IDay
    {
        private enum InstructionType { Add, Sub }
        private class Instruction
        {

            public InstructionType type;
            public long constant;
            public bool conditional;
            public char condition;
            public long conditionConst;

            public static Instruction Parse(string instructionStr)
            {
                Instruction instruction = new Instruction();
                Match match;
                if (instructionStr.Substring(0,9) == "acc = acc")
                {
                    instruction.type = InstructionType.Add;
                    match = Regex.Match(instructionStr, @"acc \+ (-?\d+)");
                }
                else
                {
                    instruction.type = InstructionType.Sub;
                    match = Regex.Match(instructionStr, @"= (-?\d+) - acc");
                }
                instruction.constant = long.Parse(match.Groups[1].Value);
                match = Regex.Match(instructionStr, @"if acc ([><]) (-?\d+)");
                if (match.Success)
                {
                    instruction.conditional = true;
                    instruction.condition = match.Groups[1].Value[0];
                    instruction.conditionConst = long.Parse(match.Groups[2].Value);
                }
                else
                {
                    instruction.conditional = false;
                }
                return instruction;
            }

            public void Execute(ref long acc)
            {
                if (conditional)
                {
                    if (condition == '<') { if (acc >= conditionConst) { return; } }
                    else if (condition == '>') { if (acc <= conditionConst) { return; } }
                }
                if (type == InstructionType.Add)
                {
                    acc += constant;
                }
                else if (type == InstructionType.Sub)
                {
                    acc = constant - acc;
                }
            }

            public void Reverse(ref HashSet<long> accs)
            {
                HashSet<long> prev = new HashSet<long>();
                // acc = x - acc0
                // acc0 = x - acc

                // acc = acc0 + x
                // acc0 = acc - x
                foreach (long acc in accs)
                {
                    long acc0;
                    if (type == InstructionType.Add)
                    {
                        acc0 = acc - constant;
                    }
                    else
                    {
                        acc0 = constant - acc; 
                    }
                    if (conditional)
                    {
                        if (condition == '<') 
                        { 
                            if (acc0 < conditionConst)
                            { 
                                prev.Add(acc0);
                            } 
                            if (acc >= conditionConst)
                            {
                                prev.Add(acc);
                            }
                        }
                        else if (condition == '>') 
                        { 
                            if (acc0 > conditionConst) 
                            { 
                                prev.Add(acc0);
                            }
                            if (acc <= conditionConst)
                            {
                                prev.Add(acc);
                            }
                        }
                    }
                    else
                    {
                        prev.Add(acc0);
                    }
                    
                }
                accs = prev;
            }

        }

        public static long Part_1(string input)
        {
            string[] instructionStrings = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Instruction[] instructions = new Instruction[instructionStrings.Length];
            long acc = 2026;
            for (int i = 0; i < instructionStrings.Length; i++)
            {
                instructions[i] = Instruction.Parse(instructionStrings[i]);
            }
            foreach (Instruction instruction in instructions)
            {
                instruction.Execute(ref acc);
            }
            return acc;
        }

        public static long Part_2(string input)
        {
            string[] instructionStrings = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Instruction[] instructions = new Instruction[instructionStrings.Length];
            //HashSet<long> acc = new HashSet<long>() { 2026 };
            for (int i = 0; i < instructionStrings.Length; i++)
            {
                instructions[i] = Instruction.Parse(instructionStrings[i]);
            }
            Dictionary<long, long> counts = new Dictionary<long, long>();
            Dictionary<long, long> next = new Dictionary<long, long>();
            Dictionary<long, long> clean = new Dictionary<long, long>();
            for (int i = -10000; i <= 10000; i++)
            {
                counts[i] = 1;
                clean[i] = 0;
            }
            // acc = acc + x if acc < y numbers y to y + x - 1 get doubled
            // acc = x - acc shifts the counts to x - acc
            // acc = acc + x shifty the counts by x
            // acc = x - acc if acc > y doubles numbers < x and 0s numbers > y
            for (int i = 0; i < instructions.Length; i++)
            {
                next = new Dictionary<long, long>(clean);
                for (int j = -10000; j <= 10000; j++)
                {
                    for (int k = 0; k < counts[j]; k++)
                    {
                        long acc = j;
                        instructions[i].Execute(ref acc);
                        if (next.ContainsKey(acc) == false) { continue; }
                        next[acc]++;
                    }             
                }
                counts = next;
            }
            return 0;
        }
    }
}

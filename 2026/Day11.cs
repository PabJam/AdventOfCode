using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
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

            public void ExecuteRanges(List<NumberRange> ranges)
            {
                int split = ranges.Count;
                List<NumberRange> affected;
                if (conditional)
                {
                    long lower = 0;
                    long upper = 0;

                    if (condition == '>')
                    {
                        lower = conditionConst;
                        upper = conditionConst + 1;
                    }
                    else
                    {
                        upper = conditionConst;
                        lower = conditionConst - 1;
                    }

                    for (int i = 0; i < ranges.Count; i++)
                    {
                        if (ranges[i].Contains(lower) && ranges[i].Contains(upper))
                        {
                            NumberRange range = ranges[i];
                            ranges.RemoveAt(i);
                            ranges.InsertRange(i, range.Split(lower, upper));
                            split = i + 1;
                            break;
                        }
                        else if (ranges[i].start >= upper) { split = i; break; }
                    }

                    if (condition == '>')
                    {
                        affected = ranges[split..];
                    }
                    else
                    {
                        affected = ranges[..split];
                    }
                }
                else
                {
                    affected = ranges;
                }
                
                if (type == InstructionType.Add)
                {
                    for (int i = 0; i < affected.Count; i++)
                    {
                        affected[i].Shift(constant);
                    }
                }
                else
                {
                    for (int i = 0; i < affected.Count; i++)
                    {
                        affected[i].Mirror(constant);
                    }
                }

                ranges.Sort();
                NumberRange.MultiMerge(ranges);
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

        private class NumberRange : IComparable<NumberRange>
        {
            //public enum Relation { Smaller, Bigger, LowerBound, Upperbound, Contained, Contains, Equal };
            public long start;
            public long end;
            public long value;
            public NumberRange(long start = long.MinValue, long end = long.MaxValue, long value = 0)
            {
                this.start = start;
                this.end = end;
                this.value = value;
            }
            public bool Contains(long idx)
            {
                if (idx >= start && idx <= end) {  return true; }
                return false;
            }

            public List<NumberRange> Merge(NumberRange other)
            {
                
                List<NumberRange> ranges = new List<NumberRange>();
                if (end >= other.start && start <= other.end)
                {
                    long overlapStart, overlapEnd;
                    overlapStart = Math.Max(start, other.start);
                    overlapEnd = Math.Min(end, other.end);

                    if (start < overlapStart)
                    {
                        ranges.Add(new NumberRange(start, overlapStart - 1, value));
                    }
                    else if (other.start < overlapStart)
                    {
                        ranges.Add(new NumberRange(other.start, overlapStart - 1, other.value));
                    }
                    ranges.Add(new NumberRange(overlapStart, overlapEnd, value + other.value));
                    if (overlapEnd < end)
                    {
                        ranges.Add(new NumberRange(overlapEnd + 1, end, value));
                    }
                    else if (overlapEnd < other.end)
                    {
                        ranges.Add(new NumberRange(overlapEnd + 1, other.end, other.value));
                    }

                }
                else
                {
                    ranges.Add(this);
                    ranges.Add(other);
                    ranges.Sort();
                }
                return ranges;
            }

            public static void MultiMerge(List<NumberRange> ranges)
            {
                while (true)
                {
                    ranges.Sort();
                    bool merged = false;
                    for (int i = 1; i < ranges.Count; i++)
                    {
                        NumberRange lower = ranges[i - 1];
                        NumberRange higher = ranges[i];
                        if (lower.end >= higher.start && lower.start <= higher.end) { merged  = true; }
                        List<NumberRange> mergedRanges = lower.Merge(higher);
                        ranges.RemoveRange(i - 1, 2);
                        ranges.InsertRange(i - 1, mergedRanges);
                        i += mergedRanges.Count - 2;
                    }
                    if (merged == false) { return; } 
                }
            }

            public List<NumberRange> Split(long endLow, long startHigh)
            {
                List<NumberRange> ranges = new List<NumberRange>();
                if (startHigh - endLow != 1 || 
                    Contains(endLow) == false ||
                    Contains(startHigh) == false)
                {
                    ranges.Add(this);
                    return ranges;
                }

                ranges.Add(new NumberRange(start, endLow, value));
                ranges.Add(new NumberRange(startHigh, end, value));

                return ranges;
            }

            public void Shift(long ammount)
            {
                if (start != long.MinValue && start != long.MaxValue)
                {
                    start += ammount;
                }
                if (end != long.MinValue && end != long.MaxValue)
                {
                    end += ammount;
                }
            }

            public void Mirror(long shift)
            {
                long nextStart, nextEnd;
                if (start == long.MinValue)
                {
                    nextEnd = long.MaxValue;
                }
                else
                {
                    nextEnd = start * -1 + shift;
                }
                if (end == long.MaxValue)
                {
                    nextStart = long.MinValue;
                }
                else
                {
                    nextStart = end * -1 + shift;
                }
                if (nextStart < nextEnd)
                {
                    start = nextStart;
                    end = nextEnd;
                }
                else
                {
                    start = nextEnd;
                    end = nextStart;
                }
            }

            public override string ToString()
            {
                return $"({start}; {value}; {end})";
            }

            public int CompareTo(NumberRange? other)
            {
                if (other == null) {  return 1 ; }
                int cmp = start.CompareTo(other.start);
                return cmp != 0 ? cmp : end.CompareTo(other.end);
            }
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

            List<NumberRange> ranges = new List<NumberRange>();
            ranges.Add(new NumberRange(value: 1));
            // acc = acc + x if acc < y numbers y to y + x - 1 get doubled
            // acc = x - acc shifts the counts to x - acc
            // acc = acc + x shifty the counts by x
            // acc = x - acc if acc > y doubles numbers < x and 0s numbers > y
            for (int i = 0; i < instructions.Length; i++)
            {
                instructions[i].ExecuteRanges(ranges);
            }


            foreach (NumberRange range in ranges)
            {
                if (range.Contains(2026)) { return range.value; }
            }
            return 0;
        }
    }
}

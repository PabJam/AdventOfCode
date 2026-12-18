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
                int split = 0;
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
                            split = i;
                            break;
                        }
                        else if (ranges[i].Contains(lower)) 
                        {
                            // todo split correctly and only apply instruction to affected range
                            split = i;
                            break;
                        }
                    }
                }
                
                if (type == InstructionType.Add)
                {
                    for (int i = 0; i < ranges.Count; i++)
                    {
                        ranges[i].Shift(constant);
                    }
                }
                else
                {
                    // implement translation
                }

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

        private class NumberRange
        {
            public enum Relation { Smaller, Bigger, LowerBound, Upperbound, Contained, Contains, Equal };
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

            // Returns the relation from the few of this Numberrange
            public NumberRange.Relation GetRelation(NumberRange other)
            {
                if (end < other.start) { return Relation.Smaller; }
                if (start > other.end) { return Relation.Bigger; }
                if (start < other.start && end <= other.end) { return Relation.LowerBound; }
                if (start >= other.start && end > other.end) { return Relation.Upperbound; }
                if (start > other.start && end < other.end) {return Relation.Contained; }
                if (start < other.start && end > other.end) { return Relation.Contains; }
                return Relation.Equal;
            }
            public List<NumberRange> Merge(NumberRange other)
            {
                NumberRange.Relation relation = GetRelation(other);
                List<NumberRange> ranges = new List<NumberRange>();
                switch (relation)
                {
                    case Relation.Smaller:
                        ranges.Add(this);
                        ranges.Add(other);
                        break;
                    case Relation.Bigger:
                        ranges.Add(other);
                        ranges.Add(this);
                        break;
                    case Relation.LowerBound:
                        ranges.Add(new NumberRange(start, other.start - 1, value));
                        ranges.Add(new NumberRange(other.start, end, value + other.value));
                        ranges.Add(new NumberRange(end + 1, other.end, other.value));
                        break;
                    case Relation.Upperbound:
                        ranges.Add(new NumberRange(other.start, start - 1, other.value));
                        ranges.Add(new NumberRange(start, other.end, value + other.value));
                        ranges.Add(new NumberRange(other.end + 1, end, value));
                        break;
                    case Relation.Contained:
                        ranges.Add(new NumberRange(other.start, start - 1, other.value));
                        ranges.Add(new NumberRange(start, end, value + other.value));
                        ranges.Add(new NumberRange(end + 1, other.end, other.value));
                        break;
                    case Relation.Contains:
                        ranges.Add(new NumberRange(start, other.start -1 , value));
                        ranges.Add(new NumberRange(other.start, other.end, value + other.value));
                        ranges.Add(new NumberRange(other.end + 1, end, value));
                        break;
                    case Relation.Equal:
                        ranges.Add(this);
                        break;
                    default:
                        break;
                }
                return ranges;
            }

            public static void MultiMerge(List<NumberRange> ranges)
            {
                while (true)
                {
                    bool merged = false;
                    for (int i = 1; i < ranges.Count; i++)
                    {
                        NumberRange lower = ranges[i - 1];
                        NumberRange higher = ranges[i];
                        List<NumberRange> mergedRanges = lower.Merge(higher);
                        ranges.InsertRange(i - 1, mergedRanges);
                        if (mergedRanges.Count != 2) { merged  = true; }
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

            public override string ToString()
            {
                return $"({start}; {value}; {end})";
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

using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Utils;


namespace _2026
{
    internal class Day05 : IDay
    {
        public static long Part_1(string input)
        {
            input += " []";
            string[] buttons = input.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            HashSet<long> numbers = new HashSet<long>();
            
            for (int i = 0; i < buttons.Length; i++)
            {
                for (int j = 0; j < buttons.Length; j++)
                {
                    for(int k = 0; k < buttons.Length; k++)
                    {
                        long counter = 0;
                        string button0 = buttons[i];
                        string button1 = buttons[j];
                        string button2 = buttons[k];
                        counter = ExecuteButton(button0, counter);
                        counter = ExecuteButton(button1, counter);
                        counter = ExecuteButton(button2, counter);
                        numbers.Add(counter);
                    }
                }
            }
            long sum = 0;
            foreach (long number in numbers)
            {
                sum += number;
            }
            return sum; 
        }

        public static long Part_2(string input)
        {
            string[] buttons = input.Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            Dictionary<(long, string), long> transformations = new Dictionary<(long, string), long>();
            HashSet<long> numbers = new HashSet<long>();
            long counter = 0;
            ExploreTransformations(ref transformations, ref numbers, buttons, counter);

            long sum = 0;
            foreach (long number in numbers)
            {
                sum += number;
            }
            return sum;
        }

        private static void ExploreTransformations(ref Dictionary<(long, string), long> transformations, ref HashSet<long> numbers, string[] buttons, long counter)
        {
            if (numbers.Add(counter) == false) { return; }
            for (int i = 0; i < buttons.Length; i++)
            {
                if (transformations.ContainsKey((counter, buttons[i])) == false)
                {
                    long nextCntr = ExecuteButton(buttons[i], counter);
                    transformations.Add((counter, buttons[i]), nextCntr);
                    ExploreTransformations(ref transformations, ref numbers, buttons, nextCntr);
                }
            }
        }

        private static long ExecuteButton(string button, long prevCounter)
        {
            long counter = prevCounter;
            string counterStr = counter.ToString();
            if (button == "[oct]")
            {
                List<long> rems = new List<long>();
                long result = counter;
                while (true)
                {
                    rems.Add(result % 8);
                    result /= 8;
                    if (result == 0) { break; }
                }
                counterStr = "";
                for (int i = rems.Count - 1; i >= 0; i--)
                {
                    counterStr += rems[i].ToString();
                }
                counter = long.Parse(counterStr);
            }
            else if (button == "[bksp]")
            {
                if (counterStr.Length > 1)
                {
                    counterStr = counterStr.Substring(0, counterStr.Length - 1);
                    counter = long.Parse(counterStr);
                }
                else
                {
                    counter = 0;
                }
            }
            else if (button[1] == '*')
            {
                Match match = Regex.Match(button, @"\[\*(\d+)\]");
                long mult = long.Parse(match.Groups[1].Value);
                counter *= mult;
            }
            else if (button[1] == '/')
            {
                Match match = Regex.Match(button, @"\[/(\d+)\]");
                long div = long.Parse(match.Groups[1].Value);
                counter /= div;
            }
            else if (button.Contains("->"))
            {
                Match match = Regex.Match(button, @"\[(\d+)->(\d+)\]");
                char find = match.Groups[1].Value[0];
                char replace = match.Groups[2].Value[0];
                StringBuilder sb = new StringBuilder(counterStr);
                for (int i = 0; i < sb.Length; i++)
                {
                    if (sb[i] == find) { sb[i] = replace; }
                }
                counter = long.Parse(sb.ToString());
            }
            else if (button == "[]")
            {
                // no button pressed
            }
            else
            {
                Match match = Regex.Match(button, @"\[(\d+)\]");
                string digit = match.Groups[1].Value;
                if (counter == 0) { counter = long.Parse(digit); }
                else { counter = long.Parse(counterStr + digit); }
            }
            
            if (counter > 9999) { counter = prevCounter; }
            return counter;
        }

    }
}

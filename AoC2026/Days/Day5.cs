using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(5)]
file class Day5 : IDay
{
    public IAocContext Setup(IAocContext ctx) => ctx
        .Solvers
            .Callback(1, Part1, ParseButtons)
            .Callback(2, Part2, ParseButtons)
        .TestRaw("Raw", $"[9] [*9] [/2] [1->9] [oct] [bksp]")
        .Input("input"); // > 35332647

    //ToDo: konstruktor żeby parsować raz.

    private IEnumerable<IButton> ParseButtons(TestState t)
    {
        foreach (var btn in t.GetLine().Split(' ', StringSplitOptions.RemoveEmptyEntries)
                     .Select(b => b.Replace('[', ' ').Replace(']', ' ').Trim()))
        {
            if (btn == "oct")
                yield return new Octal();
            else if (btn == "bksp")
                yield return new Backspace();
            else if (btn.Contains("->"))
            {
                var parts = btn.Split("->");
                yield return new Replace(parts[0].First(), parts[1].First());
            }
            else if (btn.StartsWith("*"))
                yield return new Multiply(int.Parse(btn.Substring(1)));
            else if (btn.StartsWith("/"))
                yield return new Divide(int.Parse(btn.Substring(1)));
            else
                yield return new Digit(int.Parse(btn));
        }
    }

    private string Part1(IEnumerable<IButton> buttons)
        => GetAvailableOutcomes(buttons.ToArray(), 3).Sum().ToString();

    private IButton[] _buttons;

    private string Part2(IEnumerable<IButton> buttons)
        => GetAvailableOutcomes(buttons.ToArray()).Sum().ToString();


    private IEnumerable<int> GetAvailableOutcomes(IButton[] buttons, int? maxSteps = null)
    {
        Func<int, bool> shouldEnd = maxSteps.HasValue ? 
            (step => step > maxSteps) : 
            (_ => false);

        var toProcess = new List<int>() { 0 };
        var processed = new List<int>();
        var step = 0;

        while (!shouldEnd(step++))
        {
            var nextToProcess = new List<int>();
            while (toProcess.Any())
            {
                var currVal = toProcess.First();
                toProcess.Remove(currVal);
                foreach (var button in buttons)
                {
                    var nextVal = button.Process(currVal);
                    if (nextVal == currVal || nextVal > 10000)
                        continue;
                    if (!processed.Contains(nextVal) && !toProcess.Contains(nextVal) && !nextToProcess.Contains(nextVal))
                        nextToProcess.Add(nextVal);
                }

                processed.Add(currVal);
            }

            if (nextToProcess.Count == 0)
                return processed;
            toProcess = nextToProcess;
        }
        
        return processed;
    }

    private interface IButton
    {
        int Process(int value);
    }

    private class Digit(int Value) : IButton
    {
        public int Process(int value)
            => value < 1000 ? value * 10 + Value : value;
    }

    private class Multiply(int Value) : IButton
    {
        public int Process(int value)
            => value * Value < 10000 ? value * Value : value;
    }

    private class Divide(int Value) : IButton
    {
        public int Process(int value)
            => value / Value;
    }

    private class Replace(char From, char To) : IButton
    {
        public int Process(int value)
            => int.Parse(value.ToString().Replace(From, To));
    }

    private class Octal() : IButton
    {
        public int Process(int value)
        {
            var oct = int.Parse(Convert.ToString(value, 8));
            return oct < 10000 ? oct : value;
        }
    }

    private class Backspace() : Divide(10)
    {
    }
};
using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(5)]
file class Day5: IDay
{
    public IAocContext Setup(IAocContext ctx) => ctx
        .Callback(1, Part1, ParseButtons)
        //.Callback(2, Part2, ParseButtons)
        .TestRaw("Raw", $"[9] [*9] [/2] [1->9] [oct] [bksp]")
        .Input("input"); // > 35332647
    
    private IEnumerable<IButton> ParseButtons(TestState t)
    {
        foreach(var btn in t.GetLine().Split(' ', StringSplitOptions.RemoveEmptyEntries)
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
        => ButtonOptions(0, buttons, 3).Distinct().Sum().ToString();

    private IButton[] _buttons;
    private string Part2(IEnumerable<IButton> buttons)
    {
        var size = -1;
        var i = 5;
        do
        {
            var result = ButtonOptions(0, buttons, i).Distinct().ToList();
            Console.WriteLine($"{i}: {result.Count} numbers");
            if (result.Count == size)
                return result.Sum().ToString();
            size = result.Count;
            i++;
        } while (true);
    }

    private int[] ButtonOptions(int value, IEnumerable<IButton> buttons, int depth)
    {
        if (depth == 0 || !buttons.Any())
            return new[] { value };

        var results = new List<int>();
        foreach (var button in buttons)
            results.AddRange(ButtonOptions(button.Process(value), buttons.Where(b => b != button), depth - 1));

        return results.Distinct().ToArray();
    }

    private readonly IList<int> _processed = new List<int>();
    private void Permutate(int value)
    {
        if(_processed.Contains(value))
            return;
        
        _processed.Add(value);
        var worthProcessing = _buttons.Where(b => b.isWorthProcessing(value)).ToList();
        if (!worthProcessing.Any())
            return;

        foreach (var button in worthProcessing)
            Permutate(button.Process(value));
    }
    
    private interface IButton
    {
        int Process(int value);
        bool isWorthProcessing(int value);
    }

    private class Digit(int Value) : IButton
    {
        public int Process(int value)
            => value < 1000 ? value * 10 + Value : value;

        public bool isWorthProcessing(int value)
            => value  < 1000;

        public override string ToString() => $"[{Value}]";
    }
    private class Multiply(int Value) : IButton
    {
        public int Process(int value)
            => value * Value < 10000 ? value * Value : value;
        public bool isWorthProcessing(int value)
            => value * Value < 10000 && value * Value != value;
        public override string ToString() => $"[*{Value}]";
    }

    private class Divide(int Value) : IButton
    {
        public int Process(int value)
            => value / Value;

        public bool isWorthProcessing(int value)
            => value > 0 && value / Value != value;

        public override string ToString() => $"[/{Value}]";
    }

    private class Replace(char From, char To) : IButton
    {
        public int Process(int value)
            => int.Parse(value.ToString().Replace(From, To));

        public bool isWorthProcessing(int value)
            => value.ToString().Contains(From);

        public override string ToString() => $"[{From}->{To}]";
    }
    private class Octal() : IButton
    {
        public int Process(int value)
        {
            var oct = int.Parse(Convert.ToString(value, 8));
            return oct < 10000 ? oct : value;
        }

        public bool isWorthProcessing(int value)
        {
            var oct = int.Parse(Convert.ToString(value, 8));
            return oct < 10000 && oct != value;
        }

        public override string ToString() => $"[oct]";
    }

    private class Backspace() : Divide(10)
    {
        public override string ToString() => $"[bksp]";
    }
}
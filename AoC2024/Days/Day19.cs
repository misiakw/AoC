using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2024.Days;

public class Day19: IDay
{
    public void RunAoC() => this.Setup()
        .Callback(1, t => Part1(t.GetLines())).Skip()
        .Callback(2, t => Part2(t.GetLines()))
        .Test("example", "Inputs/Day19/example.txt")
        .Input("input")
        //.Part(1).Correct(363)
        //.Part(2).Correct()
        .Run();
    
    public string Part1(IEnumerable<string> input)
    {
        IList<string> towels = input.First().Split(',').Select(s => s.Trim()).ToList();
        int ctr = 0;

        foreach (var pattern in input.Skip(2))
            if (CanMake(towels, pattern))
                ctr++;
        return ctr.ToString();
    }
    public string Part2(IEnumerable<string> input)
    {
        IList<string> towels = input.First().Split(',').Select(s => s.Trim()).ToList();
        int ctr = 0;

        foreach (var pattern in input.Skip(2))
            if(CanMake(towels, pattern))
                ctr += AmountOfPatternOptions(towels, pattern);
        return ctr.ToString();
    }

    private bool CanMake(IList<string> towels, string pattern)
    {
        foreach (var towel in towels.Where(pattern.StartsWith))
        {
            if (towel == pattern)
                return true;
            if (CanMake(towels, pattern.Substring((towel.Length))))
                return true;
        }

        return false;
    }

    private int AmountOfPatternOptions(IList<string> towels, string pattern)
    {
        var ctr = 0;
        foreach (var towel in towels.Where(pattern.StartsWith))
        {
            if (towel == pattern)
                ctr++;
            else
                ctr += AmountOfPatternOptions(towels, pattern.Substring((towel.Length)));
        }

        return ctr;
    }
}
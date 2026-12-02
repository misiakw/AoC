using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;

namespace AoC2026.Days;

[DayNum(0)]
file class Day0: IDay
{
    public void RunAoC()
    {
        var daynum = 0;
        AocRuntime.Day<Day0>(daynum)
            //.Callback(1, (d, t) => d.Part1(t.GetLines()))
            //.Callback(2, (d, t) => d.Part2(t.GetLines()))
            .Test("example", $"Inputs/Day{daynum}/example.txt")
            .Test("input", $"Inputs/Day{daynum}/input.txt")
            .Run();
    }
    
    private string Part1(IEnumerable<string> lines)
    {
        throw new NotImplementedException();
    }
    
    private string Part2(IEnumerable<string> lines)
    {
        throw new NotImplementedException();
    }
}
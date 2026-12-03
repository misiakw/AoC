using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(0)]
file class Day0: IDay
{
    public void RunAoC()
    {
        this.Setup()
            .Callback(1, Part1, t => t.GetLines())
            .Callback(2, Part2, t => t.GetLines())
            //.Test("example", $"Inputs/Day{daynum}/example.txt")
            .Input("input")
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
using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;

namespace AoC2026.Days;

[DayNum(1)]
file class Day1: IDay
{
    public void RunAoC()
    {
        AocRuntime.Day<Day1>(1)
            .Callback(1, (d, t) => d.Part1(t.GetLines<long>()))
            .Callback(2, (d, t) => d.Part2(t.GetLines<long>()))
            .TestRaw("example", "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76")
            .Input("input")
            .Run();
    }
    
    private string Part1(IEnumerable<long> lines)
    {
        var dict = new Dictionary<long, long>();
        foreach (var line in lines)
            if (dict.ContainsKey(line))
                dict[line]++;
            else
                dict[line] = 1;
        
        return dict.OrderByDescending(x => x.Value).Take(3)
            .Aggregate(1L, (product, x) => product * x.Key).ToString();
    }
    
    private string Part2(IEnumerable<long> lines)
    {
        var dict = new Dictionary<long, long>();
        foreach (var line in lines)
            if (dict.ContainsKey(line))
                dict[line]++;
            else
                dict[line] = 1;
        
        return dict.OrderBy(x => x.Value).Take(3)
            .Aggregate(1L, (product, x) => product * x.Key).ToString();
    }
}
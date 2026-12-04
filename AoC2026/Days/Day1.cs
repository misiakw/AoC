using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(1)]
file class Day1: IDay
{
    public IAocContext Setup(IAocContext ctx)
        => ctx
            .Solvers
                .Part1(Part1, t => t.GetLines<long>())
                .Part2(Part2, t => t.GetLines<long>())
            .TestRaw("example", "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76")
            .Input("input");
    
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
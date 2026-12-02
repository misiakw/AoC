using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;

namespace AoC2026.Days;

[DayNum(2)]
file class Day2: IDay
{
    public void RunAoC()
    {
        var daynum = 2;
        AocRuntime.Day<Day2>(daynum)
            .Callback(1, (d, t) => d.Part1(t.GetLine()))
            .Callback(2, (d, t) => d.Part2(t.GetLine()))
            .Test("roygbv", $"Inputs/Day{daynum}/roygbv.txt")
            .Test("vbgyor", $"Inputs/Day{daynum}/vbgyor.txt")
            .Test("vvvvvv", $"Inputs/Day{daynum}/vvvvvv.txt")
            .Test("example", $"Inputs/Day{daynum}/example.txt")
            .Test("input", $"Inputs/Day{daynum}/input.txt")
            .Run();
    }
    
    //r o y g b v
    private static readonly IReadOnlyDictionary<char, IReadOnlyDictionary<char, int>> distMap = new Dictionary<char, IReadOnlyDictionary<char, int>>()
    {
        { 'r', new  Dictionary<char, int>()
                { {'r', 6}, {'o', 1}, {'y', 2}, {'g', 3}, {'b', 4}, {'v', 5}} },
        { 'o', new  Dictionary<char, int>()
            { {'r', 5}, {'o', 6}, {'y', 1}, {'g', 2}, {'b', 3}, {'v', 4}} },
        { 'y', new  Dictionary<char, int>()
            { {'r', 4}, {'o', 5}, {'y', 6}, {'g', 1}, {'b', 2}, {'v', 3}} },
        { 'g', new  Dictionary<char, int>()
            { {'r', 3}, {'o', 4}, {'y', 5}, {'g', 6}, {'b', 1}, {'v', 2}} },
        { 'b', new  Dictionary<char, int>()
            { {'r', 2}, {'o', 3}, {'y', 4}, {'g', 5}, {'b', 6}, {'v', 1}} },
        { 'v', new  Dictionary<char, int>()
            { {'r', 1}, {'o', 2}, {'y', 3}, {'g', 4}, {'b', 5}, {'v', 6}} }
    };
    
    private string Part1(string line)
    {
        var curr = 'r';
        var steps = 0;
        foreach (var c in line)
        {
            steps += distMap[curr][c];
            curr = c;
        }
        return steps.ToString();
    }
    
    private string Part2(string line)
    {
        var stepCounts = new Dictionary<char, int>()
            { {'r', 0}, {'o', 0}, {'y', 0}, {'g', 0}, {'b', 0}, {'v', 0} };
        foreach (var c in line)
                stepCounts[c]++;
        
        var curr = 'r';
        var src = distMap[curr].OrderByDescending(kv => kv.Value)
            .Where(kv => stepCounts[kv.Key] > 0)
            .Select(kv => (key: kv.Key, value: stepCounts[kv.Key])).ToArray();
        var steps = string.Empty;
        
        while(src.Any())
        {
            var next = src.First();
            for(var i = 0; i<next.value; i++)
                steps = $"{steps}{next.key}";
            stepCounts[next.key] = 0;
            curr = next.key;
            src = distMap[curr].OrderByDescending(kv => kv.Value)
                .Where(kv => stepCounts[kv.Key] > 0)
                .Select(kv => (key: kv.Key, value: stepCounts[kv.Key])).ToArray();
        }

        return Part1(steps);
    }
}
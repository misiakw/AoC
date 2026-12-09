using System.Text.RegularExpressions;
using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(7)]
file class Day7 : IDay
{
    public IAocContext Setup(IAocContext ctx) => ctx
        .Solvers
        .Part1(Part1, ParseInput)
        //.Part2(Part2, ParseInput)
        .Test("example", $"Inputs/Day7/example.txt")
        //.Skip(2)
        .Input("input");

    private Dictionary<string, IList<Location>> ParseInput(TestState state)
    {
        var dict = new Dictionary<string, IList<Location>>();
        var relate = new Dictionary<string, IList<Location>>();
        Location shovel = null;
        foreach (var descr in state.GetLines())
        {
            if (descr.Contains("from"))
                AddFromLocation(descr, dict, relate);
            else if (descr.Contains("between"))
                AddBetweenLocation(descr, dict, relate);
            else
                AddExactLocation(descr, dict);
        }
        
        var toRemove = relate.Where(kv => dict.ContainsKey(kv.Key) && dict[kv.Key].Any(l => l.IsSolveable())).ToDictionary();
        foreach (var match in toRemove)
            relate.Remove(match.Key);

        foreach (var rel in relate)
            foreach (var loc in rel.Value)
                AddToDict(dict, rel.Key, loc.GetPos, loc.IsSolveable, true);

        return dict;
    }

    private string Part1(Dictionary<string, IList<Location>> dict)
    {
        var loc = dict["SHOVEL"].First(l => l.IsSolveable());
        var (x, y) = loc.GetPos();
        return $"{x},{y}";
    }

    private string Part2(Dictionary<string, IList<Location>> dict)
    {
        //var loc = dict["X"].First(l => l.IsSolveable());
        var HFMTW = dict["HFMTW"].First(l => l.IsSolveable());
        var CM = dict["CM"].First(l => l.IsSolveable());
        
        //var (x, y) = loc.GetPos();
        //return $"{x},{y}";
        return "";
    }

    private class Location
    {
        //protected (long x, long y)? Position;
        public Func<(long x, long y)> GetPos { get; init; }
        public Func<bool> IsSolveable { get; init; }
        public string Name { get; init; } = string.Empty;
    }

    private void AddToDict(IDictionary<string, IList<Location>> dict, string name, Func<(long x, long y)> getPos, Func<bool> isSolveable, bool skipCheck = false)
    {
        if (!dict.ContainsKey(name))
            dict[name] = new List<Location>();

        if (dict[name].Any(l => l.IsSolveable()))
            return;
        
        if (isSolveable() && !skipCheck)
        {
            var pos = getPos();
            dict[name].Clear();
            dict[name].Add(new Location()
            {
                Name = name,
                GetPos = () => pos,
                IsSolveable = () => true
            });
        }
        else
        {
            dict[name].Add(new Location()
            {
                Name = name,
                GetPos = getPos,
                IsSolveable = isSolveable
            });
        }
    }
    
    private void AddFromLocation(string line, IDictionary<string, IList<Location>> dict, IDictionary<string, IList<Location>> relate)
    {
        var match = Regex.Match(line, @"([A-Z]+) is ([\+|-]?\d+),([\+|-]?\d+) from ([A-Z]+)");
        var (offsetX, offsetY) = (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value));
        var sourceLoc = match.Groups[4].Value;
        var name = match.Groups[1].Value;
        
        AddToDict(dict, name,
            () =>
            {
                var (sx, sy) = dict[sourceLoc].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                return (sx + offsetX, sy + offsetY);
            },
            () => dict.ContainsKey(sourceLoc) && dict[sourceLoc].Any(l => l.IsSolveable())
        );
        
        if (!dict.ContainsKey(sourceLoc) || !dict[sourceLoc].Any(l => l.IsSolveable()))
            AddToDict(relate, sourceLoc,
                () =>
                {
                    var (sx, sy) = dict[name].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                    return (sx - offsetX, sy - offsetY);
                },
                () => dict.ContainsKey(name) && dict[name].Any(l => l.IsSolveable())
            );
    }

    private void AddBetweenLocation(string line, IDictionary<string, IList<Location>> dict, IDictionary<string, IList<Location>> relate)
    {
        var match = Regex.Match(line, @"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");
        var name = match.Groups[1].Value;
        var sources = new[] { match.Groups[2].Value, match.Groups[3].Value };

        AddToDict(dict, name,
            () =>
            {
                var (sx, sy) = dict[sources[0]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                var (ex, ey) = dict[sources[1]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                return ((sx + ex) / 2, (sy + ey) / 2);
            },
            () => sources.All(s => dict.ContainsKey(s) && dict[s].Any(l => l.IsSolveable()))
        );
        
        if (!dict.ContainsKey(sources[0]) || !dict[sources[0]].Any(l => l.IsSolveable()))
            AddToDict(relate, sources[0],
                () =>
                {
                    var (sx, sy) = dict[name].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                    var (ex, ey) = dict[sources[1]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                    return (2 * sx - ex, 2 * sy - ey);
                },
                () => (dict.ContainsKey(name) && dict[name].Any(l => l.IsSolveable())) 
                                    && (dict.ContainsKey(sources[1]) && dict[sources[1]].Any(l => l.IsSolveable())) 
            );
        
        if (!dict.ContainsKey(sources[1]) || !dict[sources[1]].Any(l => l.IsSolveable()))
            AddToDict(relate, sources[0],
                () =>
                {
                    var (sx, sy) = dict[name].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                    var (ex, ey) = dict[sources[0]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                    return (2 * sx - ex, 2 * sy - ey);
                },
                () => (dict.ContainsKey(name) && dict[name].Any(l => l.IsSolveable())) 
                                    && (dict.ContainsKey(sources[0]) && dict[sources[0]].Any(l => l.IsSolveable())) 
            );
        
    }
    private void AddExactLocation(string line, IDictionary<string, IList<Location>> dict)
    {
        var match = Regex.Match(line, @"([A-Z]+) is at (\d+),(\d+)");
        AddToDict(dict, match.Groups[1].Value,
            () => (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value)),
            () => true
        );
    }
    
    
    /*

    private class BetweenLocation : FuncLocation
    {
        public BetweenLocation(string line, IDictionary<string, IList<Location>> list, bool skipReverse = false) : base(list)
        {
            var match = Regex.Match(line, @"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");
            Name = match.Groups[1].Value;
            var sources = new[] { match.Groups[2].Value, match.Groups[3].Value };
            LocationFunc = () =>
            {
                var (sx, sy) = list[sources[0]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                var (ex, ey) = list[sources[1]].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                return ((sx + ex) / 2, (sy + ey) / 2);
            };
            SolveableFunc = () => sources.All(s => list.ContainsKey(s) && list[s].Any(l => l.IsSolveable()));
        }
    }*/
}
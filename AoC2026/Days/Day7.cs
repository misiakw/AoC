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
        Location shovel = null;
        foreach (var descr in state.GetLines())
        {
            Location tmp = descr.Contains("from")
                ? new OffsetLocation(descr, dict)
                : descr.Contains("between")
                    ? new BetweenLocation(descr, dict)
                    : new ExactLocation(descr);
            if (tmp.IsSolveable() && tmp is not ExactLocation)
                tmp = new ExactLocation(tmp.Name, tmp.GetPos().x, tmp.GetPos().y);
            if (!dict.ContainsKey(tmp.Name))
                dict[tmp.Name] = new List<Location>();
            dict[tmp.Name].Add(tmp);
        }

        foreach (var locations in dict.Values)
        {
            if (locations.Any(l => l.IsSolveable()))
            {
                var tmp = locations.First(l => l.IsSolveable());
                if (tmp is not ExactLocation)
                    tmp = new ExactLocation(tmp.Name, tmp.GetPos().x, tmp.GetPos().y);
                locations.Clear();
                locations.Add(tmp);
            }
        }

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

    public abstract class Location
    {
        protected (long x, long y)? Position;
        public abstract (long x, long y) GetPos();
        public abstract bool IsSolveable();
        public string Name { get; init; } = string.Empty;
    }

    private class ExactLocation : Location
    {
        public override bool IsSolveable() => true;
        public override (long x, long y) GetPos() => Position!.Value;

        public ExactLocation(string line)
        {
            var match = Regex.Match(line, @"([A-Z]+) is at (\d+),(\d+)");
            Name = match.Groups[1].Value;
            Position = (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value));
        }

        public ExactLocation(string name, long x, long y)
        {
            Name = name;
            Position = (x, y);
        }
    }

    private abstract class FuncLocation(IDictionary<string, IList<Location>> List) : Location
    {
        public override (long x, long y) GetPos()
        {
            if (!Position.HasValue)
                Position = LocationFunc();
            return Position.Value;
        }

        public override bool IsSolveable() => SolveableFunc();
        protected Func<(long x, long y)> LocationFunc { get; init; } = null!;
        protected Func<bool> SolveableFunc { get; init; } = () => false;
    }

    private class OffsetLocation : FuncLocation
    {
        public OffsetLocation(string line, IDictionary<string, IList<Location>> list, bool skipReverse = false) : base(list)
        {
            var match = Regex.Match(line, @"([A-Z]+) is ([\+|-]?\d+),([\+|-]?\d+) from ([A-Z]+)");
            Name = match.Groups[1].Value;
            var (offsetX, offsetY) = (long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value));
            var sourceLoc = match.Groups[4].Value;
            LocationFunc = () =>
            {
                var (sx, sy) = list[sourceLoc].FirstOrDefault(l => l.IsSolveable())!.GetPos();
                return (sx + offsetX, sy + offsetY);
            };
            SolveableFunc = () => list.ContainsKey(sourceLoc) && list[sourceLoc].Any(l => l.IsSolveable());

            if (!skipReverse) 
                if (!list.ContainsKey(sourceLoc) || !list[sourceLoc].Any(l => l.IsSolveable()))
                {
                    var reverse = new OffsetLocation($"{sourceLoc} is {-offsetX},{-offsetY} from {Name}", list, true);
                    if (!list.ContainsKey(sourceLoc))
                        list[sourceLoc] = new List<Location>();
                    list[sourceLoc].Add(reverse);
                }
        }
    }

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
    }
}
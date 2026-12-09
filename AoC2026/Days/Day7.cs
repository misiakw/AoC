

using ImageMagick;

namespace AoC2026.Days;

using System.Text.RegularExpressions;
using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

using LocationPos = (long x, long y);
using SingleFixture = (string a, Func<(long x, long y), (long x, long y)> fixtureFunc);
using DualFixture = (string a, string b, Func<(long x, long y), (long x, long y), (long x, long y)> fixtureFunc);

[DayNum(7)]
file class Day7 : IDay
{
    
    
    public IAocContext Setup(IAocContext ctx) => ctx
        .Solvers
        .Part1(Part1, ParseInput)
        .Part2(Part2, ParseInput)
        .Test("example", $"Inputs/Day7/example.txt")
        .Skip(2)
        .Input("input");

    private IDictionary<string, LocationPos> ParseInput(TestState state)
    {
        var builder = new Builder();
        foreach (var descr in state.GetLines())
        {
            if (descr.Contains("from"))
            {
                builder.AddFromLocation(descr);
            }
            else if (descr.Contains("between"))
            {
                builder.AddBetweenLocation(descr);
            }
            else
            {
                var match = Regex.Match(descr, @"([A-Z]+) is at (\d+),(\d+)");
                builder.AddExactLocation(match.Groups[1].Value, long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value));
            }
        }

        
        return builder.Build();
    }

    private string Part1(IDictionary<string, LocationPos> dict)
    {
        var loc = dict["SHOVEL"];
        return $"{loc.x},{loc.y}";
    }

    private string Part2(IDictionary<string, LocationPos> dict)
    {
        
        
        var loc = dict["X"];
        //var HFMTW = dict["HFMTW"].First(l => l.IsSolveable());
        //var CM = dict["CM"].First(l => l.IsSolveable());
        
        //var (x, y) = loc.GetPos();
        //return $"{x},{y}";
        return "";
    }

    private class Builder
    {
        private union LocationFixture(SingleFixture, DualFixture);

        private IDictionary<string, LocationPos> _locations = new Dictionary<string, LocationPos>();

        private IDictionary<string, IList<LocationFixture>>
            _fixtures = new Dictionary<string, IList<LocationFixture>>();

        public IDictionary<string, LocationPos> Build()
        {
            SolveFixtures();
            return _locations;
        }

        public void AddFromLocation(string line)
        {
            var match = Regex.Match(line, @"([A-Z]+) is ([\+|-]?\d+),([\+|-]?\d+) from ([A-Z]+)");
            var name = match.Groups[1].Value;
            var x = long.Parse(match.Groups[2].Value);
            var y = long.Parse(match.Groups[3].Value);
            var relatedLoc = match.Groups[4].Value;

            if (_locations.ContainsKey(name))
                return;

            if (_locations.ContainsKey(relatedLoc))
            {
                var (sx, sy) = _locations[relatedLoc];
                AddExactLocation(name, sx + x, sy + y);
                return;
            }

            if (!_fixtures.ContainsKey(name))
                _fixtures[name] = new List<LocationFixture>();
            _fixtures[name].Add((relatedLoc, (loc) => (loc.x + x, loc.y + y)));

            if (!_fixtures.ContainsKey(relatedLoc))
                _fixtures[relatedLoc] = new List<LocationFixture>();
            _fixtures[relatedLoc].Add((name, (loc) => (loc.x - x, loc.y - y)));
        }

        public void AddBetweenLocation(string line)
        {
            var match = Regex.Match(line, @"([A-Z]+) is between ([A-Z]+) and ([A-Z]+)");
            var name = match.Groups[1].Value;
            var sources = new[] { match.Groups[2].Value, match.Groups[3].Value };

            // both locations are known, we can calculate the new location directly
            if (sources.All(s => _locations.ContainsKey(s)))
            {
                var (ax, ay) = _locations[sources[0]];
                var (bx, by) = _locations[sources[1]];
                AddExactLocation(name, (ax + bx) / 2, (ay + by) / 2);
                return;
            }

            // neither location is known, we need to add a fixture to calculate the new location later
            if (sources.All(s => !_locations.ContainsKey(s)))
            {
                if (!_fixtures.ContainsKey(name))
                    _fixtures[name] = new List<LocationFixture>();
                _fixtures[name].Add((sources[0], sources[1],
                    (loc1, loc2) => ((loc1.x + loc2.x) / 2, (loc1.y + loc2.y) / 2)));

                if (!_fixtures.ContainsKey(sources[0]))
                    _fixtures[sources[0]] = new List<LocationFixture>();
                _fixtures[sources[0]]
                    .Add((name, sources[1], (loc1, loc2) => (2 * loc1.x - loc2.x, 2 * loc1.y - loc2.y)));

                if (!_fixtures.ContainsKey(sources[1]))
                    _fixtures[sources[1]] = new List<LocationFixture>();
                _fixtures[sources[1]]
                    .Add((name, sources[0], (loc1, loc2) => (2 * loc1.x - loc2.x, 2 * loc1.y - loc2.y)));
                return;
            }

            // location 1 is known, we can calculate the new location directly
            if (_locations.TryGetValue(sources[0], out var locA))
            {
                if (!_fixtures.ContainsKey(name))
                    _fixtures[name] = new List<LocationFixture>();
                _fixtures[name].Add((sources[1], (loc1) => ((locA.x + loc1.x) / 2, (locA.y + loc1.y) / 2)));

                if (!_fixtures.ContainsKey(sources[1]))
                    _fixtures[sources[1]] = new List<LocationFixture>();
                _fixtures[sources[1]].Add((name, (loc1) => (2 * loc1.x - locA.x, 2 * loc1.y - locA.y)));
            }

            if (_locations.TryGetValue(sources[1], out var locB))
            {
                if (!_fixtures.ContainsKey(name))
                    _fixtures[name] = new List<LocationFixture>();
                _fixtures[name].Add((sources[0], (loc1) => ((locB.x + loc1.x) / 2, (locB.y + loc1.y) / 2)));

                if (!_fixtures.ContainsKey(sources[0]))
                    _fixtures[sources[0]] = new List<LocationFixture>();
                _fixtures[sources[0]].Add((name, (loc1) => (2 * loc1.x - locB.x, 2 * loc1.y - locB.y)));
            }
        }

        public void AddExactLocation(string name, long x, long y)
        {

            if (!_locations.ContainsKey(name))
                _locations[name] = (x, y);
            if (_fixtures.ContainsKey(name))
                _fixtures.Remove(name);

            SolveFixtures();
        }

        private void SolveFixtures()
        {
            do
            {
                var solveable = _fixtures.Where(f => f.Value.Any(CanSolveFixture))
                    .Select(kv => (kv.Key, kv.Value.First(CanSolveFixture))).ToArray();

                if (!solveable.Any())
                    break;
                var (fixName, fixture) = solveable.First();

                var pos = fixture switch
                {
                    SingleFixture single => single.fixtureFunc(_locations[single.a]),
                    DualFixture dual => dual.fixtureFunc(_locations[dual.a], _locations[dual.b]),
                    _ => throw new InvalidOperationException("Unknown fixture type")
                };
                _locations[fixName] = pos;
                _fixtures.Remove(fixName);
            } while (true);
        }

        private bool CanSolveFixture(LocationFixture fixture)
            => fixture switch
            {
                SingleFixture single => _locations.ContainsKey(single.a),
                DualFixture dual => _locations.ContainsKey(dual.a) && _locations.ContainsKey(dual.b),
                _ => false
            };
    }
}
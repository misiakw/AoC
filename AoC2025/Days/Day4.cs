using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime.RuntimeExtensions;
using AoC.Common.Abstractions;

namespace AoC2025.Days
{
    internal class Day4: IDay
    {
        public void RunAoC()
        {
            this.Setup()
                .Callback(1, Part1, t => t.GetMap(true))
                .Callback(2, Part2, t => t.GetMap(true))
                .Test("example", "Inputs/Day4/example.txt")
                    .Part(1).Part(2)
                .Input("input")
                    .Part(1).Part(2)
                .Run();
        }

        private string Part1(IMap<char> map)
        {
            return RemoveStep(map).Count().ToString();
        }
        private string Part2(IMap<char> map)
        {
            var ctr = 0;
            IList<(int x, int y)> toRemove;
            do
            {
                toRemove = RemoveStep(map).ToList();
                ctr += toRemove.Count();
                foreach (var point in toRemove)
                    map[point.x, point.y] = '.';
            }
            while(toRemove.Any());

            return ctr.ToString();
        }
        private IEnumerable<(int x, int y)> RemoveStep(IMap<char> map)
        {
            for (var y = 0; y <= map.Height; y++)
                for (var x = 0; x <= map.Width; x++)
                    if (map[x, y] == '@')
                        if (neighbourCount(map, x, y) < 4)
                            yield return (x, y);
        }

        private int neighbourCount(IMap<char> map, long x, long y)
        {
            var ctr = 0;
            for (var ly = y - 1; ly <= y + 1; ly++)
                for (var lx = x - 1; lx <= x + 1; lx++)
                    if (map[lx,ly] == '@')
                        ctr++;
            return ctr - 1;
        }
    }
}

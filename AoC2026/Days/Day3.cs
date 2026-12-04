using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;
using AoC.Common.Abstractions;

namespace AoC2026.Days;

[DayNum(3)]
file class Day3: IDay
{
    public IAocContext Setup(IAocContext ctx)
        => ctx
            .Solvers
                .Part1(Part1, t => t.GetMap())
                .Part2(Part2, t => t.GetMap())
            // output 1
            .TestRaw("Raw1.1", "#...#\n.....\n.....\n.....\n#...#", true)
            .TestRaw("Raw1.1.2", ".#..#\n.....\n.....\n.#..#\n.....", true)
            .TestRaw("Raw1.1.3", ".....\n.....\n.##..\n.##..\n.....", true)
            .TestRaw("Raw1.1.4", "#.###\n.##.#\n##.##\n.#.#.\n.##.#", true)
            .TestRaw("Raw1.2.1", ".#...\n....#\n.....\n#....\n...#.", true).Skip(1).Skip(2)
            .TestRaw("Raw1.2.2", "..#..\n.....\n#...#\n.....\n..#..", true).Skip(1)
            .TestRaw("Raw1.2.3", "....#..\n.......\n#......\n.......\n......#\n.......\n..#....", true).Skip(1)
            // output 2
            .TestRaw("Raw2.1.1", "#..#\n.##.\n.##.\n#..#", true)
            .TestRaw("Raw2.1.2", "#...#\n.....\n..#.#\n.....\n#.#.#", true)
            .TestRaw("Raw2.1.3", "#...#..\n.......\n..#...#\n.......\n#...#..\n.......\n..#...#", true)
            .TestRaw("Raw5.1", "#.#.#\n.....\n#.#.#\n.....\n#.#.#", true)
            .TestRaw("Raw6.2.1", "#..#..#\n.......\n.......\n#..#..#\n.......\n.......\n#..#..#", true).Skip(1)
            .TestRaw("Raw6.2.2", "..#....\n....#..\n.#....#\n...#...\n#....#.\n..#....\n....#..", true).Skip(1)
            .TestRaw("Raw30.1", "#####\n#####\n#####\n#####\n#####", true)
            .Input("input");
    
    private string Part1(IMap<char> map)
    {
        var rects = 0;
        for(var y=0; y<map.Height; y++)
        for(var x=0; x<map.Width; x++)
            if (map[x, y] == '#')
                rects += IsRect(x, y, map).Count();
        return rects.ToString();
    }
    
    private string Part2(IMap<char> map)
    {
        var rects = 0;
        for(var y=0; y<map.Height; y++)
        for(var x=0; x<map.Width; x++)
            if (map[x, y] == '#')
                rects += IsRotRect(x, y, map).Count();
        return rects.ToString();
    }
    
    private static IEnumerable<bool> IsRect(long sx, long sy, IMap<char> map)
    {
        for (var x = sx + 1; x < map.Width; x++)
        {
            if(map[x, sy] == '#')
            {
                var len = x-sx;
                if (sy+len < map.Height && map[x, sy+len]== '#' && map[sx, sy+len] == '#')
                    yield return true;
            }
        }
    }
    private static IEnumerable<bool> IsRotRect(long sx, long sy, IMap<char> map)
    {
        for (var y = sy; y < map.Height; y++)
        for (var x = sx + 1; x < map.Width; x++)
        {
            if(map[x, y] == '#')
            {
                var dx = x-sx;
                var dy = y-sy;
                if (x-dy < 0 || sx-dy < 0 || y+dx >= map.Height || sy+dx >= map.Height)
                    continue;
                if(map[x-dy, y+dx] == '#' && map[sx-dy, sy+dx] == '#')
                    yield return true;
            }
        }
    }
}
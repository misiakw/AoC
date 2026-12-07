using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(6)]
file class Day6: IDay
{
    public IAocContext Setup(IAocContext ctx) => ctx
        .Solvers
            .Callback(1, Part1, ParseInput)
            //.Callback(2, Part2, ParseInput)
        .TestRaw("example", $"7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3")
        .Input("input");
    private IDictionary<long, IList<long>> ParseInput(TestState t)
    {
        var result = new Dictionary<long, IList<long>>();
        foreach (var line in t.GetLines().Select(l=>l.Split('-', StringSplitOptions.RemoveEmptyEntries)))
        {
            var start = long.Parse(line[0]);
            var ends = line[1].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
            if (!result.ContainsKey(start))
                result[start] = ends;
            else
                result[start] = result[start].Concat(ends).Distinct().ToList();

            foreach (var end in ends)
            {
                if (!result.ContainsKey(end))
                    result[end] = new List<long>() { start };
                else if(!result[end].Contains(start))
                    result[end].Add(start);
            }
        }
        return result;
    }
    
    private string Part1(IDictionary<long, IList<long>> graph)
    {
        var corners = graph.Where(kv => kv.Value.Count == 2).ToDictionary();
        var sideNodes = graph.Where(kv => kv.Value.Count <= 3).ToDictionary();

        var edges = new List<long>[4] { new List<long>(), new List<long>(), new List<long>(), new List<long>() };
        var edgeNum = 1;
        var curr = corners.First().Key;
        var prev = -1l;

        while (edgeNum <= 4)
        {
            do
            {
                edges[edgeNum - 1].Add(curr);
                var next = sideNodes[curr].First(n => n != prev && sideNodes.ContainsKey(n));
                prev = curr;
                curr = next;
            }while(sideNodes[curr].Count > 2);
            edges[edgeNum - 1].Add(curr);
            edgeNum++;
        }

        var midPos = sideNodes.Count / 8 ;

        var paths = new Dictionary<long, long>();
        var start = edges[0][midPos];
        var end = edges[2][midPos];
        
        var (_, pathStr) = shortestPath(start, end, 0, graph, paths, long.MaxValue);
        
        var path = pathStr.Split('>', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToList();
        var mid = path[((path.Count-1)/2)];

        return mid.ToString();
    }
    
    private (long, string) shortestPath(long curr, long dest, long currLen, IDictionary<long, IList<long>> graph, IDictionary<long, long> visited, long currShortest)
    {
        if(currLen >= currShortest)
            return (long.MaxValue, string.Empty);
        if (visited.ContainsKey(curr) && visited[curr] <= currLen)
            return (long.MaxValue, string.Empty);
        
        if(!visited.ContainsKey(curr))
            visited[curr] = currLen;
        else
            visited[curr] = Math.Min(visited[curr], currLen);
        
        if(curr == dest)
            return (currLen, curr.ToString());

        var path = string.Empty;
        foreach (var neighbor in graph[curr])
        {
            var (l, s) = shortestPath(neighbor, dest, currLen + 1, graph, visited, currShortest);
            if (l < currShortest)
            {
                currShortest = l;
                path = s;
            }
        }
        return (currShortest, curr+">"+path);
    }
    
    private string Part2(IDictionary<long, IList<long>> graph)
    {
        throw new NotImplementedException();
    }
}
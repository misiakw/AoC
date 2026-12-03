using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2024.Days
{
    [DayNum(1)]
    internal class Day1 : IDay
    {

        public void RunAoC()
        {
            this.Setup()
                .Callback(1, l => Part1(l).Result, t => t.GetLinesAsync())
                .Callback(2, _ => Part2().Result)
                .Test("example", "Inputs/Day1/example1.txt")
                    .Part(1)//.Correct(11)
                    .Part(2)//.Correct(31)
                .Test("input", "Inputs/Day1/output.txt")
                    .Part(1)//.Correct(1873376)
                    .Part(2)//.Correct(18997088)
                .Run();
        }

        private List<int> left = new List<int>();
        private List<int> right = new List<int>();

        private async Task ReadLists(IAsyncEnumerable<string> lines){
            await foreach(var line in lines){
                var parts = line.Trim().Split("   ").Take(2).Select(int.Parse).ToArray();
                left.Add(parts[0]);
                right.Add(parts[1]);
            }

            left.Sort();
            right.Sort();

        }

        public async Task<string> Part1(IAsyncEnumerable<string> lines){
           await ReadLists(lines);

            var dif = 0;
            for(var i=0; i<left.Count; i++){
                dif += Math.Abs(left[i]-right[i]);
            }

            return dif.ToString();
        }

        public async Task<string> Part2(){
            var sum = 0;
            foreach(var l in left)
                sum += l * right.Count(r => r == l);
            return sum.ToString();
        }
    }
}

using System.Diagnostics;
using AoC.Base.Abstraction;
using AoC.Base.Clients;
using AoC.Base.Dto;
using AoC.Base.Runtime.RuntimeExtensions;
using AoC.Base.States;

namespace AoC.Base
{
    public static class AocRuntime
    {
        private static ApiClient apiClient = new(ApiConfig.Load());

        public static void Run(this IAocContext ctx)
        {
            var state = ctx.State;
            state.context = null;
            state.Save(); //persist config`

            Console.WriteLine($"Running Day {state.DayNum} with {state.Tests.Count()} tests\n-------------------------------");
            var watch = new Stopwatch();
            var tab = new PrintTable(new List<string>() { "name", "Part 1", "duration", "Part 2", "duration" });
            
            foreach (var test in state.Tests)
            {
                var row = tab.Row(test.debug ? ConsoleColor.Magenta : ConsoleColor.Gray).Cell(test.name);
                if (!test.run)
                {
                    row.Cell("").Cell("").Cell("").Cell("");
                    continue;
                }
                IDay day = ctx.SetupFunc.Invoke(test);
                for(byte partNum=1; partNum<= 2; partNum++)
                {
                    if ((ctx.Solvers[partNum] == null || !ctx.Solvers[partNum].Run) //skip callback
                        || (test.result[partNum-1] != null && !test.result[partNum-1].run)) //skipped test execution
                    {
                        row.Cell("").Cell("");
                        continue;
                    }

                    string output = string.Empty;
                    long[] timings = new long[test.result[partNum-1]?.repeats ?? 1];

                    for (var i = 0; i < timings.Length; i++)
                    {
                        watch.Start();
                        var task = ctx.Solvers[partNum].Solve(test);
                        task.Wait();
                        output = task.Result;
                        watch.Stop();
                        timings[i] = watch.ElapsedTicks;

                        if (task.IsFaulted)
                            throw task.Exception;
                    }

                    var timespan = new TimeSpan(timings.Sum()/timings.Length);

                    var testResult = test.result[partNum-1] != null
                        ? test.result[partNum-1]
                        : new TestResult() { test = test, isDirty = true };
                    if (test.debug)
                    {
                        //Console.WriteLine($"file '{test.name}' Part{(t + 1)} result: {output}");
                        row.Cell(output).Cell(timespan.ToString());
                    }
                    else
                    {
                        var correct = testResult.ProcessResult(output, $"file '{test.name}' Part{(partNum + 1)}");
                        if (correct.HasValue && testResult.isDirty)
                            test.result[partNum-1] = testResult;
                        if (state.isDirty)
                            state.Save();
                        row.Cell(output, correct.HasValue ? correct.Value ? ConsoleColor.Green : ConsoleColor.Red : ConsoleColor.White)
                        .Cell(timings.Length > 1 ? $"avg {watch}": watch.ToString());
                    }
                }
            }
            tab.PrintConsole();
        }

       
        /*public static DayState Part(this DayState state, byte part)
        {
            EnsureProperTaskPart(part);
            var selectedTest = state.context as TestState;
            if (selectedTest == null) throw new InvalidDataException("Test not selected");
            state.context = selectedTest.result[part - 1];
            selectedTest.result[part - 1].run = true;
            return state;
        }*/
        
        /*public static DayState Correct(this DayState state, string result)
        {
            var selectedResult = state.context as TestResult;
            if(selectedResult == null) throw new InvalidDataException("Result not selected");
            if (selectedResult.correct != result && result != null)
            {
                selectedResult.correct = result;
                selectedResult.incorrect.Clear();
            }
            return state;
        }*/

        /*public static DayState Correct(this DayState state, long result)
            => state.Correct(result.ToString());*/
            

        /*public static DayState Performance(this DayState state, int repeats = 5)
        {
            if (state.context is TestResult result) result.repeats = repeats;
            else throw new InvalidDataException("Invalid Performance Context");
            return state;
        }*/
        
        /*public static DayState Drop(this DayState state)
        {

            if (state.context is TestResult result)
            {
                state.context = result.test;
                for (var i = 0; i < 2; i++)
                    if (result.test.result[i] == result) result.test.result[i] = null;
            }
            else if (state.context is TestState test)
            {
                state.context = null;
                state.dto.tests.Remove(test);
            }
            else throw new InvalidDataException("Invalid Drop Context");
            return state;
        }*/
        

        private static bool? ProcessResult(this TestResult dto, string result, string label)
        {
            if (dto == null || result == null)
                return null;
            if (dto?.correct != null)
                return dto.correct == result;
            if (dto.incorrect != null && dto.incorrect.Contains(result.ToString()))
                return false;

            Console.WriteLine($"{label} result: {result}");
            var correct = readYesNo();

            if (!correct.HasValue) //skip
                return null;


            dto.isDirty = true;
            if (correct.Value)
            {
                dto.correct = result;
                dto.incorrect.Clear();
            }
            else
                dto.incorrect.Add(result.ToString());
            return correct.Value;
        }


        private static bool? readYesNo()
        {
            char choice;
            do
            {
                Console.Write("\rIs output correct (y/n/s):  "); //double to owerwrite previous insert
                Console.Write("\rIs output correct (y/n/s): ");
                choice = Console.ReadKey().KeyChar;
                choice = choice switch
                {
                    'S' => 's',
                    'Y' => 'y',
                    'N' => 'n',
                    _ => choice
                };
            } while (choice != 'y' && choice != 'n' && choice != 's');
            Console.WriteLine();
            return choice == 's' ? null : choice == 'y';
        }
        internal static string PathToRelativeToSolution(this string path)
        {
            var dir = Path.GetDirectoryName(path);

            while (!File.Exists(Path.Combine(dir, "Program.cs")))
            {
                dir = Directory.GetParent(dir).FullName;
            }

            return Path.Combine(dir, path);
        }
    }
}

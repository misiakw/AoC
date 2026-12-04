using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal class PartSolver<TInput>(IInternalAocContext ctx, ISolvers solvers) : BaseContextWrapper(ctx), IPartSolver
{
    public bool NeedSetup { get; set; } = false;
    public bool Run { get => Enabled && InputParser != null && ResultCallback != null; }
    public bool Enabled { private get; set; }
    internal Func<TestState, TInput> InputParser;
    internal Func<TInput, string> ResultCallback;
    
    public Task<string> Solve(TestState test)
    {
        var task = Task.Run(() => ResultCallback(InputParser(test)));
        return task;
    }

    public IPartSolver Callback<TInput1>(byte part, Func<TInput1, string> resultCallback, Func<TestState, TInput1> inputParser, bool needSetup = false)
        => part switch
        {
            1 => solvers.Part1(resultCallback, inputParser, needSetup),
            2 => solvers.Part2(resultCallback, inputParser, needSetup),
            _ => throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2")
        };

    public IPartSolver Part1<TInput1>(Func<TInput1, string> resultCallback, Func<TestState, TInput1> inputParser, bool needSetup = false)
        => solvers.Part1(resultCallback, inputParser, needSetup);

    public IPartSolver Part2<TInput1>(Func<TInput1, string> resultCallback, Func<TestState, TInput1> inputParser, bool needSetup = false)
        => solvers.Part2(resultCallback, inputParser, needSetup);
}
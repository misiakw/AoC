using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal class Solvers(IInternalAocContext ctx) : IInternalSolvers
{
    public IPartSolver Part1Solver { get; private set; }
    public IPartSolver Part2Solver { get; private set; }

    public IPartSolver Callback<TInput>(byte part, Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser, bool needSetup = false)
    {
        var solver = new PartSolver<TInput>(ctx, this)
        {
            Enabled = true,
            InputParser = inputParser,
            ResultCallback = resultCallback
        };
        this[part] = solver;
        return solver;
    }

    public IPartSolver Part1<TInput>(Func<TInput, string> resultCallback, Func<TestState, TInput> inputParser,
        bool needSetup = false)
        => Callback(1, resultCallback, inputParser, needSetup);

    public IPartSolver Part2<TInput>(Func<TInput, string> resultCallback, Func<TestState, TInput> inputParser,
        bool needSetup = false)
        => Callback(2, resultCallback, inputParser, needSetup);

    public IPartSolver this[byte part]
    {
        get => part switch
        {
            1 => Part1Solver,
            2 => Part2Solver,
            _ => throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2")
        };
        set
        {
            _ = part switch
            {
                1 => Part1Solver = value,
                2 => Part2Solver = value,
                _ => throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2")
            };
        }
    }
}
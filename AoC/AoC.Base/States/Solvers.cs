using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal class Solvers(IAocContext ctx) : ISolvers
{
    public IPartSolver Part1 { get; private set; }
    public IPartSolver Part2 { get; private set; }

    public IAocContext Callback<TInput>(byte part, Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser, bool needSetup = false)
    {
        this[part] = new PartSolver<TInput>(ctx)
        {
            Enabled = true,
            inputParser = inputParser,
            resultCallback = resultCallback
        };

        return ctx;
    }

    public IPartSolver this[byte part]
    {
        get => part switch
        {
            1 => Part1,
            2 => Part2,
            _ => throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2")
        };
        set
        {
            _ = part switch
            {
                1 => Part1 = value,
                2 => Part2 = value,
                _ => throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2")
            };
        }
    }
}
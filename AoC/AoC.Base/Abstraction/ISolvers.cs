namespace AoC.Base.Abstraction;

public interface ISolvers
{
    internal IPartSolver Part1 { get; }
    internal IPartSolver Part2 { get; }
    internal IPartSolver this[byte part] { get; }

    public IAocContext Callback<TInput>(byte part,
        Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser,
        bool needSetup = false);
}

namespace AoC.Base.Abstraction;

public interface ISolvers
{
    [Obsolete("Use Part1 and Part2 methods")]
    public IPartSolver Callback<TInput>(byte part,
        Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser,
        bool needSetup = false);
    
    public IPartSolver Part1<TInput>(Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser,
        bool needSetup = false);
    public IPartSolver Part2<TInput>(Func<TInput, string> resultCallback,
        Func<TestState, TInput> inputParser,
        bool needSetup = false);
}

internal interface IInternalSolvers : ISolvers
{ 
    internal IPartSolver Part1Solver { get; }
    internal IPartSolver Part2Solver { get; }
    internal IPartSolver this[byte part] { get; }
}

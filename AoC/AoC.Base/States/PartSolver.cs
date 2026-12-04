using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal class PartSolver<TInput>(IAocContext ctx) : BaseContextWrapper(ctx), IPartSolver
{
    public bool NeedSetup { get; set; } = false;
    public bool Run { get => Enabled && inputParser != null && resultCallback != null; }
    public bool Enabled { private get; set; }
    internal Func<TestState, TInput> inputParser;
    internal Func<TInput, string> resultCallback;
    
    public Task<string> Solve(TestState test)
    {
        var task = Task.Run(() => resultCallback(inputParser(test)));
        return task;
    }
}
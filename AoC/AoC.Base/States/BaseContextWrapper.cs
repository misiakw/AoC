using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal abstract class BaseContextWrapper(IInternalAocContext ctx): IAocContext
{
    public DayState State => ctx.State;

    public object context
    {
        get => ctx.State.context;
        set => ctx.State.context = value;
    }
    public ISolvers Solvers => ctx.Solvers;
    public Func<TestState, IDay> SetupFunc => ctx.SetupFunc;
}
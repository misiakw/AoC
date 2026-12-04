using AoC.Base.Abstraction;

namespace AoC.Base.States;

internal class AocContext : IAocContext, IInternalAocContext
{
    public DayState State { get; }

    public object context
    {
        get => State.context;
        set => State.context = value;
    }

    public IInternalSolvers Solvers { get; }
    ISolvers IAocContext.Solvers => Solvers;
    public Func<TestState, IDay> SetupFunc { get; init; }

    public AocContext(DayState state, Func<TestState, IDay> setupFunc)
    {
        Solvers = new Solvers(this);
        State = state;
        SetupFunc = setupFunc;
    }
}
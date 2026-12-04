using AoC.Base.States;

namespace AoC.Base.Abstraction;

public interface IAocContext
{
    public ISolvers Solvers { get; }
    
    //ToDo: remove from this part
    internal object context { get; set; }
    //ToDo: remove from this part
    internal DayState State { get; }
}

internal interface IInternalAocContext : IAocContext
{
    public new IInternalSolvers Solvers { get; } 
    internal Func<TestState, IDay> SetupFunc { get; }
}
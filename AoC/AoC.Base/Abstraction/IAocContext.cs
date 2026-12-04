using AoC.Base.States;

namespace AoC.Base.Abstraction;

public interface IAocContext
{
    
    /* ------ Internal side ------ */
    [Obsolete("Use separate properties")]
    internal DayState State { get; }
    
    internal object context { get; set; }
    
    internal ISolvers Solvers { get; }
    internal Func<TestState, IDay> SetupFunc { get; }
}
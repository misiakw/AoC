namespace AoC.Base.Abstraction;

public interface IPartSolver: IAocContext, ISolvers
{
    internal bool Run { get; }
    public bool NeedSetup { get; set; }
    internal Task<string> Solve(TestState test);
}
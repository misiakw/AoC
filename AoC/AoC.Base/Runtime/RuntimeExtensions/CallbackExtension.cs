using AoC.Base.Abstraction;

namespace AoC.Base.Runtime.RuntimeExtensions
{
    public static class CallbackExtension
    {
        /*public static IAocContext Callback<TInput>(this IAocContext ctx,
            byte part,
            Func<TInput, string> resultCallback,
            Func<TestState, TInput> inputParser,
            bool needSetup = false)
                => ctx.Solvers.Callback(part, resultCallback, inputParser, needSetup);

        public static IAocContext Callback(this IAocContext ctx, byte part, Func<string> resultCallback, bool needSetup = false)
            => ctx.Callback<object>(part, _ => resultCallback(), _ => null, needSetup);
        
        public static IAocContext Callback(this IAocContext ctx, byte part, Func<TestState, string> resultCallback, bool needSetup = false)
            => ctx.Callback(part, resultCallback, t => t, needSetup);*/
    }
}
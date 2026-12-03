using System;
using System.IO;
using System.Threading.Tasks;
using AoC.Base.States;

namespace AoC.Base.Runtime.RuntimeExtensions
{
    public static class CallbackExtension
    {
        public static DayState Callback<TInput>(this DayState state,
            byte part,
            Func<TInput, string> resultCallback,
            Func<TestState, TInput> inputParser,
            bool needSetup = false)
        {
            if (part != 1 && part != 2)
                throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2");
            
            state.callback[part - 1] = new Callback()
            {
                callback = (_, test) =>
                {
                    var t = new Task<string>(() => resultCallback(inputParser(test)));
                    t.Start();
                    return t;
                },
                needSetup = needSetup
            };
            
            state.context = state.callback[part - 1];
            return state;
        }
        
        public static DayState Callback(this DayState state, byte part, Func<string> resultCallback, bool needSetup = false)
            => state.Callback<object>(part, _ => resultCallback(), _ => null, needSetup);
        
        public static DayState Callback(this DayState state, byte part, Func<TestState, string> resultCallback, bool needSetup = false)
            => state.Callback(part, resultCallback, t => t, needSetup);
    }
}
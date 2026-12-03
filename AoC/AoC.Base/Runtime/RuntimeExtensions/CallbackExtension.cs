using System;
using System.IO;
using System.Threading.Tasks;
using AoC.Base.Abstraction;
using AoC.Base.States;

namespace AoC.Base.Runtime.RuntimeExtensions
{
    public static class CallbackExtension
    {
        private static DayState<TDay> Callback<TDay>(this DayState<TDay> state, byte part, Func<TDay, TestState, Task<string>> callback, bool needSetup = false) where TDay: IDay
        {
            if (part != 1 && part != 2)
                throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2");
            state.callback[part - 1] = new Callback<TDay>()
            {
                callback = callback,
                needSetup = needSetup
            };

            state.context = state.callback[part - 1];
            return state;
        }
        [Obsolete("Use .Callback(part, resultCallback, inputParser)")]
        public static DayState<TDay> Callback<TDay>(this DayState<TDay> state, byte part, Func<TDay, TestState, string> callback, bool needSetup = false) where TDay: IDay
            => state.Callback(part, (x, test) => {
                var t = new Task<string>(() => callback(x, test));
                t.Start();
                return t; 
            }, needSetup);
    
    
        public static DayState<TDay> Callback<TDay, TInput>(this DayState<TDay> state, 
            byte part, 
            Func<TInput, string> resultCallback, 
            Func<TestState, TInput> inputParser, 
            bool needSetup = false) where TDay: IDay
                => state.Callback(part, (_, test) =>
                {
                    var t = new Task<string>(() => resultCallback(inputParser(test)));
                    t.Start();
                    return t;
                }, needSetup);

        /*public static CallbackContext<TDay, TInput> CallbackInput<TDay, TInput>(this DayState<TDay> state,
            Func<TestState, TInput> inputParser)
            => new (inputParser, state);
        
        public static CallbackContext<TDay, TInput> Callback<TDay, TInput>(this CallbackContext<TDay, TInput> context,
            byte part, Func<TInput, string> resultCallback, bool needSetup = false)
        {
            context.State.Callback(part, resultCallback, context.InputParser, needSetup);
            return context;
        }*/
    
    
    }
}
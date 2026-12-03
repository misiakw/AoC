using System;
using System.Threading.Tasks;
using AoC.Base.Abstraction;

namespace AoC.Base.States;

public class Callback
{
    internal bool needSetup = false;
    internal bool run = true;
}    
internal class Callback<TDay>: Callback where TDay: IDay
{
    internal Func<TDay, TestState, Task<string>> callback;
}
internal class Callback<TDay, TInput>: Callback<TDay> where TDay: IDay
{
    internal Func<TestState, TInput> InputParser = null;
    internal Func<TInput, string> ResultCallback = null;
    internal new Func<TDay, TestState, Task<string>> callback => (_, test) =>
    {
        var t = new Task<string>(() => ResultCallback(InputParser(test)));
        t.Start();
        return t;
    };
}
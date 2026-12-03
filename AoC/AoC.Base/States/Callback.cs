using System;
using System.Threading.Tasks;
using AoC.Base.Abstraction;

namespace AoC.Base.States;

public class Callback
{
    internal bool needSetup = false;
    internal bool run = true;
    internal Func<IDay, TestState, Task<string>> callback;
}

using AoC.Base.Abstraction;
using AoC.Base.States;

namespace AoC.Base.Runtime.RuntimeExtensions;

public static class ManagementExtension
{
    public static IAocContext Skip(this IAocContext ctx, byte part)
    {
        EnsureProperTaskPart(part);
        var selectedTest = ctx.context as TestState;
        if (ctx.context is TestResult result) selectedTest = result.test;

        if (selectedTest?.result[part-1] != null) selectedTest.result[part-1].run = false;
        else if (selectedTest != null)
            selectedTest.result[part - 1] = new TestResult() { isDirty = false, run = false };
        else throw new InvalidDataException("Invalid Skip Context");

        return ctx;
    }
    public static IAocContext Skip(this IAocContext ctx)
    {
        if (ctx.context is TestResult result) result.run = false;
        else if (ctx.context is TestState test) test.run = false;
        else if(ctx.context is Callback callback) callback.run = false;
        else throw new InvalidDataException("Invalid Skip Context");
        return ctx;
    }
    private static void EnsureProperTaskPart(byte part)
    {
        if (part != 1 && part != 2)
            throw new InvalidDataException($"could not process part {part} - valid values are 1 or 2");
    }
}
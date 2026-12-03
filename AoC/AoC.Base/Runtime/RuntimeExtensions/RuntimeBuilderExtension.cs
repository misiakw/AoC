using System;
using System.IO;
using System.Reflection;
using AoC.Base.Abstraction;
using AoC.Base.States;

namespace AoC.Base.Runtime.RuntimeExtensions;

public static class RuntimeBuilderExtension
{
    internal static DayState<TDay> InitDayState<TDay>(int dayNum, Func<TestState, TDay> setupFunc) where TDay : IDay
    {
        var filename = Path.Combine("data", $"day{dayNum}.json").PathToRelativeToSolution()!;
        DayState<TDay> result = EnsureFileExist(filename)
            ? DayState<TDay>.Load(filename)
            :  new DayState<TDay>(filename);
        
        result.setupFunc = setupFunc;
        result.DayNum = dayNum;
        return result;
    }
    
    public static DayState<TDay> Setup<TDay>(this TDay day, Func<TestState, TDay> setupFunc) where TDay : IDay
    {
        var dayType = day.GetType();
        var dayNum = (dayType.GetCustomAttribute<DayNumAttribute>())?.DayNum ?? int.Parse(dayType.Name.Substring(3));
        
        
        return InitDayState(dayNum, setupFunc);
    }

    public static DayState<TDay> Setup<TDay>(this TDay day) where TDay : IDay, new()
        => day.Setup(t => new TDay());
    
    private static bool EnsureFileExist(string path)
    {
        if (!File.Exists(path))
        {
            if (!Directory.Exists(Path.GetDirectoryName(path)))
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.Create(path).Close();
            return false;
        }
        return true;
    }
    private static string PathToRelativeToSolution(this string path)
    {
        var dir = Path.GetDirectoryName(path);

        while (!File.Exists(Path.Combine(dir, "Program.cs")))
        {
            dir = Directory.GetParent(dir).FullName;
        }

        return Path.Combine(dir, path);
    }
    
}
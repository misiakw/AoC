using System;
using System.IO;
using System.Reflection;
using AoC.Base.Abstraction;
using AoC.Base.States;

namespace AoC.Base.Runtime.RuntimeExtensions;

public static class RuntimeBuilderExtension
{
    internal static DayState InitDayState(int dayNum, Func<TestState, IDay> setupFunc)
    {
        var filename = Path.Combine("data", $"day{dayNum}.json").PathToRelativeToSolution()!;
        DayState result = EnsureFileExist(filename)
            ? DayState.Load(filename)
            :  new DayState(filename);
        
        result.setupFunc = setupFunc;
        result.DayNum = dayNum;
        return result;
    }
    
    public static DayState Setup(this IDay day, Func<TestState, IDay>? setupFunc = null) 
    {
        var dayType = day.GetType();
        var dayNum = (dayType.GetCustomAttribute<DayNumAttribute>())?.DayNum ?? int.Parse(dayType.Name.Substring(3));
        
        return InitDayState(dayNum, setupFunc ?? (t => Activator.CreateInstance(dayType) as IDay));
    }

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
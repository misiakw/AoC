using AoC.Base;
using AoC.Base.Abstraction;
using AoC.Base.Runtime;
using AoC.Base.Runtime.RuntimeExtensions;

namespace AoC2026.Days;

[DayNum(4)]
file class Day4: IDay
{
    public IAocContext Setup(IAocContext ctx)
        => ctx
            .Solvers
                .Part1(Part1, t => t.GetLines())
                .Part2(Part2, Part2InputParser)
            .Test("example", $"Inputs/Day4/example.txt").Skip(2)
            .Test("example2", $"Inputs/Day4/example2.txt").Skip(1)
            .Input("input");

    private string Part1(IEnumerable<string> lines)
    {
        var ctr = 0;
        foreach (var barcode in lines)
        {
            for(var l=1; l <= barcode.Length; l++)
            {
                if (TryProg(barcode, l))
                {
                    ctr += l;
                    break;
                }
            }
        }
        return ctr.ToString();
    }
    
    private string Part2(string barcode)
    {
        for(var l=1; l <= barcode.Length; l++)
        {
            if (TryProg(barcode, l))
                return l.ToString();
        }
        return string.Empty;
    }

    private string Part2InputParser(TestState state)
    => string.Join("", state.GetLines().Select(l => l.TrimEnd()));
    
    private char[] GetUsedColors(string barcode)
        => barcode.Replace("?", "").ToCharArray().Distinct().ToArray();

    private bool TryProg(string barcode, int progLen)
    {
        var prog = new string('?', progLen).ToCharArray();
        for (var i = 0; i < barcode.Length; i++)
        {
            var barcodeChar = barcode[i];
            if (barcodeChar == '?')
                continue;
            var progChar = prog[i % progLen];
            if (progChar == '?')
                prog[i % progLen] = barcodeChar;
            else if (progChar != barcodeChar)
                return false;
        }

        return true;
    }
    
    
    
    
    /*private string GetInstructions(string barcode)
    {
        var colors = GetUsedColors(barcode);
        if (colors.Length < 2)
        {
            return colors.Length == 0 ? "v" : colors[0].ToString();
        }

        for (var i = 2; i < barcode.Length; i++)
        {
            var pattern = new char[i];
            for(var x=0; x < i; x++)
                pattern[x] = '?';
            
            for(var x=0; x<barcode.Length; x++)
            {
                if (barcode[x] == '?')
                    continue;
                var patternIndex = x % i;
                if (pattern[patternIndex] == '?')
                    pattern[patternIndex] = barcode[x];
                else if (pattern[patternIndex] != barcode[x])
                    break;
            }

            if (isMatch(barcode, new string(pattern)))
                return new string(pattern);
        }
        return string.Empty;
    }

    private bool isMatch(string barcode, string pattern)
    {
        var output = pattern;
        while(output.Length < barcode.Length)
            output += pattern;
        var outArr = output.Substring(0, barcode.Length).ToCharArray();
        for(var i=0; i<barcode.Length; i++)
        {
            if (barcode[i] == '?')
                continue;
            if(outArr[i] == '?')
                outArr[i] = barcode[i];
            if (barcode[i] != outArr[i])
                return false;
        }
        //if(barcode.Equals(new string(outArr)))
            Console.WriteLine($"{pattern}\n{new string(outArr)}\n-------{barcode.Equals(new string(outArr))}-------");
        return barcode.Equals(new string(outArr));
    }
    
    private void print(string barcode, string pattern)
    {
        var output = pattern;
        while(output.Length < barcode.Length)
            output += pattern;
        Console.WriteLine($"pattern {pattern}");
        Console.WriteLine($"barcode {barcode}");
        Console.WriteLine($"output  {output.Substring(0, barcode.Length)}");
        Console.WriteLine("------------------------------------------------");
    }*/
}
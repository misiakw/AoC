using System;
using AoC.Common.Abstractions;
using AoC.Common.Maps;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace AoC.Base
{
    public static class InputExtensions
    {
        private static StreamReader GetStreamReader(this TestState test)
            => (test.testData.type) switch
            {
                TestDataType.File => File.OpenText(test.testData.data.PathToRelativeToSolution()),
                TestDataType.String => new StreamReader(
                    new MemoryStream(System.Text.Encoding.UTF8.GetBytes(test.testData.data))),
                _ => throw new NotImplementedException($"TestData type {test.testData.type} not implemented.")
            };
        
        public async static IAsyncEnumerable<string> GetLinesAsync(this TestState test)
        {
            using StreamReader sr = test.GetStreamReader();
            while (!sr.EndOfStream)
                yield return await sr.ReadLineAsync();
        }
        
        public static string GetLine(this TestState test)
            => test.GetLinesAsync().ToEnumerable().First();
        
        public static IEnumerable<string> GetLines(this TestState test)
            => test.GetLinesAsync().ToEnumerable();

        public static IEnumerable<T> GetLines<T>(this TestState test, Func<string, T> converter = null)
        {
            if(converter != null)
                return test.GetLinesAsync().Select(converter).ToEnumerable();
            
            var type = typeof(T);
            var method = type.GetMethod("Parse", 
                BindingFlags.Static | BindingFlags.Public, new[] { typeof(string), typeof(IFormatProvider) });
            
            if(method != null)
                return test.GetLinesAsync()
                    .Select(l => (T)method.Invoke(null, new object[] { l, null })).ToEnumerable();
            throw new InvalidOperationException($"Cannot convert lines to {type.Name}. Provide a converter function.");
        }
        
        public static IMap<char> GetMap(this TestState test, bool isInfinite = false)
        {
            var mapParams = new MapBuilderParams<char>() { IsInfinite = isInfinite };
            var lines = test.GetLines().ToArray();

            mapParams.Width = lines[0].Length;
            mapParams.Height = lines.Count();

            var map = MapBuilder<char>.GetEmpty(mapParams);
            for (var y = 0; y < mapParams.Height; y++)
                for (var x = 0; x < mapParams.Width; x++)
                    map[x, y] = lines[y][x];
            return map;
        }

        public async static Task<string> ReadLineAsync(this TestState test)
                => await test.GetLinesAsync().FirstAsync();
    }
}

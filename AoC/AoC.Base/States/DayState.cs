using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using AoC.Base.Abstraction;
using AoC.Base.Dto;

namespace AoC.Base.States;

public class DayState
    {
        internal string stateFile;
        internal bool isDirty => dto.tests.Any(t => t.isDirty);
        internal DayStateDto dto;
        internal object context = null;
        internal int DayNum { get; set; }
        
        public IList<TestState> DebugTests { get; } = new List<TestState>();
        public IEnumerable<TestState> Tests
        { get =>  DebugTests.Concat(dto.tests); }

        internal DayState(DayStateDto dto, string path)
        {
            this.dto = dto;
            stateFile = path;
        }
        internal DayState(string path)
        {
            stateFile = path;
            dto = new DayStateDto();
            Save();
        }

        internal void Save()
        {
            var contents = JsonSerializer.Serialize(this.dto, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllLines(stateFile, new List<string>() { contents });
            foreach (var test in dto.tests)
            {
                test.isDirtyInternal = false;
                foreach (var result in test.result.Where(r => r != null))
                    result.isDirty = false;
            }
        }
        
        protected static DayStateDto LoadDto(string path)
        {
            var contents = File.ReadAllText(path);
            return JsonSerializer.Deserialize<DayStateDto>(contents);
        }
    }
    public class DayState<T>: DayState where T: IDay
    {
        internal Callback<T>[] callback = new Callback<T>[2];
        internal Func<TestState, T> setupFunc = null;
        
        private DayState(DayStateDto dto, string path): base(dto, path) { }
        internal DayState(string path): base(path) { }
        internal static DayState<T> GetState(int dayNum)
        {
            var filename = Path.Combine("data", $"day{dayNum}.json");
            return File.Exists(filename)
                ? Load(filename)
                : new DayState<T>(filename);
        }
        internal static DayState<T> Load(string path)
            =>  new (LoadDto(path), path);
    }
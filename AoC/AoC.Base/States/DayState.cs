using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AoC.Base.Abstraction;
using AoC.Base.Dto;

namespace AoC.Base.States;

public class DayState
    {
        internal string stateFile { get; set; }
        internal bool isDirty => dto.tests.Any(t => t.isDirty);
        internal DayStateDto dto { get; set; }
        internal object context = null;
        internal int DayNum { get; set; }
        
        internal Callback[] callback { get; set; } = new Callback[2];

        internal Func<TestState, IDay> setupFunc { get; set; } = null;
        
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
        
        public static DayState Load(string path)
        {
            var contents = File.ReadAllText(path);
            return new (JsonSerializer.Deserialize<DayStateDto>(contents), path);
        }
    }
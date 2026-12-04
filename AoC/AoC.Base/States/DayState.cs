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
            ReorderInputTest(dto.tests);
            var contents = JsonSerializer.Serialize(this.dto, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllLines(stateFile, new List<string>() { contents });
            foreach (var test in dto.tests)
            {
                test.isDirtyInternal = false;
                foreach (var result in test.result.Where(r => r != null))
                    result.isDirty = false;
            }
        }

        private static void ReorderInputTest(IList<TestState> tests)
        {
            var input = tests.FirstOrDefault(t => t.name == "input");
            if (input != null)
            {
                tests.Remove(input);
                tests.Add(input);
            }
        }
        
        public static DayState Load(string path)
        {
            var contents = File.ReadAllText(path);
            var dto = JsonSerializer.Deserialize<DayStateDto>(contents);
            ReorderInputTest(dto.tests);
            
            return new DayState(dto, path);
        }
    }
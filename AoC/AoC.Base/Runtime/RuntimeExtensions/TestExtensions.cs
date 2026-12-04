using AoC.Base.Abstraction;
using AoC.Base.Clients;
using AoC.Base.Dto;

namespace AoC.Base.Runtime.RuntimeExtensions;

public static class TestExtensions
{
    private static ApiClient apiClient = new(ApiConfig.Load());
    
     private static TestState GetTest(IAocContext ctx, string name, bool debug = false)
        {
            if(name.Equals("input", StringComparison.InvariantCultureIgnoreCase) && debug)
                throw new InvalidDataException("Cannot debug input test");
                
            TestState selectedTest = !debug            
                ? ctx.State.dto.tests.FirstOrDefault(t => t.name == name)
                : ctx.State.DebugTests.FirstOrDefault(t => t.name == name);
            if (selectedTest == null)
            {
                selectedTest = new TestState()
                {
                    name = name,
                    debug = debug
                };
                (debug? ctx.State.DebugTests: ctx.State.dto.tests).Add(selectedTest);
            }
            else
                selectedTest.debug = debug;

            selectedTest.run = true;
            foreach(var result in selectedTest.result.Where(r => r != null))
                result.test = selectedTest;
            return selectedTest;
        }
        
        public static IAocContext Input(this IAocContext ctx, string name) 
        {
            var filePath = Path.Combine("Inputs", $"Day{ctx.State.DayNum}", $"input.txt");
            var existed = EnsureFileExist(filePath.PathToRelativeToSolution());
            var test = GetTest(ctx, name, false);

            if(!existed)
            {
                var data = apiClient.LoadInputForDay(ctx.State.DayNum);
                File.WriteAllText(filePath.PathToRelativeToSolution(), data);
            }
            
            test.testData = (TestDataType.File, filePath);
            ctx.State.context = test;
            return ctx;
        }
        
        public static IAocContext TestRaw(this IAocContext ctx, string name, string raw, bool debug = false)
        {
            if(name.Equals("input", StringComparison.InvariantCultureIgnoreCase))
                throw new InvalidDataException("Cannot use 'input' as raw test name, please use a different name");
            var test = GetTest(ctx, name, debug);
            test.testData = (TestDataType.String, raw);
            ctx.context = test;
            return ctx;
        }
        
        public static IAocContext Test(this IAocContext ctx, string name, string filePath, bool debug = false)
        {
            if(name.Equals("input", StringComparison.InvariantCultureIgnoreCase))
                throw new InvalidDataException("Cannot use 'input' as file test name, please use a different name");
            EnsureFileExist(filePath.PathToRelativeToSolution());
            var test = GetTest(ctx, name, debug);
            test.testData = (TestDataType.File, filePath);
            ctx.context = test;
            return ctx;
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
}
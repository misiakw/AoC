
using System.Linq;
using AoC.Base.Dto;

namespace AoC.Base
{

    
    public class TestState : TestStateDto
    {
        internal bool debug = false;
        internal bool run = false;
        internal bool isDirtyInternal = false;
        internal bool isDirty => isDirtyInternal || result.Any(r => r?.isDirty ?? false);
        public (TestDataType type, string data) testData = (TestDataType.Empty, string.Empty);

    }
    
    public class TestResult : TestResultDto
    {
        internal bool isDirty = false;
        internal int repeats = 1;
        internal bool run = true;
        internal TestState test {  get; set; }
    }

    public enum TestDataType
    {
        Empty,
        File,
        String
    }
}

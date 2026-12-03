using System.Collections.Generic;

namespace AoC.Base.Dto;

public class DayStateDto
{
    public IList<TestState> tests { get; set; } = new List<TestState>();
}

public class TestStateDto
{
    public string name { get; set; } = string.Empty;
    public TestResult[] result { get; set; } = new TestResult[2];
}

public class TestResultDto
{
    public string correct { get; set; } = null;
    public IList<string> incorrect { get; set; } = new List<string>();
}


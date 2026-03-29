using ScoreAggregator.Cli;

namespace ScoreAggregator.Tests;

public class UnitTest1
{
    [Fact]
    public void Summarize_ComputesAverageAndPassedCount()
    {
        var summary = ScoreCalculator.Summarize(new List<int> { 70, 85, 40 });

        Assert.Equal(65m, summary.Average);
        Assert.Equal(2, summary.PassedCount);
    }
}

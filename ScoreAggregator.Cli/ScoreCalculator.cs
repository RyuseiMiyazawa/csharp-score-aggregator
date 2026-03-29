namespace ScoreAggregator.Cli;

public sealed record ScoreSummary(decimal Average, int PassedCount);

public static class ScoreCalculator
{
    public static ScoreSummary Summarize(IReadOnlyList<int> scores)
    {
        if (scores.Count == 0)
        {
            throw new ArgumentException("scores must not be empty", nameof(scores));
        }

        return new ScoreSummary(
            Average: scores.Sum(score => (decimal)score) / scores.Count,
            PassedCount: scores.Count(score => score >= 60));
    }
}

using ScoreAggregator.Cli;

if (args.Length == 0)
{
    Console.WriteLine("usage: dotnet run --project ScoreAggregator.Cli -- 70 85 40");
    return;
}

var scores = args.Select(int.Parse).ToList();
var summary = ScoreCalculator.Summarize(scores);

Console.WriteLine($"average={summary.Average}");
Console.WriteLine($"passedCount={summary.PassedCount}");

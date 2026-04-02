public interface IRecommendationStrategy
{
    List<string> GetRecommendations(string username);
}

public class HistoryBased : IRecommendationStrategy
{
    public List<string> GetRecommendations(string username)
        => ["C# Advanced", "ASP.NET Core"];
}

public class PopularityBased : IRecommendationStrategy
{
    public List<string> GetRecommendations(string username)
        => ["React с нуля", "Docker"];
}

public class CategoryBased : IRecommendationStrategy
{
    public List<string> GetRecommendations(string username)
        => ["PostgreSQL", "MongoDB"];
}

public class RecommendationEngine(IRecommendationStrategy strategy)
{
    private IRecommendationStrategy _strategy = strategy;

    public void SetStrategy(IRecommendationStrategy strategy)
        => _strategy = strategy;

    public void ShowRecommendations(string username)
    {
        var results = _strategy.GetRecommendations(username);
        Console.WriteLine($"\nРекомендации для {username}:");
        results.ForEach(r => Console.WriteLine($"  - {r}"));
    }
}

# Strategy

Паттерн **Strategy** реализован для системы рекомендации курсов с возможностью переключения алгоритма во время выполнения.

## Структура

- **`IRecommendationStrategy`** — интерфейс с методом `GetRecommendations(string username)`
- **Три стратегии**:
  - `HistoryBased` — рекомендации на основе истории (C# Advanced, ASP.NET Core)
  - `PopularityBased` — популярные курсы (React с нуля, Docker)
  - `CategoryBased` — курсы по категории (PostgreSQL, MongoDB)
- **`RecommendationEngine`** — контекст, хранит текущую стратегию и выводит рекомендации через `ShowRecommendations()`

## Особенность реализации

Контекст (`RecommendationEngine`) принимает стратегию в конструкторе и допускает замену через `SetStrategy()` в любой момент без изменения кода клиента.

```csharp
var engine = new RecommendationEngine(new HistoryBased());
engine.ShowRecommendations("Alice");

engine.SetStrategy(new PopularityBased());
engine.ShowRecommendations("Alice");
```

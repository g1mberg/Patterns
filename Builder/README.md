# Builder

Паттерн **Builder** реализован через флюент-билдер для построения объекта курса.

## Структура

- **`BCourse`** — результирующий объект с полями: `Title`, `Category`, `Price`, `Level`, `Language`, `HasCertificate`
- **`CourseBuilder`** — билдер с цепочкой методов (`WithTitle`, `WithCategory`, `WithPrice`, `WithLevel`, `WithLanguage`, `WithCertificate`), каждый возвращает `this`

## Особенность реализации

`CourseBuilder` имеет оператор неявного преобразования в `BCourse`, что позволяет присвоить билдер напрямую переменной типа `BCourse` без явного вызова `Build()`.

```csharp
BCourse course = new CourseBuilder()
    .WithTitle("C# с нуля")
    .WithCategory("Backend")
    .WithPrice(99.99m)
    .WithLevel("beginner")
    .WithLanguage("ru")
    .WithCertificate();
```

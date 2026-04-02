# Observer

Паттерн **Observer** реализован через стандартный механизм событий C# (`event`).

## Структура

- **`ObserverCourse`** — субъект/издатель с событием `OnStudentEnrolled` типа `Action<string>` и методом `EnrollStudent(string studentName)`, который вызывает событие
- Подписчики добавляются через `+=` с лямбдами или делегатами

## Особенность реализации

Вместо интерфейса `IObserver` используется встроенный механизм делегатов C#. Несколько подписчиков (инструктор, email-сервис, лог) подключаются к одному событию и получают уведомление при каждой записи студента.

```csharp
var course = new ObserverCourse("C# для начинающих");
course.OnStudentEnrolled += msg => Console.WriteLine($"[Инструктор] {msg}");
course.OnStudentEnrolled += msg => Console.WriteLine($"[Email] {msg}");
course.EnrollStudent("Alice");
```

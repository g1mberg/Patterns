# Visitor

Паттерн **Visitor** реализован для выполнения различных операций над иерархией уроков курса без изменения их классов.

## Структура

- **`ILesson`** — интерфейс урока с методом `Accept(ILessonVisitor visitor)`
- **Три типа уроков**:
  - `VideoLesson` — видеоурок (Title, DurationMinutes)
  - `ArticleLesson` — статья (Title, ReadingMinutes)
  - `Quiz` — тест (Title, QuestionCount, MinutesPerQuestion = 2)
- **`Section`** — раздел, содержит список `ILesson`
- **`Course`** — курс, содержит разделы; метод `Accept` обходит все уроки всех разделов

## Посетители

- **`DurationCalculator`** — считает суммарное время курса:
  - Видео: `DurationMinutes`
  - Статья: `ReadingMinutes`
  - Тест: `QuestionCount × MinutesPerQuestion`
- **`ProgressCalculator`** — отслеживает прогресс по `HashSet` завершённых уроков, возвращает `"Completed/Total"`

## Особенность реализации

Структура курса не меняется при добавлении новых операций — достаточно создать нового посетителя, реализующего `ILessonVisitor`.

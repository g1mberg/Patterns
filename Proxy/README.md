# Proxy

Паттерн **Proxy** реализован как защитный прокси (Protection Proxy) для контроля доступа к видеоконтенту курса.

## Структура

- **`ICourseContent`** — интерфейс с методом `Watch(string videoTitle)`
- **`CourseContent`** — реальный объект, отображает ссылку на видео
- **`CourseContentProxy`** — прокси, принимает `userPlan` в конструкторе и проверяет права доступа перед делегированием к `CourseContent`

## Особенность реализации

Прокси получает тарифный план пользователя (`"free"` или другой) при создании. Если план `"free"` — доступ блокируется с сообщением. Иначе — создаётся экземпляр `CourseContent` и вызывается реальный метод.

```csharp
ICourseContent proxy = new CourseContentProxy("free");
proxy.Watch("Урок 1"); // Доступ заблокирован

ICourseContent paidProxy = new CourseContentProxy("premium");
paidProxy.Watch("Урок 1"); // Показывает ссылку на видео
```

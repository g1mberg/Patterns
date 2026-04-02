public class ObserverCourse
{
    public event Action<string> OnStudentEnrolled;

    public string Title { get; }
    public ObserverCourse(string title) => Title = title;

    public void EnrollStudent(string studentName)
    {
        Console.WriteLine($"\n[Course] {studentName} записался на '{Title}'");
        OnStudentEnrolled?.Invoke($"{studentName} записался на '{Title}'");
    }

}
//пример использования 

//var course = new Course("C# для начинающих");
// course.OnStudentEnrolled += msg => Console.WriteLine($"[Инструктор]  {msg}");
// course.OnStudentEnrolled += msg => Console.WriteLine($"[Email] ️  {msg}");
// course.OnStudentEnrolled += msg => Console.WriteLine($"[Лог]  {msg}");
//
// course.EnrollStudent("Alice");
//подписчиками(Observers) являются лямбда функции добавляемые через +=
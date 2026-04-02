public interface ICourseContent
{
    void Watch(string videoTitle);
}

public class CourseContent : ICourseContent
{
    public void Watch(string videoTitle)
        => Console.WriteLine("https://www.youtube.com/watch?v=dQw4w9WgXcQ");
}

public class CourseContentProxy(string userPlan) : ICourseContent
{
    private readonly CourseContent _real = new();

    public void Watch(string videoTitle)
    {
        if (userPlan == "free")
        {
            Console.WriteLine("Купи подписку нищета.");
            return;
        }

        Console.WriteLine("Доступ разрешён");
        _real.Watch(videoTitle);
    }
}
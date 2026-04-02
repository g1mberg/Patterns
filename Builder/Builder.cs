public class BCourse
{
    public string Title { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public string Level { get; set; }
    public string Language { get; set; }
    public bool HasCertificate { get; set; }
}

public class CourseBuilder
{
    private readonly BCourse _course = new();

    public CourseBuilder WithTitle(string title)
    {
        _course.Title = title;
        return this;
    }

    public CourseBuilder WithCategory(string category)
    {
        _course.Category = category;
        return this;
    }

    public CourseBuilder WithPrice(decimal price)
    {
        _course.Price = price;
        return this;
    }

    public CourseBuilder WithLevel(string level)
    {
        _course.Level = level;
        return this;
    }

    public CourseBuilder WithLanguage(string language)
    {
        _course.Language = language;
        return this;
    }

    public CourseBuilder WithCertificate()
    {
        _course.HasCertificate = true;
        return this;
    }

    public static implicit operator BCourse(CourseBuilder builder) => builder._course;
    //это надо чтобы красиво писать  BCourse course = new CourseBuilder()
    //а не унылое BCourse course = (BCourse) new CourseBuilder()
}


// BCourse course = new CourseBuilder()
//     .WithTitle("C# с нуля")
//     .WithCategory("Backend")
//     .WithPrice(99.99m)
//     .WithLevel("beginner")
//     .WithLanguage("ru")
//     .WithCertificate();
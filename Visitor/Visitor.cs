public interface ILesson
{
    void Accept(ILessonVisitor visitor);
}

public interface ILessonVisitor
{
    void Visit(VideoLesson lesson);
    void Visit(ArticleLesson lesson);
    void Visit(Quiz quiz);
}

public class VideoLesson : ILesson
{
    public string Title { get; set; }
    public int DurationMinutes { get; set; }

    public void Accept(ILessonVisitor visitor) => visitor.Visit(this);
}

public class ArticleLesson : ILesson
{
    public string Title { get; set; }
    public int ReadingMinutes { get; set; }

    public void Accept(ILessonVisitor visitor) => visitor.Visit(this);
}

public class Quiz : ILesson
{
    public string Title { get; set; }
    public int QuestionCount { get; set; }
    public int MinutesPerQuestion { get; set; } = 2;

    public void Accept(ILessonVisitor visitor) => visitor.Visit(this);
}

public class Section
{
    public string Title { get; set; }
    public List<ILesson> Lessons { get; set; } = new();
}

public class Course
{
    public string Title { get; set; }
    public List<Section> Sections { get; set; } = new();

    public void Accept(ILessonVisitor visitor)
        => Sections.ForEach(s => s.Lessons.ForEach(l => l.Accept(visitor)));
}

public class DurationCalculator : ILessonVisitor
{
    public int TotalMinutes { get; private set; }

    public void Visit(VideoLesson l)   => TotalMinutes += l.DurationMinutes;
    public void Visit(ArticleLesson l) => TotalMinutes += l.ReadingMinutes;
    public void Visit(Quiz q)          => TotalMinutes += q.QuestionCount * q.MinutesPerQuestion;
}

public class ProgressCalculator : ILessonVisitor
{
    private readonly HashSet<string> _completedTitles;

    public int Total { get; private set; }
    public int Completed { get; private set; }

    public ProgressCalculator(HashSet<string> completedTitles)
        => _completedTitles = completedTitles;

    private void Track(ILesson l, string title)
    {
        Total++;
        if (_completedTitles.Contains(title)) Completed++;
    }

    public void Visit(VideoLesson l)   => Track(l, l.Title);
    public void Visit(ArticleLesson l) => Track(l, l.Title);
    public void Visit(Quiz q)          => Track(q, q.Title);

    public string GetProgress() => $"{Completed}/{Total}";
}
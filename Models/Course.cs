namespace Lectures.Models;

/// <summary>A value written in both site languages.</summary>
public class Localized<T>
{
    public required T Ka { get; init; }

    public required T En { get; init; }

    public T Get(string lang) => lang == "en" ? En : Ka;
}

public class Course
{
    public required Localized<string> Title { get; init; }

    public required List<CourseModule> Modules { get; init; }
}

public class CourseModule
{
    public required int Number { get; init; }

    public required Localized<string> Title { get; init; }

    public required int LectureCount { get; init; }

    public required Localized<List<string>> Topics { get; init; }
}

public class Lecture
{
    public required int Number { get; init; }

    public required int Module { get; init; }

    public required Localized<string> Title { get; init; }

    public required List<Slide> Slides { get; init; }
}

public class Slide
{
    public required Localized<string> Title { get; init; }

    public Localized<string>? Text { get; init; }

    public Localized<List<string>>? Bullets { get; init; }

    public string? Code { get; init; }

    /// <summary>Steps of a flow, drawn as boxes connected by arrows.</summary>
    public Localized<List<string>>? Diagram { get; init; }

    public SlideTable? Table { get; init; }

    /// <summary>Everyday-language explanation shown in a highlighted box.</summary>
    public Localized<string>? Note { get; init; }

    /// <summary>Answer to the slide's question, hidden until the student asks.</summary>
    public Localized<string>? Answer { get; init; }
}

public class SlideTable
{
    public required Localized<List<string>> Headers { get; init; }

    public required Localized<List<List<string>>> Rows { get; init; }
}

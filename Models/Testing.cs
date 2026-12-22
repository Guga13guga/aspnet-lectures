namespace Lectures.Models;

public class LectureTest
{
    public required int Number { get; init; }

    public required List<TestQuestion> Questions { get; init; }
}

public class TestQuestion
{
    public required Localized<string> Text { get; init; }

    public string? Code { get; init; }

    public required Localized<List<string>> Options { get; init; }

    /// <summary>Zero-based index of the right option. Never rendered into a page.</summary>
    public required int Correct { get; init; }
}

public class Student
{
    public required int Id { get; init; }

    public required string Name { get; init; }

    public required string Code { get; init; }
}

public class TestResult
{
    public required int StudentId { get; init; }

    public required int Lecture { get; init; }

    public required int BestScore { get; init; }

    public required int Total { get; init; }

    public required int Attempts { get; init; }
}

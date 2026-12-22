using System.Text.Json;
using Lectures.Models;

namespace Lectures.Services;

public class CourseCatalog
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private CourseCatalog(Course course, IReadOnlyList<Lecture> lectures)
    {
        Course = course;
        Lectures = lectures;
    }

    public Course Course { get; }

    public IReadOnlyList<Lecture> Lectures { get; }

    public Lecture? Find(int number) => Lectures.FirstOrDefault(l => l.Number == number);

    public static CourseCatalog Load(string contentPath)
    {
        var course = Read<Course>(Path.Combine(contentPath, "course.json"));
        var lectures = Directory
            .GetFiles(Path.Combine(contentPath, "lectures"), "*.json")
            .Select(Read<Lecture>)
            .OrderBy(l => l.Number)
            .ToList();

        Validate(course, lectures);
        return new CourseCatalog(course, lectures);
    }

    private static bool IsConsistent(Slide slide)
    {
        if (slide.Bullets is { } bullets && bullets.Ka.Count != bullets.En.Count)
        {
            return false;
        }

        if (slide.Diagram is { } diagram && diagram.Ka.Count != diagram.En.Count)
        {
            return false;
        }

        if (slide.Table is not { } table)
        {
            return true;
        }

        var columns = table.Headers.Ka.Count;
        return table.Headers.En.Count == columns
            && table.Rows.Ka.Count == table.Rows.En.Count
            && table.Rows.Ka.Concat(table.Rows.En).All(row => row.Count == columns);
    }

    private static T Read<T>(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
                ?? throw new InvalidDataException($"Empty content file: {path}");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Invalid content file: {path}. {ex.Message}", ex);
        }
    }

    private static void Validate(Course course, List<Lecture> lectures)
    {
        for (var i = 0; i < lectures.Count; i++)
        {
            if (lectures[i].Number != i + 1)
            {
                throw new InvalidDataException($"Lecture numbers must be 1..N without gaps; problem at {i + 1}.");
            }

            if (lectures[i].Slides.Count == 0)
            {
                throw new InvalidDataException($"Lecture {i + 1} has no slides.");
            }

            if (!lectures[i].Slides.All(IsConsistent))
            {
                throw new InvalidDataException($"Lecture {i + 1}: Georgian and English content differ in shape.");
            }
        }

        foreach (var module in course.Modules)
        {
            var actual = lectures.Count(l => l.Module == module.Number);
            if (actual != module.LectureCount)
            {
                throw new InvalidDataException(
                    $"Module {module.Number} expects {module.LectureCount} lectures but has {actual}.");
            }
        }
    }
}

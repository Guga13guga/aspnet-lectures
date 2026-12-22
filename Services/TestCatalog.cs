using System.Text.Json;
using Lectures.Models;

namespace Lectures.Services;

/// <summary>Tests are read once at startup; a broken file fails fast.</summary>
public class TestCatalog
{
    private const int OptionCount = 4;
    private readonly Dictionary<int, LectureTest> _tests;

    private TestCatalog(Dictionary<int, LectureTest> tests) => _tests = tests;

    public LectureTest? Find(int number) => _tests.GetValueOrDefault(number);

    public static TestCatalog Load(string contentPath)
    {
        var folder = Path.Combine(contentPath, "tests");
        var tests = Directory.Exists(folder)
            ? Directory.GetFiles(folder, "*.json").Select(Read).ToDictionary(t => t.Number)
            : [];
        return new TestCatalog(tests);
    }

    private static LectureTest Read(string path)
    {
        var test = JsonSerializer.Deserialize<LectureTest>(File.ReadAllText(path), JsonSerializerOptions.Web)
            ?? throw new InvalidDataException($"Empty test file: {path}");

        var valid = test.Questions.Count > 0 && test.Questions.All(q =>
            q.Options.Ka.Count == OptionCount
            && q.Options.En.Count == OptionCount
            && q.Correct is >= 0 and < OptionCount);

        return valid ? test : throw new InvalidDataException($"Invalid test file: {path}");
    }
}

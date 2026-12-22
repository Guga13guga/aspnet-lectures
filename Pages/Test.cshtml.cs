using Lectures.Models;
using Lectures.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Lectures.Pages;

[EnableRateLimiting(RateLimits.Forms)]
public class TestModel(CourseCatalog catalog, TestCatalog tests, TestSettings settings, IResultStore store)
    : LocalizedPageModel
{
    public const int AttemptLimit = 3;

    public Lecture Lecture { get; private set; } = null!;

    public LectureTest Test { get; private set; } = null!;

    public bool Enabled => settings.Enabled;

    public string? ErrorKey { get; private set; }

    public int[] Chosen { get; private set; } = [];

    public int? Score { get; private set; }

    public int BestScore { get; private set; }

    public int AttemptsUsed { get; private set; }

    public IActionResult OnGet(int number) => Load(number) ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(int number, string? code, CancellationToken token)
    {
        if (!Load(number))
        {
            return NotFound();
        }

        if (!Enabled)
        {
            return Page();
        }

        // Unanswered questions stay at -1.
        Chosen = Test.Questions
            .Select((_, i) => int.TryParse(Request.Form[$"q{i}"], out var option) ? option : -1)
            .ToArray();

        var student = await store.FindStudentAsync(StudentCode.Normalize(code), token);
        if (student is null)
        {
            ErrorKey = "UnknownCode";
            return Page();
        }

        if (Chosen.Contains(-1))
        {
            ErrorKey = "AnswerAll";
            return Page();
        }

        var score = Test.Questions.Where((q, i) => q.Correct == Chosen[i]).Count();
        var used = await store.TryAddAttemptAsync(
            student.Id, number, score, Test.Questions.Count, AttemptLimit, token);
        if (used is null)
        {
            ErrorKey = "NoAttempts";
            return Page();
        }

        Score = score;
        AttemptsUsed = used.Value;
        var results = await store.GetResultsAsync(token);
        BestScore = results.First(r => r.StudentId == student.Id && r.Lecture == number).BestScore;
        return Page();
    }

    private bool Load(int number)
    {
        var lecture = catalog.Find(number);
        var test = tests.Find(number);
        if (lecture is null || test is null)
        {
            return false;
        }

        Lecture = lecture;
        Test = test;
        return true;
    }
}

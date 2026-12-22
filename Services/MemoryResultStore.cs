using Lectures.Models;

namespace Lectures.Services;

/// <summary>Development only: everything is lost when the application stops.</summary>
public class MemoryResultStore : IResultStore
{
    private readonly Lock _gate = new();
    private readonly List<Student> _students = [];
    private readonly List<(int StudentId, int Lecture, int Score, int Total)> _attempts = [];
    private int _lastId;

    public Task<Student?> FindStudentAsync(string code, CancellationToken token)
    {
        lock (_gate)
        {
            return Task.FromResult(_students.FirstOrDefault(s => s.Code == code));
        }
    }

    public Task<IReadOnlyList<Student>> GetStudentsAsync(CancellationToken token)
    {
        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<Student>>([.. _students.OrderBy(s => s.Name)]);
        }
    }

    public Task AddStudentAsync(string name, string code, CancellationToken token)
    {
        lock (_gate)
        {
            _students.Add(new Student { Id = ++_lastId, Name = name, Code = code });
        }

        return Task.CompletedTask;
    }

    public Task DeleteStudentAsync(int studentId, CancellationToken token)
    {
        lock (_gate)
        {
            _students.RemoveAll(s => s.Id == studentId);
            _attempts.RemoveAll(a => a.StudentId == studentId);
        }

        return Task.CompletedTask;
    }

    public Task<int?> TryAddAttemptAsync(int studentId, int lecture, int score, int total, int limit, CancellationToken token)
    {
        lock (_gate)
        {
            var used = _attempts.Count(a => a.StudentId == studentId && a.Lecture == lecture);
            if (used >= limit || _students.All(s => s.Id != studentId))
            {
                return Task.FromResult<int?>(null);
            }

            _attempts.Add((studentId, lecture, score, total));
            return Task.FromResult<int?>(used + 1);
        }
    }

    public Task ResetAttemptsAsync(int studentId, int lecture, CancellationToken token)
    {
        lock (_gate)
        {
            _attempts.RemoveAll(a => a.StudentId == studentId && a.Lecture == lecture);
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TestResult>> GetResultsAsync(CancellationToken token)
    {
        lock (_gate)
        {
            var results = _attempts
                .GroupBy(a => (a.StudentId, a.Lecture))
                .Select(g => new TestResult
                {
                    StudentId = g.Key.StudentId,
                    Lecture = g.Key.Lecture,
                    BestScore = g.Max(a => a.Score),
                    Total = g.Max(a => a.Total),
                    Attempts = g.Count()
                })
                .ToList();
            return Task.FromResult<IReadOnlyList<TestResult>>(results);
        }
    }
}

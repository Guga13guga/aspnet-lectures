using Lectures.Models;

namespace Lectures.Services;

public interface IResultStore
{
    Task<Student?> FindStudentAsync(string code, CancellationToken token);

    Task<IReadOnlyList<Student>> GetStudentsAsync(CancellationToken token);

    Task AddStudentAsync(string name, string code, CancellationToken token);

    /// <summary>Removes the student together with all of their results.</summary>
    Task DeleteStudentAsync(int studentId, CancellationToken token);

    /// <summary>
    /// Saves an attempt unless the limit is reached. Returns the number of attempts
    /// used including this one, or null when nothing was saved.
    /// </summary>
    Task<int?> TryAddAttemptAsync(int studentId, int lecture, int score, int total, int limit, CancellationToken token);

    Task ResetAttemptsAsync(int studentId, int lecture, CancellationToken token);

    Task<IReadOnlyList<TestResult>> GetResultsAsync(CancellationToken token);
}

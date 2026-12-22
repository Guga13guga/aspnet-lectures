using Lectures.Models;
using Npgsql;

namespace Lectures.Services;

public class PostgresResultStore(NpgsqlDataSource dataSource) : IResultStore
{
    private const string Schema = """
        CREATE TABLE IF NOT EXISTS students (
            id   integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            name varchar(60) NOT NULL,
            code varchar(16) NOT NULL UNIQUE
        );
        CREATE TABLE IF NOT EXISTS attempts (
            id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            student_id integer NOT NULL REFERENCES students (id) ON DELETE CASCADE,
            lecture    integer NOT NULL,
            score      integer NOT NULL,
            total      integer NOT NULL,
            taken_at   timestamptz NOT NULL DEFAULT now()
        );
        CREATE INDEX IF NOT EXISTS ix_attempts_student ON attempts (student_id, lecture);
        """;

    private readonly SemaphoreSlim _schemaGate = new(1, 1);
    private bool _schemaReady;

    public async Task<Student?> FindStudentAsync(string code, CancellationToken token)
    {
        await using var command = await CommandAsync("SELECT id, name, code FROM students WHERE code = $1", token, code);
        await using var reader = await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token) ? ReadStudent(reader) : null;
    }

    public async Task<IReadOnlyList<Student>> GetStudentsAsync(CancellationToken token)
    {
        await using var command = await CommandAsync("SELECT id, name, code FROM students ORDER BY name", token);
        await using var reader = await command.ExecuteReaderAsync(token);
        var students = new List<Student>();
        while (await reader.ReadAsync(token))
        {
            students.Add(ReadStudent(reader));
        }

        return students;
    }

    public async Task AddStudentAsync(string name, string code, CancellationToken token)
    {
        await using var command = await CommandAsync("INSERT INTO students (name, code) VALUES ($1, $2)", token, name, code);
        await command.ExecuteNonQueryAsync(token);
    }

    public async Task DeleteStudentAsync(int studentId, CancellationToken token)
    {
        await using var command = await CommandAsync("DELETE FROM students WHERE id = $1", token, studentId);
        await command.ExecuteNonQueryAsync(token);
    }

    public async Task<int?> TryAddAttemptAsync(int studentId, int lecture, int score, int total, int limit, CancellationToken token)
    {
        await EnsureSchemaAsync(token);
        await using var connection = await dataSource.OpenConnectionAsync(token);
        await using var transaction = await connection.BeginTransactionAsync(token);

        // Locking the student row stops two parallel submissions from passing the limit.
        await using var lockRow = Command("SELECT id FROM students WHERE id = $1 FOR UPDATE", studentId);
        if (await lockRow.ExecuteScalarAsync(token) is null)
        {
            return null;
        }

        await using var count = Command("SELECT count(*) FROM attempts WHERE student_id = $1 AND lecture = $2", studentId, lecture);
        var used = Convert.ToInt32(await count.ExecuteScalarAsync(token));
        if (used >= limit)
        {
            return null;
        }

        await using var insert = Command(
            "INSERT INTO attempts (student_id, lecture, score, total) VALUES ($1, $2, $3, $4)",
            studentId, lecture, score, total);
        await insert.ExecuteNonQueryAsync(token);
        await transaction.CommitAsync(token);
        return used + 1;

        NpgsqlCommand Command(string sql, params object[] values)
        {
            var command = new NpgsqlCommand(sql, connection, transaction);
            AddParameters(command, values);
            return command;
        }
    }

    public async Task ResetAttemptsAsync(int studentId, int lecture, CancellationToken token)
    {
        await using var command = await CommandAsync(
            "DELETE FROM attempts WHERE student_id = $1 AND lecture = $2", token, studentId, lecture);
        await command.ExecuteNonQueryAsync(token);
    }

    public async Task<IReadOnlyList<TestResult>> GetResultsAsync(CancellationToken token)
    {
        await using var command = await CommandAsync(
            "SELECT student_id, lecture, max(score), max(total), count(*)::int FROM attempts GROUP BY student_id, lecture",
            token);
        await using var reader = await command.ExecuteReaderAsync(token);
        var results = new List<TestResult>();
        while (await reader.ReadAsync(token))
        {
            results.Add(new TestResult
            {
                StudentId = reader.GetInt32(0),
                Lecture = reader.GetInt32(1),
                BestScore = reader.GetInt32(2),
                Total = reader.GetInt32(3),
                Attempts = reader.GetInt32(4)
            });
        }

        return results;
    }

    private static Student ReadStudent(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Code = reader.GetString(2)
    };

    private static void AddParameters(NpgsqlCommand command, object[] values)
    {
        foreach (var value in values)
        {
            command.Parameters.Add(new NpgsqlParameter { Value = value });
        }
    }

    private async Task<NpgsqlCommand> CommandAsync(string sql, CancellationToken token, params object[] values)
    {
        await EnsureSchemaAsync(token);
        var command = dataSource.CreateCommand(sql);
        AddParameters(command, values);
        return command;
    }

    // Created on first use, so an unreachable database never stops the lectures from loading.
    private async Task EnsureSchemaAsync(CancellationToken token)
    {
        if (_schemaReady)
        {
            return;
        }

        await _schemaGate.WaitAsync(token);
        try
        {
            if (!_schemaReady)
            {
                await using var command = dataSource.CreateCommand(Schema);
                await command.ExecuteNonQueryAsync(token);
                _schemaReady = true;
            }
        }
        finally
        {
            _schemaGate.Release();
        }
    }
}

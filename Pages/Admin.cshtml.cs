using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Lectures.Models;
using Lectures.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Lectures.Pages;

/// <summary>Lecturer's page. Every handler except sign-in checks the sign-in cookie.</summary>
[EnableRateLimiting(RateLimits.Forms)]
public class AdminModel(TestSettings settings, IResultStore store, CourseCatalog catalog) : LocalizedPageModel
{
    private const int MaxNameLength = 60;

    public bool Enabled => settings.Enabled && !string.IsNullOrEmpty(settings.AdminPassword);

    public bool SignedIn => User.Identity?.IsAuthenticated == true;

    public int LectureCount => catalog.Lectures.Count;

    public bool WrongPassword { get; private set; }

    public IReadOnlyList<Student> Students { get; private set; } = [];

    public ILookup<int, TestResult> Results { get; private set; } = Enumerable.Empty<TestResult>().ToLookup(r => r.StudentId);

    public async Task OnGetAsync(CancellationToken token) => await LoadAsync(token);

    public async Task<IActionResult> OnPostLoginAsync(string? password)
    {
        if (!Enabled || !Matches(password ?? string.Empty, settings.AdminPassword!))
        {
            WrongPassword = true;
            return Page();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "lecturer")], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToPage(new { lang = Lang });
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage(new { lang = Lang });
    }

    public async Task<IActionResult> OnPostAddAsync(string? name, CancellationToken token)
    {
        if (!SignedIn)
        {
            return Forbid();
        }

        name = name?.Trim();
        if (!string.IsNullOrEmpty(name) && name.Length <= MaxNameLength)
        {
            await store.AddStudentAsync(name, StudentCode.Create(), token);
        }

        return RedirectToPage(new { lang = Lang });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int studentId, CancellationToken token)
    {
        if (!SignedIn)
        {
            return Forbid();
        }

        await store.DeleteStudentAsync(studentId, token);
        return RedirectToPage(new { lang = Lang });
    }

    public async Task<IActionResult> OnPostResetAsync(int studentId, int lecture, CancellationToken token)
    {
        if (!SignedIn)
        {
            return Forbid();
        }

        await store.ResetAttemptsAsync(studentId, lecture, token);
        return RedirectToPage(new { lang = Lang });
    }

    private async Task LoadAsync(CancellationToken token)
    {
        if (!Enabled || !SignedIn)
        {
            return;
        }

        Students = await store.GetStudentsAsync(token);
        Results = (await store.GetResultsAsync(token)).ToLookup(r => r.StudentId);
    }

    // Hashing first gives equal lengths, so the comparison time does not depend on the input.
    private static bool Matches(string given, string expected) => CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(given)),
        SHA256.HashData(Encoding.UTF8.GetBytes(expected)));
}

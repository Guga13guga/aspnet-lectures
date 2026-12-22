using Lectures.Models;
using Lectures.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lectures.Pages;

public class LectureModel(CourseCatalog catalog) : LocalizedPageModel
{
    public Lecture Lecture { get; private set; } = null!;

    public bool HasNext => Lecture.Number < catalog.Lectures.Count;

    public IActionResult OnGet(int number)
    {
        var lecture = catalog.Find(number);
        if (lecture is null)
        {
            return NotFound();
        }

        Lecture = lecture;
        return Page();
    }
}

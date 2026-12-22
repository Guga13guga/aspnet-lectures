using Lectures.Services;

namespace Lectures.Pages;

public class SyllabusModel(CourseCatalog catalog) : LocalizedPageModel
{
    public CourseCatalog Catalog { get; } = catalog;
}

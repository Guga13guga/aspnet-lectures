using Lectures.Services;

namespace Lectures.Pages;

public class IndexModel(CourseCatalog catalog) : LocalizedPageModel
{
    public CourseCatalog Catalog { get; } = catalog;
}

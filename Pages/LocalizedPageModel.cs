using Lectures.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lectures.Pages;

/// <summary>Base for pages whose route starts with the language code.</summary>
public abstract class LocalizedPageModel : PageModel
{
    public string Lang => RouteData.Values["lang"] as string == "en" ? "en" : "ka";

    public string T(string key) => UiText.Get(key, Lang);
}

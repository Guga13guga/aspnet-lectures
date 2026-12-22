using System.Text.Encodings.Web;
using System.Text.Unicode;
using Lectures.Services;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// Keep Georgian text readable in the HTML instead of numeric entities.
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Content is loaded once and validated at startup, so a broken file fails fast.
var catalog = CourseCatalog.Load(Path.Combine(builder.Environment.ContentRootPath, "Content"));
builder.Services.AddSingleton(catalog);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () => Results.Redirect("/ka"));
app.MapGet("/error", () => Results.Problem());
app.MapRazorPages();

app.Run();

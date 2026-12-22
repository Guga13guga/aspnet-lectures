using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.RateLimiting;
using Lectures.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.WebEncoders;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
// Keep Georgian text readable in the HTML instead of numeric entities.
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Content is loaded once and validated at startup, so a broken file fails fast.
var catalog = CourseCatalog.Load(Path.Combine(builder.Environment.ContentRootPath, "Content"));
builder.Services.AddSingleton(catalog);

builder.Services.AddSingleton(TestCatalog.Load(Path.Combine(builder.Environment.ContentRootPath, "Content")));

// Results live in Postgres. Without it, only local development may use temporary memory.
var connectionString = builder.Configuration.GetConnectionString("Results");
var hasDatabase = !string.IsNullOrWhiteSpace(connectionString);
builder.Services.AddSingleton(new TestSettings
{
    Enabled = hasDatabase || builder.Environment.IsDevelopment(),
    AdminPassword = builder.Configuration["Admin:Password"]
});
if (hasDatabase)
{
    builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString!));
    builder.Services.AddSingleton<IResultStore, PostgresResultStore>();
}
else
{
    builder.Services.AddSingleton<IResultStore, MemoryResultStore>();
}

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
});

// The host's proxy adds the real client address as the last X-Forwarded-For entry.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

// Slows down guessing of codes and passwords; generous enough for a class behind one address.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy(RateLimits.Forms, context => HttpMethods.IsPost(context.Request.Method)
        ? RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) })
        : RateLimitPartition.GetNoLimiter(string.Empty));
});

var app = builder.Build();

app.UseForwardedHeaders();
app.Logger.LogInformation("Test results are stored in {Store}", hasDatabase ? "Postgres" : "temporary memory");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();

app.MapGet("/", () => Results.Redirect("/ka"));
app.MapGet("/error", () => Results.Problem());
app.MapRazorPages();

app.Run();

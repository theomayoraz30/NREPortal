using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace NREPortal.Web.Tests;

// A fake, not a mock: the wizard needs a session that really remembers what was written.
public class FakeSession : ISession
{
    private readonly Dictionary<string, byte[]> _values = new();

    public bool IsAvailable => true;
    public string Id => "test";
    public IEnumerable<string> Keys => _values.Keys;
    public void Clear() => _values.Clear();
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    public void Remove(string key) => _values.Remove(key);
    public void Set(string key, byte[] value) => _values[key] = value;
    public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value) => _values.TryGetValue(key, out value);
}

public static class PageSetup
{
    // Gives a page model what ASP.NET would provide: session, validation services and TempData.
    public static T WithContext<T>(this T page, ISession? session = null) where T : PageModel
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMvcCore().AddDataAnnotations();

        var httpContext = new DefaultHttpContext
        {
            Session = session ?? new FakeSession(),
            RequestServices = services.BuildServiceProvider()
        };
        page.PageContext = new PageContext { HttpContext = httpContext };
        page.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        return page;
    }

    public static void AssertRedirectsTo(IActionResult result, string pageName)
        => Assert.Equal(pageName, Assert.IsType<RedirectToPageResult>(result).PageName);
}

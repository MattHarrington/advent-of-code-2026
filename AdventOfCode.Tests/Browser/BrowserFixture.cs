using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;

namespace AdventOfCode.Tests.Browser;

public sealed class BrowserFixture : IAsyncLifetime
{
    private WebApplication app = null!;
    private IPlaywright playwright = null!;
    private IBrowser browser = null!;

    public async Task InitializeAsync()
    {
        // Use the referenced app's generated index.html and fingerprinted WASM assets.
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(App).Assembly.GetName().Name
        });
        builder.Logging.ClearProviders();
        builder.WebHost.UseStaticWebAssets().UseUrls("http://127.0.0.1:0");
        app = builder.Build();
        app.MapStaticAssets();
        app.MapFallbackToFile("index.html");
        await app.StartAsync();

        playwright = await Playwright.CreateAsync();
        browser = await playwright.Chromium.LaunchAsync();
    }

    public Task<IBrowserContext> NewContextAsync(int width, int height) =>
        browser.NewContextAsync(new()
        {
            BaseURL = app.Urls.Single(),
            ViewportSize = new() { Width = width, Height = height },
            IsMobile = width <= 768,
            HasTouch = width <= 768,
            ReducedMotion = ReducedMotion.Reduce,
            Locale = "en-US"
        });

    public async Task DisposeAsync()
    {
        if (browser != null)
            await browser.DisposeAsync();
        playwright?.Dispose();
        if (app != null)
            await app.DisposeAsync();
    }
}

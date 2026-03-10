using Microsoft.Playwright;
using UnravelTripAutomationFramework.Configuration;

namespace UnravelTripAutomationFramework.Drivers
{
    public class BrowserDriver : IAsyncDisposable, IDisposable
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;
        private readonly TestSettings _settings;

        public BrowserDriver()
        {
            _settings = ConfigurationManager.GetSettings();
        }

        public IPage Page => _page ?? throw new InvalidOperationException(
            "Browser has not been initialized. Call InitializeAsync first.");

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();

            var launchOptions = new BrowserTypeLaunchOptions
            {
                Headless = _settings.Headless,
                SlowMo = _settings.SlowMo
            };

            _browser = _settings.Browser.ToLower() switch
            {
                "firefox" => await _playwright.Firefox.LaunchAsync(launchOptions),
                "webkit" => await _playwright.Webkit.LaunchAsync(launchOptions),
                _ => await _playwright.Chromium.LaunchAsync(launchOptions)
            };

            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
            });

            _context.SetDefaultTimeout(_settings.DefaultTimeout);

            _page = await _context.NewPageAsync();
        }

        public async Task TakeScreenshotAsync(string fileName)
        {
            if (_page == null) return;
            var screenshotDir = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(screenshotDir);
            await _page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(screenshotDir, $"{fileName}_{DateTime.Now:yyyyMMdd_HHmmss}.png"),
                FullPage = true
            });
        }

        public void Dispose()
        {
            DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
        public async ValueTask DisposeAsync()
        {
            if (_page != null) await _page.CloseAsync();
            if (_context != null) await _context.CloseAsync();
            if (_browser != null) await _browser.CloseAsync();
            _playwright?.Dispose();
        }
    }
}
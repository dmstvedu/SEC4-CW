using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using Xunit;

namespace SimpleSchedule.SeleniumTests;

[CollectionDefinition("Selenium UI Collection", DisableParallelization = true)]
public class SeleniumCollection : ICollectionFixture<SeleniumFixture>
{
}

public class SeleniumFixture : IAsyncLifetime
{
    public IWebDriver Driver { get; private set; } = null!;

    public string BaseUrl { get; } =
        (Environment.GetEnvironmentVariable("APP_BASE_URL") ?? "http://localhost:5080").TrimEnd('/');

    public string? RemoteSeleniumUrl { get; } =
        Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");

    public string? ScreenshotDir { get; } =
        Environment.GetEnvironmentVariable("SCREENSHOT_DIR");

    public async Task InitializeAsync()
    {
        await WaitForEndpointAsync($"{BaseUrl}/health", TimeSpan.FromSeconds(45));

        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--window-size=1440,960");

        if (!string.IsNullOrWhiteSpace(RemoteSeleniumUrl))
        {
            var statusUrl = RemoteSeleniumUrl.TrimEnd('/').Replace("/wd/hub", "") + "/status";
            await WaitForEndpointAsync(statusUrl, TimeSpan.FromSeconds(45));
            Driver = new RemoteWebDriver(new Uri(RemoteSeleniumUrl), options.ToCapabilities(), TimeSpan.FromSeconds(60));
        }
        else
        {
            Driver = new ChromeDriver(options);
        }

        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(2);
    }

    public void SaveScreenshotIfConfigured(string fileName)
    {
        if (string.IsNullOrWhiteSpace(ScreenshotDir) || Driver is not ITakesScreenshot screenshotDriver)
        {
            return;
        }

        Directory.CreateDirectory(ScreenshotDir);
        var filePath = Path.Combine(ScreenshotDir, fileName);
        screenshotDriver.GetScreenshot().SaveAsFile(filePath);
    }

    public Task DisposeAsync()
    {
        try
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
        catch
        {
            // Ignore cleanup errors on shutdown
        }

        return Task.CompletedTask;
    }

    private static async Task WaitForEndpointAsync(string url, TimeSpan timeout)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var deadline = DateTime.UtcNow + timeout;

        while (DateTime.UtcNow < deadline)
        {
            try
            {
                using var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch
            {
                // Keep retrying until container is ready
            }

            await Task.Delay(1000);
        }

        throw new TimeoutException($"Сервіс за адресою {url} не відповів протягом {timeout.TotalSeconds} с.");
    }
}

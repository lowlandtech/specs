using System.Diagnostics;
using System.Net;
using Microsoft.Playwright;

namespace LowlandTech.Specs.ETE.Tests;

public class SpecViewerPlaywrightE2ETests : IAsyncLifetime
{
    private const string BaseUrl = "http://localhost:62468";
    private static readonly TimeSpan ServerStartupTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan ScenarioTimeout = TimeSpan.FromSeconds(15);
    private Process? _appProcess;

    public async ValueTask InitializeAsync()
    {
        _appProcess = StartServer();
        await WaitForServerAsync();
    }

    public ValueTask DisposeAsync()
    {
        if (_appProcess is { HasExited: false })
        {
            _appProcess.Kill(true);
            _appProcess.Dispose();
        }

        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task SpecsViewer_DefaultUseCaseData_PassesAllScenarios()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });

        var page = await browser.NewPageAsync();
        await page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });

        var scenarioBlocks = page.Locator("[data-testid='tryit-scenario']");
        var scenarioCount = await scenarioBlocks.CountAsync();

        Assert.True(scenarioCount > 0, "No scenarios were found on the SpecViewer page.");

        for (var index = 0; index < scenarioCount; index++)
        {
            var scenario = scenarioBlocks.Nth(index);
            var scenarioId = await scenario.GetAttributeAsync("data-scenario-id") ?? $"index-{index}";

            await scenario.ScrollIntoViewIfNeededAsync();
            await scenario.Locator("[data-testid='toggle-tryit']").ClickAsync();

            var runButton = scenario.Locator("[data-testid='run-test']");
            await runButton.WaitForAsync(new LocatorWaitForOptions { Timeout = (float)ScenarioTimeout.TotalMilliseconds });
            await runButton.ClickAsync();

            var result = scenario.Locator("[data-testid='test-result']");
            await result.WaitForAsync(new LocatorWaitForOptions { Timeout = (float)ScenarioTimeout.TotalMilliseconds });

            var success = await result.GetAttributeAsync("data-success");
            if (!string.Equals(success, "true", StringComparison.OrdinalIgnoreCase))
            {
                var errorMessage = await GetErrorMessageAsync(scenario);
                Assert.True(false, $"Scenario {scenarioId} failed: {errorMessage}");
            }
        }
    }

    private static Process StartServer()
    {
        var repositoryRoot = GetRepositoryRoot();
        var projectPath = Path.Combine(repositoryRoot, "src", "ui", "LowlandTech.Specs.UI.csproj");
        var startInfo = new ProcessStartInfo("dotnet", $"run --project \"{projectPath}\" --urls {BaseUrl}")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = repositoryRoot
        };

        var process = new Process { StartInfo = startInfo };
        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }

    private static async Task WaitForServerAsync()
    {
        using var httpClient = new HttpClient();
        var timeoutAt = DateTimeOffset.UtcNow + ServerStartupTimeout;

        while (DateTimeOffset.UtcNow < timeoutAt)
        {
            try
            {
                using var response = await httpClient.GetAsync(BaseUrl);
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (HttpRequestException)
            {
            }

            await Task.Delay(500);
        }

        throw new TimeoutException($"SpecViewer did not start within {ServerStartupTimeout.TotalSeconds} seconds.");
    }

    private static string GetRepositoryRoot()
    {
        // Option 1: Check environment variable (useful for CI/CD and NCrunch)
        var envRoot = Environment.GetEnvironmentVariable("REPOSITORY_ROOT");
        if (!string.IsNullOrEmpty(envRoot) && Directory.Exists(envRoot))
        {
            return envRoot;
        }

        // Option 2: Try to find from current source file location (works with NCrunch)
        var sourceFilePath = GetSourceFilePath();
        if (!string.IsNullOrEmpty(sourceFilePath))
        {
            var directory = new DirectoryInfo(Path.GetDirectoryName(sourceFilePath)!);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "specs.slnx")))
            {
                directory = directory.Parent;
            }

            if (directory != null)
            {
                return directory.FullName;
            }
        }

        // Option 3: Walk up from AppContext.BaseDirectory (works for regular dotnet test)
        var baseDir = new DirectoryInfo(AppContext.BaseDirectory);
        while (baseDir != null && !File.Exists(Path.Combine(baseDir.FullName, "specs.slnx")))
        {
            baseDir = baseDir.Parent;
        }

        if (baseDir != null)
        {
            return baseDir.FullName;
        }

        // Option 4: Try common development paths
        var possibleRoots = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "source", "repos", "lowlandtech.specs"),
            @"D:\lowlandtech.specs",
            @"C:\dev\lowlandtech.specs"
        };

        foreach (var possibleRoot in possibleRoots)
        {
            if (Directory.Exists(possibleRoot) && File.Exists(Path.Combine(possibleRoot, "specs.slnx")))
            {
                return possibleRoot;
            }
        }

        throw new DirectoryNotFoundException(
            "Could not locate repository root containing specs.slnx. " +
            "Set the REPOSITORY_ROOT environment variable or ensure the test runs from within the repository.");
    }

    private static string? GetSourceFilePath([System.Runtime.CompilerServices.CallerFilePath] string? sourceFilePath = null)
    {
        return sourceFilePath;
    }

    private static async Task<string> GetErrorMessageAsync(ILocator scenario)
    {
        var error = scenario.Locator("[data-testid='test-error']");
        if (await error.CountAsync() == 0)
        {
            return "Unknown error.";
        }

        var text = await error.InnerTextAsync();
        return string.IsNullOrWhiteSpace(text) ? "Unknown error." : text.Trim();
    }
}

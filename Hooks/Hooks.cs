using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Reqnroll.BoDi;
using Serilog;
using SeleniumBDDFramework.Drivers;

namespace SeleniumBDDFramework.Hooks;

[Binding]
public class Hooks
{
    private static ExtentReports? _extent;

    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;
    private IWebDriver? _driver;
    private ExtentTest? _test;

    public Hooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        var settings = ConfigurationReader.Settings;

        var logsFolder = ConfigurationReader.ResolvePath(settings.LogsFolder);
        Directory.CreateDirectory(logsFolder);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File(Path.Combine(logsFolder, "test-log-.txt"), rollingInterval: RollingInterval.Day)
            .CreateLogger();

        var reportsFolder = ConfigurationReader.ResolvePath(settings.ReportsFolder);
        Directory.CreateDirectory(reportsFolder);
        var spark = new ExtentSparkReporter(Path.Combine(reportsFolder, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html"));
        _extent = new ExtentReports();
        _extent.AttachReporter(spark);

        Log.Information("Test run started. Browser={Browser}, Headless={Headless}", settings.Browser, settings.Headless);
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        var settings = ConfigurationReader.Settings;
        Log.Information("Starting scenario: {Scenario}", _scenarioContext.ScenarioInfo.Title);

        _test = _extent?.CreateTest(_scenarioContext.ScenarioInfo.Title);
        _driver = DriverFactory.Create(settings.Browser, settings.Headless, settings.PageLoadTimeoutSeconds);

        // Makes IWebDriver injectable into step definition constructors
        _container.RegisterInstanceAs<IWebDriver>(_driver);
    }

    [AfterStep]
    public void AfterStep()
    {
        var stepText = _scenarioContext.StepContext.StepInfo.Text;

        if (_scenarioContext.TestError == null)
        {
            _test?.Pass(stepText);
            Log.Debug("PASS: {Step}", stepText);
            return;
        }

        Log.Error(_scenarioContext.TestError, "FAIL: {Step}", stepText);

        if (_driver != null)
        {
            var path = ScreenshotHelper.Capture(_driver, _scenarioContext.ScenarioInfo.Title);
            _test?.Fail(_scenarioContext.TestError.Message,
                MediaEntityBuilder.CreateScreenCaptureFromPath(path).Build());
        }
    }

    [AfterScenario]
    public void AfterScenario()
    {
        Log.Information("Finished scenario: {Scenario}", _scenarioContext.ScenarioInfo.Title);
        _driver?.Quit();
        _driver?.Dispose();
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        _extent?.Flush();
        Log.Information("Test run finished.");
        Log.CloseAndFlush();
    }
}

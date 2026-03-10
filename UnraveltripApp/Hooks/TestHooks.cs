using Microsoft.Playwright;
using Reqnroll;
using UnravelTripAutomationFramework.Drivers;

namespace UnravelTripAutomationFramework.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly BrowserDriver _browserDriver;
        private readonly ScenarioContext _scenarioContext;

        public TestHooks(BrowserDriver browserDriver, ScenarioContext scenarioContext)
        {
            _browserDriver = browserDriver;
            _scenarioContext = scenarioContext;
        }

        [BeforeScenario]
        public async Task BeforeScenario()
        {
            // Skip browser launch for API tests
            if (_scenarioContext.ScenarioInfo.Tags.Contains("api"))
                return;

            await _browserDriver.InitializeAsync();
        }

        [AfterScenario]
        public async Task AfterScenario()
        {
            // Skip for API tests
            if (_scenarioContext.ScenarioInfo.Tags.Contains("api"))
                return;

            if (_scenarioContext.TestError != null)
                await _browserDriver.TakeScreenshotAsync(_scenarioContext.ScenarioInfo.Title);

            await _browserDriver.DisposeAsync();
        }
    }
}
using NUnit.Framework;
using Reqnroll;
using UnravelTripAutomationFramework.Configuration;
using UnravelTripAutomationFramework.Drivers;
using UnravelTripAutomationFramework.Pages;

namespace UnravelTripAutomationFramework.Steps
{
    [Binding]
    public class AutomationPageSteps
    {
        private readonly BrowserDriver _browserDriver;
        private readonly TestSettings _settings;
        private AutomationPage _automationPage = null!;

        public AutomationPageSteps(BrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
            _settings = ConfigurationManager.GetSettings();
        }

        [When("I click the Automation link")]
        public async Task WhenIClickTheAutomationLink()
        {
            var automationLink = _browserDriver.Page.GetByRole(
                Microsoft.Playwright.AriaRole.Link, new() { Name = "Automation" });
            await automationLink.ClickAsync();
            await _browserDriver.Page.WaitForLoadStateAsync(
                Microsoft.Playwright.LoadState.NetworkIdle);
            _automationPage = new AutomationPage(_browserDriver.Page, _settings.BaseUrl);
        }

        [Then("I should be on the automation page")]
        public async Task ThenIShouldBeOnTheAutomationPage()
        {
            var isVisible = await _automationPage.IsPageHeadingVisibleAsync();
            Assert.That(isVisible, Is.True, "Automation page heading should be visible");
        }

        [Then("I enter today's date in the date field")]
        public async Task ThenIEnterTodaysDateInTheDateField()
        {
            var today = DateTime.Today.ToString("yyyy-MM-dd");
            await _automationPage.EnterDateAsync(today);
        }

        [Then("I select the C# radio button")]
        public async Task ThenISelectTheCSharpRadioButton()
        {
            await _automationPage.SelectCSharpAsync();
        }

        [Then("I select Red from the colour options")]
        public async Task ThenISelectRedFromTheColourOptions()
        {
            await _automationPage.SelectColourAsync("red");
        }

        [Then("I fill in the contact form with valid details")]
        public async Task ThenIFillInTheContactFormWithValidDetails()
        {
            await _automationPage.FillContactFormAsync(
                 name: "Sunil Test",
                 email: "sunil.test@example.com",
                 phone: "0412345678",
                 hearAboutUs: "Search engine",
                 otherDetails: "This is an automated test submission"
            );
        }

        [Then("I select a course from the dropdown")]
        public async Task ThenISelectACourseFromTheDropdown()
        {
            await _automationPage.SelectCourseAsync("Full Stack Developer");
        }

        [Then("I move the slider")]
        public async Task ThenIMoveTheSlider()
        {
            await _automationPage.SetSliderValueAsync(75);
        }

        [Then("I click the last submit button")]
        public async Task ThenIClickTheLastSubmitButton()
        {
            await _automationPage.SubmitSliderFormAsync();
        }
    }
}
using NUnit.Framework;
using Reqnroll;
using UnravelTripAutomationFramework.Configuration;
using UnravelTripAutomationFramework.Drivers;
using UnravelTripAutomationFramework.Pages;

namespace UnravelTripAutomationFramework.Steps
{
    [Binding]
    public class DestinationsSteps
    {
        private readonly BrowserDriver _browserDriver;
        private readonly TestSettings _settings;
        private DestinationsPage _destinationsPage = null!;

        public DestinationsSteps(BrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
            _settings = ConfigurationManager.GetSettings();
        }

        [Given("I navigate to the destinations page")]
        public async Task GivenINavigateToTheDestinationsPage()
        {
            _destinationsPage = new DestinationsPage(_browserDriver.Page, _settings.BaseUrl);
            await _destinationsPage.NavigateToAsync();
        }

        [Then("the destinations page heading should be visible")]
        public async Task ThenTheDestinationsPageHeadingShouldBeVisible()
        {
            var isVisible = await _destinationsPage.IsPageHeadingVisibleAsync();
            Assert.That(isVisible, Is.True, "Destinations page heading should be visible");
        }

        [Then("the destination cards should be displayed")]
        public async Task ThenTheDestinationCardsShouldBeDisplayed()
        {
            var count = await _destinationsPage.GetDestinationCardCountAsync();
            Assert.That(count, Is.GreaterThan(0), "At least one destination card should be visible");
        }

        [Then("the North America link should be visible")]
        public async Task ThenTheNorthAmericaLinkShouldBeVisible()
        {
            var isVisible = await _destinationsPage.IsNorthAmericaLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "North America link should be visible");
        }

        [Then("the Europe link should be visible")]
        public async Task ThenTheEuropeLinkShouldBeVisible()
        {
            var isVisible = await _destinationsPage.IsEuropeLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "Europe link should be visible");
        }

        [Then("the Asia link should be visible")]
        public async Task ThenTheAsiaLinkShouldBeVisible()
        {
            var isVisible = await _destinationsPage.IsAsiaLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "Asia link should be visible");
        }

        [When("I click the North America destination")]
        public async Task WhenIClickTheNorthAmericaDestination()
        {
            await _destinationsPage.ClickNorthAmericaAsync();
        }

        [When("I click the Europe destination")]
        public async Task WhenIClickTheEuropeDestination()
        {
            await _destinationsPage.ClickEuropeAsync();
        }

        [Then("the destinations footer should be visible")]
        public async Task ThenTheDestinationsFooterShouldBeVisible()
        {
            var isVisible = await _destinationsPage.IsFooterVisibleAsync();
            Assert.That(isVisible, Is.True, "Footer should be visible on destinations page");
        }
    }
}
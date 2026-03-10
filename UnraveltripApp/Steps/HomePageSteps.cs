using NUnit.Framework;
using Reqnroll;
using UnravelTripAutomationFramework.Configuration;
using UnravelTripAutomationFramework.Drivers;
using UnravelTripAutomationFramework.Pages;

namespace UnravelTripAutomationFramework.Steps
{
    [Binding]
    public class HomePageSteps
    {
        private readonly BrowserDriver _browserDriver;
        private readonly TestSettings _settings;
        private HomePage _homePage = null!;

        public HomePageSteps(BrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
            _settings = ConfigurationManager.GetSettings();
        }

        [Given("I navigate to the home page")]
        public async Task GivenINavigateToTheHomePage()
        {
            _homePage = new HomePage(_browserDriver.Page, _settings.BaseUrl);
            await _homePage.NavigateToAsync();
        }

        [Then("the page title should not be empty")]
        public async Task ThenThePageTitleShouldNotBeEmpty()
        {
            var title = await _homePage.GetPageTitleAsync();
            Assert.That(title, Is.Not.Empty, "Page title should not be empty");
        }

        [Then("the navigation menu should be visible")]
        public async Task ThenTheNavigationMenuShouldBeVisible()
        {
            var isVisible = await _homePage.IsNavigationMenuVisibleAsync();
            Assert.That(isVisible, Is.True, "Navigation menu should be visible");
        }

        [Then("the site logo should be visible")]
        public async Task ThenTheSiteLogoShouldBeVisible()
        {
            var isVisible = await _homePage.IsSiteLogoVisibleAsync();
            Assert.That(isVisible, Is.True, "Site logo should be visible");
        }

        [Then("the footer should be visible")]
        public async Task ThenTheFooterShouldBeVisible()
        {
            var isVisible = await _homePage.IsFooterVisibleAsync();
            Assert.That(isVisible, Is.True, "Footer should be visible");
        }

        [Then("the newsletter section should be visible")]
        public async Task ThenTheNewsletterSectionShouldBeVisible()
        {
            var isVisible = await _homePage.IsNewsletterSectionVisibleAsync();
            Assert.That(isVisible, Is.True, "Newsletter section should be visible");
        }

        [When("I click the Destinations link")]
        public async Task WhenIClickTheDestinationsLink()
        {
            await _homePage.ClickDestinationsLinkAsync();
        }

        [When("I click the About Me link")]
        public async Task WhenIClickTheAboutMeLink()
        {
            await _homePage.ClickAboutMeLinkAsync();
        }
    }
}
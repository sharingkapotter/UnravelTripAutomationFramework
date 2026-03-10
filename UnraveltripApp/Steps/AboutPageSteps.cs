using NUnit.Framework;
using Reqnroll;
using UnravelTripAutomationFramework.Configuration;
using UnravelTripAutomationFramework.Drivers;
using UnravelTripAutomationFramework.Pages;

namespace UnravelTripAutomationFramework.Steps
{
    [Binding]
    public class AboutPageSteps
    {
        private readonly BrowserDriver _browserDriver;
        private readonly TestSettings _settings;
        private AboutPage _aboutPage = null!;

        public AboutPageSteps(BrowserDriver browserDriver)
        {
            _browserDriver = browserDriver;
            _settings = ConfigurationManager.GetSettings();
        }

        [Given("I navigate to the about me page")]
        public async Task GivenINavigateToTheAboutMePage()
        {
            _aboutPage = new AboutPage(_browserDriver.Page, _settings.BaseUrl);
            await _aboutPage.NavigateToAsync();
        }

        [Then("the about me page heading should be visible")]
        public async Task ThenTheAboutMePageHeadingShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsPageHeadingVisibleAsync();
            Assert.That(isVisible, Is.True, "About Me page heading should be visible");
        }

        [Then("the profile image should be visible")]
        public async Task ThenTheProfileImageShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsProfileImageVisibleAsync();
            Assert.That(isVisible, Is.True, "Profile image should be visible");
        }

        [Then("the about me text should be visible")]
        public async Task ThenTheAboutMeTextShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsAboutMeTextVisibleAsync();
            Assert.That(isVisible, Is.True, "About Me text should be visible");
        }

        [Then("the Instagram link should be visible")]
        public async Task ThenTheInstagramLinkShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsInstagramLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "Instagram link should be visible");
        }

        [Then("the TikTok link should be visible")]
        public async Task ThenTheTikTokLinkShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsTikTokLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "TikTok link should be visible");
        }

        [Then("the Twitter link should be visible")]
        public async Task ThenTheTwitterLinkShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsTwitterLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "Twitter link should be visible");
        }

        [Then("the YouTube link should be visible")]
        public async Task ThenTheYouTubeLinkShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsYouTubeLinkVisibleAsync();
            Assert.That(isVisible, Is.True, "YouTube link should be visible");
        }

        [Then("the about me footer should be visible")]
        public async Task ThenTheAboutMeFooterShouldBeVisible()
        {
            var isVisible = await _aboutPage.IsFooterVisibleAsync();
            Assert.That(isVisible, Is.True, "Footer should be visible on About Me page");
        }
    }
}
using Microsoft.Playwright;

namespace UnravelTripAutomationFramework.Pages
{
    public class HomePage : BasePage
    {
        // ── LOCATORS ──
        // These are specific to unraveltrip.com based on its HTML structure
        private ILocator NavigationMenu => Page.Locator(".main-navigation, nav, .site-navigation");
        private ILocator SiteLogo => Page.Locator(".custom-logo-link, .site-branding img");
        private ILocator HeroSection => Page.Locator(".wp-block-cover, .hero, .wp-block-image");
        private ILocator FooterElement => Page.Locator("footer, .site-footer");
        private ILocator DestinationsLink => Page.Locator("a[href*='travel-destinations']");
        private ILocator AboutMeLink => Page.Locator("a[href*='about-me']");
        private ILocator NewsletterInput => Page.Locator("#subscribe-field");
        private ILocator NewsletterButton => Page.Locator("button:has-text('Subscribe'), input[value='Subscribe']");

        public HomePage(IPage page, string baseUrl) : base(page, baseUrl) { }

        // ── ACTIONS ──

        public async Task NavigateToAsync()
        {
            await Page.GotoAsync(BaseUrl);
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsNavigationMenuVisibleAsync()
        {
            return await NavigationMenu.IsVisibleAsync();
        }

        public async Task<bool> IsSiteLogoVisibleAsync()
        {
            return await SiteLogo.IsVisibleAsync();
        }

        public async Task<bool> IsHeroSectionVisibleAsync()
        {
            return await HeroSection.IsVisibleAsync();
        }

        public async Task<bool> IsFooterVisibleAsync()
        {
            return await FooterElement.IsVisibleAsync();
        }

        public async Task ClickDestinationsLinkAsync()
        {
            await DestinationsLink.First.ClickAsync();
            await WaitForPageLoadAsync();
        }

        public async Task ClickAboutMeLinkAsync()
        {
            await AboutMeLink.First.ClickAsync();
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsNewsletterSectionVisibleAsync()
        {
            return await NewsletterInput.IsVisibleAsync();
        }
    }
}
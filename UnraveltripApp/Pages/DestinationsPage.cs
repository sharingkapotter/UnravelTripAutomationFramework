using Microsoft.Playwright;

namespace UnravelTripAutomationFramework.Pages
{
    public class DestinationsPage : BasePage
    {
        // ── LOCATORS ──
        // Specific to unraveltrip.com/travel-destinations/
        private ILocator PageHeading => Page.GetByRole(AriaRole.Heading, new() { Name = "Travel Destinations" });
        private ILocator DestinationCards => Page.Locator("a img, .wp-block-image, figure");
        private ILocator NorthAmericaLink => Page.Locator("a[href*='places']");
        private ILocator EuropeLink => Page.Locator("a[href*='europe']");
        private ILocator AsiaLink => Page.Locator("a[href*='asia'], a[href*='1014']");
        private ILocator FooterElement => Page.Locator("footer, .site-footer");

        public DestinationsPage(IPage page, string baseUrl) : base(page, baseUrl) { }

        // ── ACTIONS ──

        public async Task NavigateToAsync()
        {
            await Page.GotoAsync($"{BaseUrl}/travel-destinations/");
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsPageHeadingVisibleAsync()
        {
            return await PageHeading.IsVisibleAsync();
        }

        public async Task<int> GetDestinationCardCountAsync()
        {
            return await DestinationCards.CountAsync();
        }

        public async Task<bool> IsNorthAmericaLinkVisibleAsync()
        {
            return await NorthAmericaLink.IsVisibleAsync();
        }

        public async Task<bool> IsEuropeLinkVisibleAsync()
        {
            return await EuropeLink.IsVisibleAsync();
        }

        public async Task<bool> IsAsiaLinkVisibleAsync()
        {
            return await AsiaLink.IsVisibleAsync();
        }

        public async Task ClickNorthAmericaAsync()
        {
            await NorthAmericaLink.ClickAsync();
            await WaitForPageLoadAsync();
        }

        public async Task ClickEuropeAsync()
        {
            await EuropeLink.ClickAsync();
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsFooterVisibleAsync()
        {
            return await FooterElement.IsVisibleAsync();
        }
    }
}
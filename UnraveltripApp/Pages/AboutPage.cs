using Microsoft.Playwright;

namespace UnravelTripAutomationFramework.Pages
{
    public class AboutPage : BasePage
    {
        // ── LOCATORS ──
        // Specific to unraveltrip.com/about-me/
        private ILocator PageHeading => Page.Locator("h2:has-text('About Me'), h1:has-text('About Me')");
        private ILocator ProfileImage => Page.Locator("img[src*='mainprofile'], img[src*='profile']");
        private ILocator AboutMeText => Page.Locator(".entry-content p, .wp-block-paragraph");
        private ILocator InstagramLink => Page.Locator("a[href*='instagram']");
        private ILocator TikTokLink => Page.Locator("a[href*='tiktok']");
        private ILocator TwitterLink => Page.Locator("a[href*='twitter']");
        private ILocator YouTubeLink => Page.Locator("a[href*='youtube']");
        private ILocator FooterElement => Page.Locator("footer, .site-footer");

        public AboutPage(IPage page, string baseUrl) : base(page, baseUrl) { }

        // ── ACTIONS ──

        public async Task NavigateToAsync()
        {
            await Page.GotoAsync($"{BaseUrl}/about-me/");
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsPageHeadingVisibleAsync()
        {
            return await PageHeading.IsVisibleAsync();
        }

        public async Task<bool> IsProfileImageVisibleAsync()
        {
            return await ProfileImage.IsVisibleAsync();
        }

        public async Task<bool> IsAboutMeTextVisibleAsync()
        {
            return await AboutMeText.First.IsVisibleAsync();
        }

        public async Task<bool> IsInstagramLinkVisibleAsync()
        {
            return await InstagramLink.IsVisibleAsync();
        }

        public async Task<bool> IsTikTokLinkVisibleAsync()
        {
            return await TikTokLink.IsVisibleAsync();
        }

        public async Task<bool> IsTwitterLinkVisibleAsync()
        {
            return await TwitterLink.IsVisibleAsync();
        }

        public async Task<bool> IsYouTubeLinkVisibleAsync()
        {
            return await YouTubeLink.IsVisibleAsync();
        }

        public async Task<bool> IsFooterVisibleAsync()
        {
            return await FooterElement.IsVisibleAsync();
        }

        public async Task<string> GetAboutMeTextAsync()
        {
            return await AboutMeText.First.InnerTextAsync();
        }
    }
}
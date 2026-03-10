using Microsoft.Playwright;

namespace UnravelTripAutomationFramework.Pages
{
    public abstract class BasePage
    {
        protected readonly IPage Page;
        protected readonly string BaseUrl;

        protected BasePage(IPage page, string baseUrl)
        {
            Page = page;
            BaseUrl = baseUrl;
        }

        protected async Task WaitForPageLoadAsync()
        {
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<string> GetPageTitleAsync()
        {
            return await Page.TitleAsync();
        }

        public string GetCurrentUrl()
        {
            return Page.Url;
        }
    }
}
using Microsoft.Playwright;

namespace UnravelTripAutomationFramework.Pages
{
    public class AutomationPage : BasePage
    {
        // ── LOCATORS ──

        // Page Heading
        private ILocator PageHeading => Page.GetByRole(AriaRole.Heading, new() { Name = "Automation" });

        // Form 1 - Date Input
private ILocator DateInput => Page.Locator("input[placeholder='Date (YYYY-MM-DD)'], input[id*='date'], input[name*='date']").First;

        // Form 2 - C# Checkbox
        private ILocator CSharpCheckbox => Page.Locator("#g1831-1-c");

        // Form 3 - Colour Radio Buttons
        private ILocator RedRadio => Page.Locator("#g1831-2-chooseoneoption-1-Red");
        private ILocator GreenRadio => Page.Locator("#g1831-2-chooseoneoption-1-Green");
        private ILocator OrangeRadio => Page.Locator("#g1831-2-chooseoneoption-1-Orange");

        // Form 4 - Contact Form
        private ILocator NameInput => Page.Locator("#g1831-3-name");
        private ILocator EmailInput => Page.Locator("#g1831-3-email");
        private ILocator PhoneInput => Page.Locator("input[id*='phone'], input[name*='phone']").First;
        private ILocator HearAboutUsDropdown => Page.Locator("select#g1831-4");
        private ILocator OtherDetailsInput => Page.Locator("textarea[id*='g1831'], textarea[name*='g1831']").First; 
        private ILocator SendButton => Page.GetByRole(AriaRole.Button, new() { Name = "Send" });

        // Form 5 - Course Dropdown
        private ILocator CourseDropdown => Page.Locator("select").Nth(1);

        // Form 6 - Slider
        private ILocator SliderInput => Page.Locator("#g1831-5-slider");
        private ILocator LastSubmitButton => Page.GetByRole(AriaRole.Button, new() { Name = "Submit" }).Last;

        public AutomationPage(IPage page, string baseUrl) : base(page, baseUrl) { }

        // ── ACTIONS ──

        public async Task NavigateToAsync()
        {
            await Page.GotoAsync($"{BaseUrl}/automation/");
            await WaitForPageLoadAsync();
        }

        public async Task<bool> IsPageHeadingVisibleAsync()
        {
            return await PageHeading.IsVisibleAsync();
        }

        // Form 1 - Date
        public async Task EnterDateAsync(string date)
        {
            await DateInput.FillAsync(date);
            await Page.WaitForTimeoutAsync(500);
            await DateInput.PressAsync("Tab");
            await Page.WaitForTimeoutAsync(500);
            await PageHeading.ClickAsync();
            await Page.WaitForTimeoutAsync(500);
        }

        // Form 2 - C# Checkbox
        public async Task SelectCSharpAsync()
        {
            await CSharpCheckbox.ClickAsync();
        }

        // Form 3 - Colour
        public async Task SelectColourAsync(string colour)
        {
            switch (colour.ToLower())
            {
                case "red": await RedRadio.ClickAsync(); break;
                case "green": await GreenRadio.ClickAsync(); break;
                case "orange": await OrangeRadio.ClickAsync(); break;
            }
        }

        // Form 4 - Contact Form
        public async Task FillContactFormAsync(string name, string email, string phone, string hearAboutUs, string otherDetails)
        {
            await NameInput.FillAsync(name);
            await EmailInput.FillAsync(email);
            await PhoneInput.FillAsync(phone);
            await HearAboutUsDropdown.ScrollIntoViewIfNeededAsync();
            await Page.WaitForTimeoutAsync(300);
            await HearAboutUsDropdown.SelectOptionAsync(new SelectOptionValue { Index = 1 });
            await OtherDetailsInput.FillAsync(otherDetails);
        }
        public async Task SubmitContactFormAsync()
        {   
            await SendButton.ClickAsync();
        }

        // Form 5 - Course Dropdown
        public async Task SelectCourseAsync(string course)
        {
            await CourseDropdown.SelectOptionAsync(course);
        }

        // Form 6 - Slider
        public async Task SetSliderValueAsync(int value)
        {
            await SliderInput.FillAsync(value.ToString());
        }

        // Final Submit
        public async Task SubmitSliderFormAsync()
        {
            await LastSubmitButton.ClickAsync();
        }

        // Success Message
        public async Task<bool> IsSuccessMessageVisibleAsync()
        {
            return await SuccessMessage.IsVisibleAsync();
        }

        private ILocator SuccessMessage => Page.GetByText("Thank you for your response");
    }
}
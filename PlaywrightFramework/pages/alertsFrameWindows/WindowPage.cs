using PlaywrightFramework.elementsPage.alertsFrameWindows;
using PlaywrightFramework.helpMethods;
using System;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.pages.alertsFrameWindows
{
    public class WindowPage : CommonPage
    {
        public WindowPage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/browser-windows");
        }

        public async Task DealWithSingleTab()
        {
            Page = await WindowMethods.GetNewTabWindowAsync(WindowPageElements.NEWTAB_LOCATOR);
            Console.WriteLine(await Page.Locator(WindowPageElements.SAMPLEMESSAGE_LOCATOR).TextContentAsync());
            await WindowMethods.CloseCurrentTabWindowAsync();
        }

        public async Task DealWithSingleWindow()
        {
            Page = await WindowMethods.GetNewTabWindowAsync(WindowPageElements.NEWWINDOW_LOCATOR);
            Console.WriteLine(await Page.Locator(WindowPageElements.SAMPLEMESSAGE_LOCATOR).TextContentAsync());
            await WindowMethods.CloseCurrentTabWindowAsync();
        }
    }
}

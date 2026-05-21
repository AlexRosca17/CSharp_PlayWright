using Microsoft.Playwright;
using PlaywrightFramework.loggerUtility;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.sharedData
{
    public class SharedData
    {
        public IPage Page { get; private set; }

        public async Task SetupAsync()
        {
            //powershell cd project/bin/debug
            //.\playwright.ps1 install

            var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false // Set headless to false
            });

            var context = await browser.NewContextAsync();
            context.SetDefaultNavigationTimeout(10000);

            Page = await context.NewPageAsync();

            await Page.GotoAsync("https://demoqa.com/");

            await LoggerUtility.Info("The browser is opened with success");
        }

        public async Task Teardown()
        {
            await Page.CloseAsync();

            await LoggerUtility.Info("The browser is closed with success");
        }
    }
}

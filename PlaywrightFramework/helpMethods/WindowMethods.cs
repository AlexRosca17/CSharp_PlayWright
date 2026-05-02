using System;
using System.Linq;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.helpMethods
{
    public class WindowMethods
    {
        public IPage Page { get; private set; }

        public WindowMethods(IPage page)
        {
            Page = page;
        }

        public async Task<IPage> GetNewTabWindowAsync(string locator)
        {
            // Click on the locator, which opens a new tab
            await Page.Locator(locator).ClickAsync();

            // Wait for a new page to be created in the context
            var tabWindow = await Page.Context.WaitForPageAsync();

            // Wait for the new page to load
            await tabWindow.WaitForLoadStateAsync();

            // Print the title of the new page
            Console.WriteLine(tabWindow.TitleAsync());

            return tabWindow;
        }

        public async Task CloseCurrentTabWindowAsync()
        {
            // Get all pages in the context
            var pages = Page.Context.Pages.ToList();

            // Close the last page in the list (current tab)
            var lastPage = pages.LastOrDefault();
            if (lastPage != null)
            {
                // Use await to asynchronously close the page
                await lastPage.CloseAsync();
            }
            else
            {
                // Handle the case where there are no pages to close (if necessary)
                Console.WriteLine("No pages to close.");
            }
        }
    }
}

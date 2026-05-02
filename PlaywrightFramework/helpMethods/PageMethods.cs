using PuppeteerSharp;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.helpMethods
{
    public class PageMethods
    {
        public IPage Page { get; private set; }

        public PageMethods(IPage page)
        {
            Page = page;
        }

        public async Task WaitTitlePage(string title)
        {
            await Page.WaitForFunctionAsync($"document.title === '{title}'", new WaitForFunctionOptions { Timeout = 5000 });
        }

        public async Task WaitForUrlContainsAsync(string substring)
        {
            await Page.WaitForFunctionAsync(
                    $"() => window.location.href.includes('{substring}')",
                    new WaitForFunctionOptions { Timeout = 5000 }
                );
        }

        public async Task<string> GetPageTitle()
        {
            return await Page.TitleAsync();
        }

        public async Task WaitTimePage(int time)
        {
            await Page.WaitForTimeoutAsync(time);
        }
    }
}

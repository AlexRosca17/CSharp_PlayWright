using Microsoft.Playwright;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.helpMethods
{
    public class ElementMethods
    {
        public IPage Page { get; private set; }

        public ElementMethods(IPage page)
        {
            Page = page;
        }

        public async Task<List<ILocator>> GetListOfElements(string locator)
        {
            return (await Page.Locator(locator).AllAsync()).ToList();
        }

        public async Task ClickElement(ILocator locator)
        {
            await WaitVisibleElementAsync(locator);
            await locator.ClickAsync();
        }

        public async Task ClickElement(string locator)
        {
            await WaitVisibleElementAsync(locator);
            await Page.Locator(locator).ClickAsync();
        }

        public async Task ClickJSElement(string locator)
        {
            await WaitVisibleElementAsync(locator);
            var element = await Page.QuerySelectorAsync(locator);
            await Page.EvaluateAsync("element => element.click()", element);
        }

        public async Task ScrollIntoElement(string locator)
        {
            await WaitVisibleElementAsync(locator);
            var element = await Page.QuerySelectorAsync(locator);
            await element.ScrollIntoViewIfNeededAsync();
        }

        public async Task WaitVisibleElementAsync(string locator)
        {
            await Page.WaitForLoadStateAsync();
            await Page.Locator(locator).IsVisibleAsync(new LocatorIsVisibleOptions());
        }

        public async Task WaitVisibleElementAsync(ILocator locator)
        {
            await Page.WaitForLoadStateAsync();
            await locator.IsVisibleAsync(new LocatorIsVisibleOptions());
        }

        public async Task FillElement(string locator, string value, [Optional] string keyboard)
        {
            await WaitVisibleElementAsync(locator);
            await Page.Locator(locator).FillAsync(value);
            if (keyboard != null)
            {
                await Page.Locator(locator).PressAsync(keyboard);
            }
        }
    }
}

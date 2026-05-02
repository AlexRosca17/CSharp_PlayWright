using Microsoft.Playwright;
using PuppeteerSharp;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.helpMethods
{
    public class FrameMethods
    {
        public IPage Page { get; private set; }

        public FrameMethods(IPage page)
        {
            Page = page;
        }

        public async Task<IFrameLocator> GetFocusSpecificIFrameAsync(string frame)
        {
            return await Task.Run(() => Page.FrameLocator(frame));
        }

        public async Task MoveToParentFrameAsync()
        {
            await Page.MainFrame.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        }
    }
}

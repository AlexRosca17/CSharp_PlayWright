using Microsoft.Playwright;
using PlaywrightFramework.elementsPage.alertsFrameWindows;
using PlaywrightFramework.loggerUtility;
using System;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages.alertsFrameWindows
{
    public class FramePage : CommonPage
    {
        public FramePage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/frames");
        }

        public async Task DealWithIFrameProcess()
        {
            IFrameLocator frame = await FrameMethods.GetFocusSpecificIFrameAsync(FramePageElements.FIRSTIFRAME_LOCATOR);
            await LoggerUtility.Info("The user moves the focus on FIRSTIFRAME_LOCATOR frame");
            Console.WriteLine(await frame.Locator(FramePageElements.SAMPLEHEADING_LOCATOR).TextContentAsync());

            await FrameMethods.MoveToParentFrameAsync();
            await LoggerUtility.Info("The user moves the focus on parent frame");

            frame = await FrameMethods.GetFocusSpecificIFrameAsync(FramePageElements.SECONDIFRAME_LOCATOR);
            await LoggerUtility.Info("The user moves the focus on SECONDIFRAME_LOCATOR frame");
            Console.WriteLine(await frame.Locator(FramePageElements.SAMPLEHEADING_LOCATOR).TextContentAsync());
        }
    }
}

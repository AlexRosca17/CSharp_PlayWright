using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightFramework.pages.alertsFrameWindows
{
    public class AlertsFrameWindowPage : CommonPage
    {
        public AlertsFrameWindowPage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/alertsWindows");
        }
    }
}

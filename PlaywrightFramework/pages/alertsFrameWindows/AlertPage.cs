using PlaywrightFramework.elementsPage.alertsFrameWindows;
using PlaywrightFramework.helpMethods;
using PlaywrightFramework.loggerUtility;
using PlaywrightFramework.objectData.objects;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.pages.alertsFrameWindows
{
    public class AlertPage : CommonPage
    {
        public AlertPage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/alerts");
        }

        public async Task DealAlertOkProcess()
        {
            await AlertMethods.AcceptAlertAsync();
            await LoggerUtility.Info($"The user deals with alertOk process");

            await ElementMethods.ClickElement(AlertPageElements.ALERTOK_LOCATOR);
            await LoggerUtility.Info($"The user clicks on ALERTOK_LOCATOR element");
        }

        public async Task DealAlertDelayProcess()
        {
            await AlertMethods.AcceptAlertAsync();
            await ElementMethods.ClickElement(AlertPageElements.ALERTDELAY_LOCATOR);
            await PageMethods.WaitTimePage(5000);
        }

        public async Task DealAlertOkCancelProcess()
        {
            await AlertMethods.DismissAlertAsync();
            await ElementMethods.ClickElement(AlertPageElements.ALERTOKCANCEL_LOCATOR);
        }

        public async Task DealAlertValue(AlertObject alertObject)
        {
            await AlertMethods.FillAlertAsync(alertObject.AlertValue);
            await ElementMethods.ClickElement(AlertPageElements.ALERTVALUE_LOCATOR);
        }
    }
}

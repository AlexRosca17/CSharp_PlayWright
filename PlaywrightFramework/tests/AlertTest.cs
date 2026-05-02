using NUnit.Framework;
using PlaywrightFramework.objectData.objects;
using PlaywrightFramework.pages;
using PlaywrightFramework.pages.alertsFrameWindows;
using PlaywrightFramework.reportUtility;
using PlaywrightFramework.sharedData;
using System.Threading.Tasks;

namespace PlaywrightFramework.tests
{
    public class AlertTest : Hooks
    {
        [Test]
        public async Task AlertMethod()
        {
            AlertObject alertObject = await InputObject.GetSpecificObjectAsync<AlertObject>();

            HomePage homePage = await new HomePage(Page).GetAsync<HomePage>();
            await homePage.EnterSpecificMenu(MenuPageType.MENU_ALERTSFRAMEWINDOW);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.MENU_ALERTSFRAMEWINDOW} menu page");

            AlertsFrameWindowPage alertsFrameWindowPage = await new AlertsFrameWindowPage(Page).GetAsync<AlertsFrameWindowPage>();
            await alertsFrameWindowPage.EnterSpecificSubMenu(MenuPageType.SUB_MENU_ALERTS);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.SUB_MENU_ALERTS} subMenu page");

            AlertPage alertPage = await new AlertPage(Page).GetAsync<AlertPage>();
            await alertPage.DealAlertOkProcess();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user interacts with an alert by clicking on OK button");

            await alertPage.DealAlertOkCancelProcess();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user interacts with an alert by clicking on Cancel button");

            await alertPage.DealAlertValue(alertObject);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user interacts with an alert by filling a desire value and presses the OK button");

            await alertPage.DealAlertDelayProcess();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user interacts with an alert by waiting 5 seconds and presses the OK button");
        }
    }
}

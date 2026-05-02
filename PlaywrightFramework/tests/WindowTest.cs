using NUnit.Framework;
using PlaywrightFramework.pages.alertsFrameWindows;
using PlaywrightFramework.pages;
using PlaywrightFramework.sharedData;
using System.Threading.Tasks;
using PlaywrightFramework.reportUtility;

namespace PlaywrightFramework.tests
{
    public class WindowTest : Hooks
    {
        [Test]
        public async Task WindowMethod()
        {
            HomePage homePage = await new HomePage(Page).GetAsync<HomePage>();
            await homePage.EnterSpecificMenu(MenuPageType.MENU_ALERTSFRAMEWINDOW);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.MENU_ALERTSFRAMEWINDOW} menu page");


            AlertsFrameWindowPage alertsFrameWindowPage = await new AlertsFrameWindowPage(Page).GetAsync<AlertsFrameWindowPage>();
            await alertsFrameWindowPage.EnterSpecificSubMenu(MenuPageType.SUB_MENU_WINDOWS);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.SUB_MENU_WINDOWS} subMenu page");


            WindowPage windowPage = await new WindowPage(Page).GetAsync<WindowPage>();
            await windowPage.DealWithSingleTab();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user deals the process with a single tab opened");

            await windowPage.DealWithSingleWindow();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user deals the process with a single window opened");

        }
    }
}

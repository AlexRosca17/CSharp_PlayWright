using NUnit.Framework;
using PlaywrightFramework.pages;
using PlaywrightFramework.pages.alertsFrameWindows;
using PlaywrightFramework.reportUtility;
using PlaywrightFramework.sharedData;
using System.Threading.Tasks;

namespace PlaywrightFramework.tests
{
    public class FrameTest : Hooks
    {
        [Test]
        public async Task FrameMethod()
        {
            HomePage homePage = await new HomePage(Page).GetAsync<HomePage>();
            await homePage.EnterSpecificMenu(MenuPageType.MENU_ALERTSFRAMEWINDOW);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.MENU_ALERTSFRAMEWINDOW} menu page");


            AlertsFrameWindowPage alertsFrameWindowPage = await new AlertsFrameWindowPage(Page).GetAsync<AlertsFrameWindowPage>();
            await alertsFrameWindowPage.EnterSpecificSubMenu(MenuPageType.SUB_MENU_FRAMES);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.SUB_MENU_FRAMES} subMenu page");


            FramePage framePage = await new FramePage(Page).GetAsync<FramePage>();
            await framePage.DealWithIFrameProcess();
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user deals with process for interacting with an iframe");
        }
    }
}

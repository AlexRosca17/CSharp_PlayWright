using NUnit.Framework;
using PlaywrightFramework.objectData;
using PlaywrightFramework.objectData.objects;
using PlaywrightFramework.pages;
using PlaywrightFramework.pages.forms;
using PlaywrightFramework.reportUtility;
using PlaywrightFramework.sharedData;
using System.Threading.Tasks;

namespace PlaywrightFramework.tests
{
    public class PracticeFormTest : Hooks
    {
        [Test]
        public async Task PracticeMethod()
        {
            PracticeFormObject practiceFormObject = await InputObject.GetSpecificObjectAsync<PracticeFormObject>();

            HomePage homePage = await new HomePage(Page).GetAsync<HomePage>();
            await homePage.EnterSpecificMenu(MenuPageType.MENU_FORMS);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.MENU_ALERTSFRAMEWINDOW} menu page");


            FormsPage formsPage = await new FormsPage(Page).GetAsync<FormsPage>();
            await formsPage.EnterSpecificSubMenu(MenuPageType.SUB_MENU_PRACTICEFORM);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user goes to {MenuPageType.SUB_MENU_PRACTICEFORM} subMenu page");


            PracticeFormPage practiceFormPage = await new PracticeFormPage(Page).GetAsync<PracticeFormPage>();
            await practiceFormPage.FillPracticeForm(practiceFormObject);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user fills the entire form using valid values for all the fields");

            await practiceFormPage.ValidatePracticeForm(practiceFormObject);
            await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_PASS, $"The user validates the entire form based on the values entered in previous step");
        }
    }
}

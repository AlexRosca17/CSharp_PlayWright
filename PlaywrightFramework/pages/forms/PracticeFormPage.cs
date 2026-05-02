using NUnit.Framework;
using PlaywrightFramework.elementsPage.forms;
using PlaywrightFramework.helpMethods;
using PlaywrightFramework.objectData.objects;
using System.Threading.Tasks;
using IPage = Microsoft.Playwright.IPage;

namespace PlaywrightFramework.pages.forms
{
    public class PracticeFormPage : CommonPage
    {
        public PracticeFormPage(IPage page) : base(page)
        {
        }

        public override async Task IsLoadedAsync()
        {
            await PageMethods.WaitForUrlContainsAsync("/automation-practice-form");
        }

        public async Task FillPracticeForm(PracticeFormObject practiceFormObject)
        {
            await ElementMethods.FillElement(PracticeFormPageElements.FIRST_NAME_LOCATOR, practiceFormObject.FirstName);
            await ElementMethods.FillElement(PracticeFormPageElements.LAST_NAME_LOCATOR, practiceFormObject.LastName);
            await ElementMethods.FillElement(PracticeFormPageElements.EMAIL_LOCATOR, practiceFormObject.Email);
            await SelectGender(practiceFormObject);
            await ElementMethods.FillElement(PracticeFormPageElements.NUMBER_LOCATOR, practiceFormObject.Mobile);
            await ElementMethods.FillElement(PracticeFormPageElements.SUBJECTS_LOCATOR, practiceFormObject.Subjects, "Enter");
            await SelectHobby(practiceFormObject);
            await ElementMethods.FillElement(PracticeFormPageElements.ADDRESS_LOCATOR, practiceFormObject.Address);
            await FillState(practiceFormObject);
            await FillCity(practiceFormObject);
            await ElementMethods.ClickJSElement(PracticeFormPageElements.SUBMIT_LOCATOR);
        }

        public async Task ValidatePracticeForm(PracticeFormObject practiceFormObject)
        {
            var thankYouTable = await ElementMethods.GetListOfElements(PracticeFormPageElements.THANKYOU_LOCATOR);

            Assert.IsTrue((await thankYouTable[1].TextContentAsync()).ToString().Contains("Student Name"));
            Assert.IsTrue((await thankYouTable[1].TextContentAsync()).ToString().Contains(practiceFormObject.FirstName));
            Assert.IsTrue((await thankYouTable[1].TextContentAsync()).ToString().Contains(practiceFormObject.LastName));

            Assert.IsTrue((await thankYouTable[2].TextContentAsync()).ToString().Contains("Student Email"));
            Assert.IsTrue((await thankYouTable[2].TextContentAsync()).ToString().Contains(practiceFormObject.Email));

            Assert.IsTrue((await thankYouTable[3].TextContentAsync()).ToString().Contains("Gender"));
            Assert.IsTrue((await thankYouTable[3].TextContentAsync()).ToString().Contains(practiceFormObject.Gender));

            Assert.IsTrue((await thankYouTable[4].TextContentAsync()).ToString().Contains("Mobile"));
            Assert.IsTrue((await thankYouTable[4].TextContentAsync()).ToString().Contains(practiceFormObject.Mobile));

            Assert.IsTrue((await thankYouTable[5].TextContentAsync()).ToString().Contains("Date of Birth"));
            Assert.IsTrue((await thankYouTable[5].TextContentAsync()).ToString().Contains(practiceFormObject.DateOfBirth));

            Assert.IsTrue((await thankYouTable[6].TextContentAsync()).ToString().Contains("Subjects"));
            Assert.IsTrue((await thankYouTable[6].TextContentAsync()).ToString().Contains(practiceFormObject.Subjects));

            Assert.IsTrue((await thankYouTable[7].TextContentAsync()).ToString().Contains("Hobbies"));
            Assert.IsTrue((await thankYouTable[7].TextContentAsync()).ToString().Contains(practiceFormObject.Hobbies));

            Assert.IsTrue((await thankYouTable[9].TextContentAsync()).ToString().Contains("Address"));
            Assert.IsTrue((await thankYouTable[9].TextContentAsync()).ToString().Contains(practiceFormObject.Address));

            Assert.IsTrue((await thankYouTable[10].TextContentAsync()).ToString().Contains("State and City"));
            Assert.IsTrue((await thankYouTable[10].TextContentAsync()).ToString().Contains(practiceFormObject.State));
            Assert.IsTrue((await thankYouTable[10].TextContentAsync()).ToString().Contains(practiceFormObject.City));

            await ElementMethods.ClickJSElement(PracticeFormPageElements.CLOSE_LOCATOR);
        }

        private async Task SelectGender(PracticeFormObject practiceFormObject)
        {
            var genderOptions = await ElementMethods.GetListOfElements(PracticeFormPageElements.GENDER_OPTIONS_LIST);
            switch (practiceFormObject.Gender)
            {
                case "Male":
                    await ElementMethods.ClickElement(genderOptions[0]);
                    break;
                case "Female":
                    await ElementMethods.ClickElement(genderOptions[1]);
                    break;
                case "Other":
                    await ElementMethods.ClickElement(genderOptions[2]);
                    break;
            }
        }

        private async Task SelectHobby(PracticeFormObject practiceFormObject)
        {
            var hobbyElements = await ElementMethods.GetListOfElements(PracticeFormPageElements.HOBBIES_OPTIONS_LIST);
            switch (practiceFormObject.Hobbies)
            {
                case "Sports":
                    await ElementMethods.ClickElement(hobbyElements[0]);
                    break;
                case "Reading":
                    await ElementMethods.ClickElement(hobbyElements[1]);
                    break;
                case "Music":
                    await ElementMethods.ClickElement(hobbyElements[2]);
                    break;
            }
        }

        private async Task FillState(PracticeFormObject practiceForm)
        {
            await ElementMethods.ClickJSElement(PracticeFormPageElements.STATE_LOCATOR);
            await ElementMethods.FillElement(PracticeFormPageElements.STATE_INPUT_LOCATOR, practiceForm.State, "Enter");
        }

        private async Task FillCity(PracticeFormObject practiceForm)
        {
            await ElementMethods.ClickJSElement(PracticeFormPageElements.CITY_LOCATOR);
            await ElementMethods.FillElement(PracticeFormPageElements.CITY_INPUT_LOCATOR, practiceForm.City, "Enter");
        }
    }
}

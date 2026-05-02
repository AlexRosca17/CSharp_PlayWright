namespace PlaywrightFramework.elementsPage.forms
{
    public class PracticeFormPageElements
    {
        public const string FIRST_NAME_LOCATOR = "#firstName";
        public const string LAST_NAME_LOCATOR = "#lastName";
        public const string EMAIL_LOCATOR = "#userEmail";
        public const string GENDER_OPTIONS_LIST = "//label[contains(@for,'gender')]";
        public const string NUMBER_LOCATOR = "#userNumber";
        public const string SUBJECTS_LOCATOR = "#subjectsInput";
        public const string HOBBIES_OPTIONS_LIST = "//label[contains(@for,'hobbies')]";
        public const string ADDRESS_LOCATOR = "#currentAddress";
        public const string STATE_LOCATOR = "//div[text()='Select State']";
        public const string STATE_INPUT_LOCATOR = "#react-select-3-input";
        public const string CITY_LOCATOR = "//div[text()='Select City']";
        public const string CITY_INPUT_LOCATOR = "#react-select-4-input";
        public const string SUBMIT_LOCATOR = "#submit";
        public const string SUCCESS_MESSAGE_LOCATOR = "#example-modal-sizes-title-lg";
        public const string THANKYOU_LOCATOR = ".table tr";
        public const string CLOSE_LOCATOR = "#closeLargeModal";
    }
}

using NUnit.Framework;
using PlaywrightFramework.loggerUtility;
using PlaywrightFramework.objectData;
using PlaywrightFramework.reportUtility;
using PlaywrightFramework.resourceUtility;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlaywrightFramework.sharedData
{
    public class Hooks : SharedData
    {
        public string TestName { get; private set; }
        public InputObject InputObject { get; private set; }

        [OneTimeSetUp]
        public async Task SetUpBeforeSuite()
        {
            await LoggerUtility.ClearFolderLogs();
            await ExtentUtility.InitiateReport();
        }

        [SetUp]
        public async Task PrepareEnvironment()
        {
            TestName = GetType().Name;
            ResourceUtility ResourceUtility = new ResourceUtility(TestName);
            Dictionary<string, string> TestData = await ResourceUtility.GetAllKeyValueAsync();
            InputObject = await InputObject.PrepareObjectAsync(TestName, TestData);

            await LoggerUtility.StartTestCase(TestName);
            await ExtentUtility.CreateTest(TestName);
            await SetupAsync();
        }

        [TearDown]
        public async Task ClearEnvironment()
        {
            var testResult = TestContext.CurrentContext.Result.Outcome.Status.ToString();

            if (testResult.Equals("Failed"))
            {
                var errorMessage = TestContext.CurrentContext.Result.Message.ToString();
                await LoggerUtility.Error(errorMessage);
                await ExtentUtility.AttachEntryReport(ExtentStepInfo.STEP_FAIL, errorMessage, Page);
            }

            await Teardown();
            await LoggerUtility.StopTestCase(TestName);
            await ExtentUtility.FinishTest(TestName);
        }

        [OneTimeTearDown]
        public async Task TearDownAfterSuite()
        {
            await ExtentUtility.GenerateReport();
        }
    }
}

using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using PlaywrightFramework.configFile;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PlaywrightFramework.reportUtility
{
    public class ExtentUtility
    {
        private const string EXTENT_CONFIG_FILE = "extent-config.xml";
        private static ExtentHtmlReporter HtmlReporter;
        private static ExtentReports Extent;
        private static int countEntries = 0;
        private static string ProjectDirectory;
        private static readonly string ReportDirectory = "reports\\";
        private static string TestName;
        private static readonly ConcurrentDictionary<string, ExtentTest> context = new ConcurrentDictionary<string, ExtentTest>();

        public static async Task InitiateReport()
        {
            countEntries += 1;
            Console.WriteLine(countEntries);
            if (countEntries == 1)
            {
                ProjectDirectory = await GeneralConfig.GetDirectoryPathAsync();
                await CleanFolder();
                HtmlReporter = new ExtentHtmlReporter(ProjectDirectory + ReportDirectory);
                HtmlReporter.LoadConfig(ProjectDirectory + EXTENT_CONFIG_FILE);
                Extent = new ExtentReports();
                Extent.AttachReporter(HtmlReporter);
            }
        }

        public static async Task CreateTest(string testName)
        {
            TestName = testName;
            context[TestName] = Extent.CreateTest(testName + " - report");
            await AttachEntryReport(ExtentStepInfo.STEP_INFO, "---START TEST--- " + testName);
        }

        public static async Task FinishTest(string testName)
        {
            await AttachEntryReport(ExtentStepInfo.STEP_INFO, "---FINISH TEST--- " + testName);
        }

        public static async Task GenerateReport()
        {
            await Task.Run(() => Extent.Flush());
        }

        public static async Task AttachEntryReport(string attachType, string message, [Optional] IPage Page)
        {
            switch (attachType)
            {
                case ExtentStepInfo.STEP_INFO:
                    context[TestName].Log(Status.Info, message);
                    break;
                case ExtentStepInfo.STEP_PASS:
                    context[TestName].Log(Status.Pass, message);
                    break;
                case ExtentStepInfo.STEP_FAIL:
                    context[TestName].Fail(message, MediaEntityBuilder.CreateScreenCaptureFromBase64String(await TakesScreenshot(Page)).Build());
                    break;
            }
        }

        private static async Task<string> TakesScreenshot(IPage page)
        {
            var screenshot = await page.ScreenshotAsync();
            return Convert.ToBase64String(screenshot);
        }

        private static async Task CleanFolder()
        {
            string reportFolderPath = Path.Combine(ProjectDirectory, ReportDirectory);
            try
            {
                if (Directory.Exists(reportFolderPath))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(reportFolderPath);
                    foreach (FileInfo file in directoryInfo.GetFiles())
                    {
                        file.Delete();
                    }

                    foreach (DirectoryInfo dir in directoryInfo.GetDirectories())
                    {
                        dir.Delete(true);
                    }
                }
                else
                {
                    Directory.CreateDirectory(reportFolderPath);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.WriteLine($"UnauthorizedAccessException: {ex.Message}");
            }
        }
    }
}

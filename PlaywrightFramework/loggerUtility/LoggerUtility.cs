using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Core;
using log4net.Layout;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace PlaywrightFramework.loggerUtility
{
    public class LoggerUtility
    {
        private readonly static string regressionLogPath = "logs\\";
        private readonly static string regressionLogFile = "RegressionLogs.log";
        private static readonly ILog logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static int countEntries = 0;
        private static ConsoleAppender ConsoleAppender;

        public static async Task StartTestCase(string testName)
        {
            BasicConfigurator.Configure(await CreateFileAppenderAsync(testName));
            BasicConfigurator.Configure(await CreateConsoleAppender(testName));
            logger.Info($"************** Execution Started : {testName} **************");
        }

        public static async Task StopTestCase(string TestCaseName)
        {
            logger.Info($"************** Execution End : {TestCaseName} **************");
        }

        public static async Task Info(string Message)
        {
            logger.Info($"{GetCallInfo()}: {Message}");
        }

        public static async Task Error(string Message)
        {
            logger.Error($"{GetCallInfo()}: {Message}");
        }

        private static async Task<ConsoleAppender> CreateConsoleAppender(string filename)
        {
            if (countEntries == 1)
            {
                ConsoleAppender = new ConsoleAppender();
            }
            ConsoleAppender.Name = filename;
            ConsoleAppender.Layout = new PatternLayout(" %date %-5level - %message%newline");
            ConsoleAppender.Threshold = Level.Info;
            ConsoleAppender.ActivateOptions();
            return ConsoleAppender;
        }

        private static async Task<FileAppender> CreateFileAppenderAsync(string filename)
        {
            FileAppender fa = new FileAppender();
            fa.Name = filename;
            fa.File = $"{GetDirectoryPath()}{regressionLogPath}{regressionLogFile}";
            fa.Layout = new PatternLayout(" %date %-5level - %message%newline");
            fa.Threshold = Level.Info;
            fa.AppendToFile = true;
            fa.ImmediateFlush = true;
            fa.ActivateOptions();

            return fa;
        }

        private static string GetCallInfo()
        {
            StackTrace stackTrace = new StackTrace(true);
            StackFrame frame = stackTrace.GetFrame(2);
            string className = frame.GetMethod().DeclaringType.Name;
            string methodName = frame.GetMethod().Name;
            return $"{className}:{methodName} ==> ";
        }

        private static string GetDirectoryPath()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;
            return Directory.GetParent(path).Parent.Parent.Parent.FullName + "\\";
        }

        public static async Task ClearFolderLogs()
        {
            if (countEntries == 0)
            {
                try
                {
                    var directoryPath = $"{GetDirectoryPath()}{regressionLogPath}";
                    if (Directory.Exists(directoryPath))
                    {
                        Directory.Delete(directoryPath, true);
                        Debug.WriteLine($"Deleted directory: {directoryPath}");
                    }
                    else
                    {
                        Debug.WriteLine($"Directory does not exist: {directoryPath}");
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Unauthorized access error: {ex.Message}");
                }
            }
            countEntries += 1;
        }
    }
}

using OpenQA.Selenium;
using CSharp_Selenium_NUnit_E2E_Framework.Helpers;

namespace CSharp_Selenium_NUnit_E2E_Framework.Tests
{
    public class BaseTest
    {
        protected IWebDriver webDriver;
        private BrowserHelper _browserHelper;
        private static readonly string ScreenshotsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");

            if (Directory.Exists(folderPath))
            {
                DirectoryInfo di = new DirectoryInfo(folderPath);

                // Delete all files
                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
            }
            else
            {
                Directory.CreateDirectory(folderPath);
            }
        }

        [SetUp]
        public void Setup()
        {
            _browserHelper = new BrowserHelper();

            webDriver = _browserHelper.CreateDriver(TestParametersHelper.BrowserType);
            webDriver.Manage().Window.Maximize();

            Logger.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");
            Logger.Info($"Browser started: {TestParametersHelper.BrowserType}");
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    if (webDriver is ITakesScreenshot screenshotDriver)
                    {
                        var screenshot = screenshotDriver.GetScreenshot();
                        var fileName = $"{TestParametersHelper.BrowserType}_{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                        var filePath = Path.Combine(ScreenshotsDir, fileName);

                        screenshot.SaveAsFile(filePath);
                        Console.WriteLine($"Screenshot saved: {filePath}");
                        TestContext.AddTestAttachment(filePath, "Screenshot on failure");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to capture screenshot: {ex.Message}");
            }
            finally
            {
                webDriver?.Quit();
                webDriver?.Dispose();
                Logger.Info($"Browser closed for test: {TestContext.CurrentContext.Test.Name}");

            }
        }
    }
}

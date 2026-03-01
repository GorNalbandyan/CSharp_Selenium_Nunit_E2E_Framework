using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace CSharp_Selenium_NUnit_E2E_Framework.Helpers
{
    public class BrowserHelper
    {
        public IWebDriver CreateDriver(BrowserType browserType)
        {
            return browserType switch
            {
                BrowserType.Chrome => new ChromeDriver(),
                BrowserType.Edge => new EdgeDriver(),
                BrowserType.Firefox => new FirefoxDriver(),
                _ => throw new ArgumentException("Invalid browser type")
            };
        }

        public enum BrowserType
        {
            Chrome,
            Edge,
            Firefox
        }
    }
}

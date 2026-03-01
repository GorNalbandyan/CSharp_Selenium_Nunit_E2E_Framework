using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using CSharp_Selenium_NUnit_E2E_Framework.Helpers;

namespace CSharp_Selenium_NUnit_E2E_Framework.Pages
{

    public class BasePage
    {
        protected IWebDriver webDriver;

        public BasePage(IWebDriver driver)
        {
            webDriver = driver;
        }


        #region Element Finders

        public IWebElement FindElement(By locator, IWebElement container = null, int timeoutInSeconds = 50)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(driver =>
                {
                    try
                    {
                        return (container != null ? container.FindElement(locator) : webDriver.FindElement(locator));
                    }
                    catch
                    {
                        return null;
                    }
                });
            }
            catch (WebDriverTimeoutException)
            {
                Logger.Warn($"Element not found: {locator}");
                return null;
            }
        }

        public IReadOnlyCollection<IWebElement> FindElements(By locator, int timeoutInSeconds = 50)
        {
            WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(driver =>
            {
                var elements = webDriver.FindElements(locator);
                return elements.Count > 0 ? elements : null;
            });
        }

        #endregion

        #region Actions

        public void Click(By locator, int timeoutInSeconds = 50)
        {
            var element = FindElement(locator, null, timeoutInSeconds);
            if (element == null) throw new NoSuchElementException($"Cannot click, element not found: {locator}");

            try
            {
                WaitUntilClickable(locator, timeoutInSeconds);
                element.Click();
                Logger.Info($"Clicked element: {locator}");
            }
            catch (ElementClickInterceptedException ex)
            {
                Logger.Warn($"Click intercepted: {locator}, Exception: {ex.Message}");
                JSClick(element);
            }
        }

        public void EnterText(By locator, string text, int timeoutInSeconds = 50)
        {
            var element = FindElement(locator, null, timeoutInSeconds);
            if (element == null) throw new NoSuchElementException($"Cannot enter text, element not found: {locator}");

            element.Clear();
            element.SendKeys(text);
            Logger.Info($"Entered text '{text}' in element: {locator}");
        }

        public string GetText(By locator, int timeoutInSeconds = 50)
        {
            var element = FindElement(locator, null, timeoutInSeconds);
            if (element == null) return string.Empty;
            string text = element.Text;
            Logger.Info($"Got text from element {locator}: '{text}'");
            return text;
        }

        #endregion

        #region Waits

        public void WaitUntilVisible(By locator, int timeoutInSeconds = 50)
        {
            WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Until(ExpectedConditions.ElementIsVisible(locator));
            Logger.Info($"Element is visible: {locator}");
        }

        public void WaitUntilInvisible(By locator, int timeoutInSeconds = 50)
        {
            WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(locator));
            Logger.Info($"Element is invisible: {locator}");
        }

        public void WaitUntilClickable(By locator, int timeoutInSeconds = 50)
        {
            WebDriverWait wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Until(ExpectedConditions.ElementToBeClickable(locator));
            Logger.Info($"Element is clickable: {locator}");
        }

        #endregion

        #region JS & Browser Helpers

        public void JSClick(IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)webDriver;
            js.ExecuteScript("arguments[0].click();", element);
            Logger.Info($"Performed JS click on element");
        }

        public void ScrollIntoView(By locator)
        {
            var element = FindElement(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)webDriver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
            Logger.Info($"Scrolled element into view: {locator}");
        }

        #endregion

        #region Dropdown Helpers

        public void SelectByText(By locator, string visibleText)
        {
            var element = FindElement(locator);
            if (element == null) throw new NoSuchElementException($"Dropdown not found: {locator}");

            var selectElement = new SelectElement(element);
            selectElement.SelectByText(visibleText);
            Logger.Info($"Selected '{visibleText}' from dropdown: {locator}");
        }

        public void SelectByValue(By locator, string value)
        {
            var element = FindElement(locator);
            if (element == null) throw new NoSuchElementException($"Dropdown not found: {locator}");

            var selectElement = new SelectElement(element);
            selectElement.SelectByValue(value);
            Logger.Info($"Selected value '{value}' from dropdown: {locator}");
        }

        #endregion

        #region Verification / Helpers

        public bool IsDisplayed(By locator, int timeoutInSeconds = 50)
        {
            try
            {
                var element = FindElement(locator, null, timeoutInSeconds);
                bool displayed = element != null && element.Displayed;
                Logger.Info($"Element displayed check {locator}: {displayed}");
                return displayed;
            }
            catch
            {
                Logger.Warn($"Element displayed check failed: {locator}");
                return false;
            }
        }

        #endregion
    }
}


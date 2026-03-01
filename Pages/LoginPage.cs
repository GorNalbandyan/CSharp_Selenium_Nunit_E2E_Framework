using OpenQA.Selenium;

namespace CSharp_Selenium_NUnit_E2E_Framework.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver webDriver) : base(webDriver) { }

        private readonly By usernameField = By.Id("username");
        private readonly By passwordField = By.Id("password");
        private readonly By loginButton = By.Id("loginButton");

        public void NavigateToLoginPage(string url)
        {
            webDriver.Navigate().GoToUrl(url);
        }

        public void Login(string username, string password)
        {
            EnterText(usernameField, username);
            EnterText(passwordField, password);
            Click(loginButton);
        }
    }
}


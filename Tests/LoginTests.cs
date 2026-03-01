using CSharp_Selenium_NUnit_E2E_Framework.Helpers;
using CSharp_Selenium_NUnit_E2E_Framework.Pages;

namespace CSharp_Selenium_NUnit_E2E_Framework.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void ValidLoginTest()
        {
            // Arrange
            LoginPage loginPage = new LoginPage(webDriver);

            // Act
            Logger.Info("Navigating to login page");
            loginPage.NavigateToLoginPage(TestParametersHelper.LoginUrl);
            Logger.Info("Entering login credentials");
            loginPage.Login(TestParametersHelper.Username, TestParametersHelper.Password);

            // Assert
            Logger.Info("Verifying login was successful");
            Assert.That(webDriver.Title, Does.Contain("Dashboard"));
        }
    }
}

using static CSharp_Selenium_NUnit_E2E_Framework.Helpers.BrowserHelper;

namespace CSharp_Selenium_NUnit_E2E_Framework.Helpers
{
    public static class TestParametersHelper
    {
        private static string Get(string paramName)
        {
            string value = TestContext.Parameters[paramName];
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException($"Test parameter '{paramName}' is missing in runsettings");
            return value;
        }

        // Browser as Enum
        public static BrowserType BrowserType =>
            Enum.Parse<BrowserType>(Get("Browser"), true);

        // Other test parameters
        public static string LoginUrl => Get("LoginUrl");
        public static string Username => Get("Username");
        public static string Password => Get("Password");
    }
}

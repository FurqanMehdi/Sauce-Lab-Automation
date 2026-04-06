using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Sauce_Demo_Automation.Pages;
using Sauce_Demo_Automation.Utils;

namespace Sauce_Demo_Automation.Tests
{
    [TestFixture]
    public class NegativeTests : BaseTest
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Window.Maximize();
        }

        [Test, TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.LoadXml), new object[] { "Data/login_negative.xml" })]
        public void InvalidLoginTest(string username, string password)
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            var login = new LoginPage(driver);
            login.Login(username, password);
            string error = login.GetErrorMessage();

            Assert.IsTrue(
                error.Contains("Username and password do not match") ||
                error.Contains("locked out")
            );
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                try
                {
                    driver.Quit();   // closes browser session
                }
                finally
                {
                    driver.Dispose(); // releases memory/resources
                    driver = null;    // avoid reuse
                }
            }
        }
    }
}
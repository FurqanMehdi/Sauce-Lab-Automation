using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Sauce_Demo_Automation.Utils;
using AventStack.ExtentReports;
using System;

namespace Sauce_Demo_Automation.Tests
{
    public class BaseTest
    {
        protected IWebDriver driver;
        protected ExtentTest test;
        protected static ExtentReports extent;

        // Runs once before all tests
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            extent = ExtentReportManager.GetInstance();
        }

        // Runs before every test
        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            string testName = TestContext.CurrentContext.Test.Name;
            test = extent.CreateTest(testName);
        }

        // Runs after every test
        [TearDown]
        public void TearDown()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            string testName = TestContext.CurrentContext.Test.Name;

            string screenshotPath = ScreenshotHelper.CaptureScreenshot(driver, testName);

            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                test.Fail("Test Failed").AddScreenCaptureFromPath(screenshotPath);
            }
            else
            {
                test.Pass("Test Passed").AddScreenCaptureFromPath(screenshotPath);
            }

            driver.Quit();
            driver.Dispose();
        }

        // Runs once after all tests
        [OneTimeTearDown]
        public void EndReport()
        {
            extent.Flush();
        }
    }
}
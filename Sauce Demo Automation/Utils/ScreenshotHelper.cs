using OpenQA.Selenium;
using System;
using System.IO;

namespace Sauce_Demo_Automation.Utils
{
    public class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // remove invalid filename characters
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                testName = testName.Replace(c, '_');
            }

            string filePath = Path.Combine(
                folderPath,
                testName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png"
            );

            screenshot.SaveAsFile(filePath);

            return filePath;
        }

        
    }
}
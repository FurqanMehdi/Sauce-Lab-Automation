using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using System;
using System.IO;

namespace Sauce_Demo_Automation.Utils
{
    public class ExtentReportManager
    {
        private static ExtentReports extent;

        public static ExtentReports GetInstance()
        {
            if (extent == null)
            {
                string reportFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");

                if (!Directory.Exists(reportFolder))
                {
                    Directory.CreateDirectory(reportFolder);
                }

                string reportPath = Path.Combine(reportFolder, "ExtentReport.html");

                var spark = new ExtentSparkReporter(reportPath);

                spark.Config.DocumentTitle = "Sauce Demo Automation Report";
                spark.Config.ReportName = "Test Execution Report";

                extent = new ExtentReports();
                extent.AttachReporter(spark);
            }

            return extent;
        }
    }
}
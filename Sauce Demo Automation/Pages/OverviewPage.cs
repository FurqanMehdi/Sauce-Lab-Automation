using OpenQA.Selenium;

namespace Sauce_Demo_Automation.Pages
{
    public class OverviewPage : BasePage
    {
        private By title = By.ClassName("title");
        private By finish = By.Id("finish");
        private By success = By.ClassName("complete-header");

        public OverviewPage(IWebDriver driver) : base(driver) { }

        public string GetTitle() => GetText(title);

        public void ClickFinish() => Click(finish);

        public string GetSuccessMessage() => GetText(success);
    }
}
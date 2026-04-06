using OpenQA.Selenium;

namespace Sauce_Demo_Automation.Pages
{
    public class LoginPage : BasePage
    {
        private By username = By.Id("user-name");
        private By password = By.Id("password");
        private By loginBtn = By.Id("login-button");
        private By errorMsg = By.CssSelector("h3[data-test='error']");

        public LoginPage(IWebDriver driver) : base(driver) { }

        public void Login(string user, string pass)
        {
            SendKeys(username, user);
            SendKeys(password, pass);
            Click(loginBtn);
        }

        public string GetErrorMessage()
        {
            return GetText(errorMsg);
        }
    }
}
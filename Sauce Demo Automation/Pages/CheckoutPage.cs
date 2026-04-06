using OpenQA.Selenium;

namespace Sauce_Demo_Automation.Pages
{
    public class CheckoutPage : BasePage
    {
        private By title = By.ClassName("title");
        private By firstNameInput = By.Id("first-name");
        private By lastNameInput = By.Id("last-name");
        private By postalCodeInput = By.Id("postal-code");
        private By continueBtn = By.Id("continue");

        public CheckoutPage(IWebDriver driver) : base(driver) { }

        // Get page title
        public string GetTitle() => GetText(title);

        // Fill checkout form and continue
        public void FillInformation(string firstName, string lastName, string postalCode)
        {
            SendKeys(firstNameInput, firstName);
            SendKeys(lastNameInput, lastName);
            SendKeys(postalCodeInput, postalCode);

            Click(continueBtn);

            // Wait for Overview page title
            wait.Until(d => d.FindElement(By.ClassName("title")).Text.Contains("Overview"));
        }
    }
}
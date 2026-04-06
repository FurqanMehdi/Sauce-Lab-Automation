using OpenQA.Selenium;

namespace Sauce_Demo_Automation.Pages
{
    public class CartPage : BasePage
    {
        private By title = By.ClassName("title");
        private By checkoutButton = By.Id("checkout");

    public CartPage(IWebDriver driver) : base(driver) { }

        // Get page title
        public string GetTitle()
        {
            return GetText(title);
        }

        // Click Checkout button
        public void ClickCheckout()
        {
            Click(checkoutButton);
        }

        // Check if checkout button is visible
        public bool IsCheckoutVisible()
        {
            return IsElementDisplayed(checkoutButton);
        }
    }


}

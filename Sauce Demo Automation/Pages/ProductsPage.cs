using OpenQA.Selenium;

namespace Sauce_Demo_Automation.Pages
{
    public class ProductsPage : BasePage
    {
        private By title = By.ClassName("title");
        private By addToCart = By.Id("add-to-cart-sauce-labs-bolt-t-shirt");
        private By cart = By.ClassName("shopping_cart_link");

        public ProductsPage(IWebDriver driver) : base(driver) { }

        public string GetTitle() => GetText(title);

        public void AddProduct() => Click(addToCart);

        public void OpenCart() => Click(cart);
    }
}
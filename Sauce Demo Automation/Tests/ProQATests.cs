using NUnit.Framework;
using Sauce_Demo_Automation.Pages;

namespace Sauce_Demo_Automation.Tests
{
    [TestFixture]
    public class ProQATests : BaseTest
    {
        [Test]
        public void AddMultipleProductsTest()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var login = new LoginPage(driver);
            var products = new ProductsPage(driver);

            login.Login("problem_user", "secret_sauce");

            products.AddProduct();
            products.AddProduct();

            products.OpenCart();

            Assert.Pass("Products added successfully");
        }

        [Test]
        public void ProblemUserCheckoutIssue()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var login = new LoginPage(driver);
            var products = new ProductsPage(driver);
            var cart = new CartPage(driver);
            var checkout = new CheckoutPage(driver);

            login.Login("standard_user", "secret_sauce");

            products.AddProduct();
            products.OpenCart();
            cart.ClickCheckout();

            string title = checkout.GetTitle();

            Assert.AreEqual("Checkout: Your Information", title);

            checkout.FillInformation("QA", "Test", "12345");
        }
    }
}
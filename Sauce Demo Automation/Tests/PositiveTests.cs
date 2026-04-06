using NUnit.Framework;
using Sauce_Demo_Automation.Pages;
using Sauce_Demo_Automation.Utils;

namespace Sauce_Demo_Automation.Tests
{
    [TestFixture]
    public class PositiveTests : BaseTest
    {
        [Test, TestCaseSource(typeof(TestDataLoader), nameof(TestDataLoader.LoadXml), new object[] { "Data/login.xml" })]
        public void PositiveFlow(string username, string password)
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var login = new LoginPage(driver);
            var products = new ProductsPage(driver);
            var cart = new CartPage(driver);
            var checkout = new CheckoutPage(driver);
            var overview = new OverviewPage(driver);

            login.Login(username, password);
            Assert.AreEqual("Products", products.GetTitle());

            products.AddProduct();
            products.OpenCart();

            Assert.AreEqual("Your Cart", cart.GetTitle());

            cart.ClickCheckout();
            Assert.AreEqual("Checkout: Your Information", checkout.GetTitle());

            checkout.FillInformation("QA", "Tester", "12345");

            Assert.AreEqual("Checkout: Overview", overview.GetTitle());

            overview.ClickFinish();

            Assert.AreEqual("Thank you for your order!", overview.GetSuccessMessage());
        }
    }
}
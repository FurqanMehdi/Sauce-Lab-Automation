using NUnit.Framework;
using Sauce_Demo_Automation.Pages;
using System.Xml;

namespace Sauce_Demo_Automation.Tests
{
    public class Test1 : BaseTest
    {

        public static IEnumerable<object[]> GetTestData()
        {
            XmlDocument doc = new XmlDocument();
            doc.Load("Data/login.xml");

            foreach (XmlNode user in doc.SelectNodes("//User"))
            {
                yield return new object[]
                {
                    user["Username"].InnerText,
                    user["Password"].InnerText
                };
            }
        }

        [Test, TestCaseSource(nameof(GetTestData))]
        public void EndToEndTest(string username, string password)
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

            checkout.FillInformation("Furqan", "Mehdi", "74900");

            Assert.AreEqual("Checkout: Overview", overview.GetTitle());
            overview.ClickFinish();

            Assert.AreEqual("Thank you for your order!", overview.GetSuccessMessage());
        }
    }
}
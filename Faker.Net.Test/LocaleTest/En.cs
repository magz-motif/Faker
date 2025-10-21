using Microsoft.VisualStudio.TestTools.UnitTesting;
using Faker.Locales;
using System;
using System.Reflection;

namespace Faker.Net.Test.LocaleTest
{
    [TestClass]
    public class En
    {
        [TestMethod]
        public void TestCurrencyRead()
        {
            // Use reflection to access the internal Faker.Locales.En class
            var fakerAssembly = Assembly.GetAssembly(typeof(Faker.Name));
            var fakerEnType = fakerAssembly.GetType("Faker.Locales.En");
            var fakerEnInstance = Activator.CreateInstance(fakerEnType);

// Get the Currency property using reflection
            var currencyProperty = fakerEnType.GetProperty("Currency", BindingFlags.Public | BindingFlags.Instance);
            var dic = currencyProperty.GetValue(fakerEnInstance);

            dynamic result = ((dynamic)dic)["UAE Dirham"];
            Assert.AreEqual("AED", result["code"]);
        }
    }
}

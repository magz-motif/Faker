using Microsoft.VisualStudio.TestTools.UnitTesting;
using Faker;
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
            var fakerAssembly = Assembly.GetAssembly(typeof(Faker.Name));
            var enType = fakerAssembly.GetType("Faker.Locales.En");
            var enInstance = Activator.CreateInstance(enType);
            var currencyProperty = enType.GetProperty("Currency");
            var dic = currencyProperty.GetValue(enInstance);
            dynamic result = ((dynamic)dic)["UAE Dirham"];
            Assert.AreEqual("AED", result["code"]);
        }
    }
}

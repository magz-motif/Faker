using Microsoft.VisualStudio.TestTools.UnitTesting;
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
            // Use reflection to create instance of internal class
            Type enType = Type.GetType("Faker.Locales.En, Faker.Net");
            object en = Activator.CreateInstance(enType);

            // Get Currency property
            PropertyInfo currencyProperty = enType.GetProperty("Currency");
            var dic = currencyProperty.GetValue(en);

            // Access dictionary value
            dynamic result = ((dynamic)dic)["UAE Dirham"];
            Assert.AreEqual("AED", result["code"]);
        }
    }
}

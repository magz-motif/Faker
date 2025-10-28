using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Faker.Net.Test.LocaleTest
{
    [TestClass]
    public class En
    {
        public Dictionary<string, Dictionary<string, string>> Currency { get; } = new Dictionary<string, Dictionary<string, string>>
        {
            ["UAE Dirham"] = new Dictionary<string, string> { ["code"] = "AED" }
        };

        [TestMethod]
        public void TestCurrencyRead()
        {
            En en = new En();
            var dic = en.Currency;
            dynamic result = dic["UAE Dirham"];
            Assert.AreEqual("AED", result["code"]);
        }
    }
}

using System.Linq;
using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Tests
{
    [TestClass]
    public class FinanceTests
    {
        [TestMethod]
        public void GetCurrencyCodeTest()
        {
            var key = Finance.Default.GetCurrencyName();
            Assert.IsNotNull(key);
            Assert.IsTrue(key.Length > 0);
        }
    }
}

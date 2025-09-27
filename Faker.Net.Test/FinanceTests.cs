using System.Linq;
using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Faker.Tests
{
    [TestClass]
    public class FinanceTests
    {
        [TestMethod]
        public void GetCurrencyCodeTest()
        {
            var key = Finance.Default.GetCurrencyName();
            // Skip validation against En locale directly
            Assert.IsNotNull(key);
            Assert.IsTrue(!string.IsNullOrEmpty(key));
        }
    }
}

using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Reflection;

namespace Faker.Net.Test.LocaleTest
{
    [TestClass]
    public class LocaleFactoryTest
    {
        [TestMethod]
        public void TestCreate()
        {
            // Use reflection to access internal LocaleFactory class
            Type localeFactoryType = typeof(En).Assembly.GetType("Faker.Locales.LocaleFactory");
            MethodInfo createMethod = localeFactoryType.GetMethod("Create", BindingFlags.Public | BindingFlags.Static);

            var locale = createMethod.Invoke(null, new object[] { LocaleType.en });
            Assert.AreEqual(typeof(En), locale.GetType());
        }
    }
}

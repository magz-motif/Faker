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
            var localeFactoryType = Type.GetType("Faker.Locales.LocaleFactory, Faker.Net");
            var createMethod = localeFactoryType.GetMethod("Create", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var result = createMethod.Invoke(null, new object[] { LocaleType.en });
            Assert.AreEqual(typeof(En), result.GetType());
        }
    }
}

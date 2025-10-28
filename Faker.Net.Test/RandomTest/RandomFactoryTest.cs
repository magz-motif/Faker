using System;
using System.Collections.Generic;
using System.Reflection;
using Faker.Locales;
using Faker.Random;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Net.Test.RandomTest
{
    [TestClass]
    public class RandomFactoryTest
    {
        [TestMethod]
        public void TestRandomSelection()
        {
            int i = RandomProxy.Next();
            DummyClass d = new DummyClass(i);
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, d, LocaleType.en);
            var methodInfo = randomFactoryType.GetMethod("GetRandomItemFromProperty", BindingFlags.NonPublic | BindingFlags.Instance);
            var genericMethod = methodInfo.MakeGenericMethod(typeof(int));
            var result = (int)genericMethod.Invoke(r, new object[] { "Test1", d, 0 });
            Assert.IsTrue(Array.Exists(d.Test1, n => n == result));
        }

        [TestMethod]
        public void TestRandomFillin()
        {
            int m = RandomProxy.Next();
            DummyClass d = new DummyClass(m);
            string format = @"#{Test1} #{Test2}";
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, d, LocaleType.en);

            for (int i = 0; i < 100000; i++)
            {
                var methodInfo = randomFactoryType.GetMethod("FillInRandomData");
                var genericMethod = methodInfo.MakeGenericMethod(typeof(int));
                var result = (string)genericMethod.Invoke(r, new object[] { format, d });
                string[] numbers = result.Split(' ');
                Assert.AreEqual(numbers.Length, 2);
                Assert.IsTrue(Array.Exists(d.Test1, n => n == int.Parse(numbers[0])));
                Assert.IsTrue(Array.Exists(d.Test2, n => n == int.Parse(numbers[1])));
            }
        }

        [TestMethod]
        public void TestNextMethod1()
        {
            int m = RandomProxy.Next();
            DummyClass d = new DummyClass(m);
            string format = @"#{Test1} #{Test2}";
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, d, LocaleType.en);
            for (int i = 0; i < 100000; i++)
            {
                var methodInfo = randomFactoryType.GetMethod("Next");
                var genericMethod = methodInfo.MakeGenericMethod(typeof(int));
                var result = (string)genericMethod.Invoke(r, new object[] { format });
                string[] numbers = result.Split(' ');
                Assert.AreEqual(numbers.Length, 2);
                Assert.IsTrue(Array.Exists(d.Test1, n => n == int.Parse(numbers[0])));
                Assert.IsTrue(Array.Exists(d.Test2, n => n == int.Parse(numbers[1])));
            }
        }

        [TestMethod]
        public void TestNextMethod2()
        {
            int m = RandomProxy.Next(2, 100);
            DummyClass d = new DummyClass(m);
            string format = @"#{Test1} #{Test1}";
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, d, LocaleType.en);
            var methodInfo = randomFactoryType.GetMethod("Next");
            var genericMethod = methodInfo.MakeGenericMethod(typeof(int));
            var result = (string)genericMethod.Invoke(r, new object[] { format });
            string[] numbers = result.Split(' ');
            Assert.AreEqual(numbers.Length, 2);
            Assert.IsTrue(Array.Exists(d.Test1, n => n == int.Parse(numbers[0])));
            Assert.IsTrue(Array.Exists(d.Test1, n => n == int.Parse(numbers[0])));
            Assert.IsTrue(numbers[0] != numbers[1]);
        }

        [TestMethod]
        public void TestFakerBaseDictionary()
        {
            Name n = new Name();
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var random = Activator.CreateInstance(randomFactoryType, null, LocaleType.en);
            var methodInfo = randomFactoryType.GetMethod("GetFakerObjectFromName");
            var result = methodInfo.Invoke(random, new object[] { "Name" });
            Assert.AreEqual(n.GetType(), result.GetType());
        }

        [TestMethod]
        public void TestFakerFillIn()
        {
            string pattern = "@{Name.GetFirstName}";
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var random = Activator.CreateInstance(randomFactoryType, null, LocaleType.en);

            List<string> names = new List<string>();
            // Use reflection to access locale data since En class doesn't exist
            var localeType = typeof(RandomProxy).Assembly.GetType("Faker.Locales.En");
            if (localeType != null)
            {
                var localeInstance = Activator.CreateInstance(localeType);
                var firstNameProperty = localeType.GetProperty("FirstName");
                if (firstNameProperty != null)
                {
                    var firstNames = (string[])firstNameProperty.GetValue(localeInstance);
                    if (firstNames != null)
                    {
                        foreach (var n in firstNames) names.Add(n);
                    }
                }
            }
            //foreach (var n in en.MaleFirstName) names.Add(n);
            //foreach (var n in en.FemaleFirstName) names.Add(n);
            for (int i  = 0; i < 100000; i++)
            {
                var methodInfo = randomFactoryType.GetMethod("FillInRandomDataFromMethod");
                var result = (string)methodInfo.Invoke(random, new object[] { pattern });
                Assert.IsTrue(names.Contains(result));
            }
        }
        public class DummyClass
        {
            public int[] Test1 { get; set; }
            public int[] Test2 { get; set; }
            public DummyClass(int i)
            {
                List<int> list = new List<int>(i);
                for (int m = 0; m < i; m++)
                {
                    list.Add(i << m);
                }
                this.Test1 = list.ToArray();
                list = new List<int>(i);
                for (int m = 0; m < i; m++)
                {
                    list.Add(m << (i + 1));
                }
                this.Test2 = list.ToArray();
            }
        }
    }
}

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
            var getRandomItemMethod = randomFactoryType.GetMethod("GetRandomItemFromProperty");
            var genericMethod = getRandomItemMethod.MakeGenericMethod(typeof(int));
            var result = (int)genericMethod.Invoke(r, new object[] { "Test1", d });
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
                var fillInRandomDataMethod = randomFactoryType.GetMethod("FillInRandomData");
                var genericMethod = fillInRandomDataMethod.MakeGenericMethod(typeof(int));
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
                var nextMethod = randomFactoryType.GetMethod("Next", new Type[] { typeof(string) });
                var genericMethod = nextMethod.MakeGenericMethod(typeof(int));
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
            var nextMethod = randomFactoryType.GetMethod("Next", new Type[] { typeof(string) });
            var genericMethod = nextMethod.MakeGenericMethod(typeof(int));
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
            var getFakerObjectMethod = randomFactoryType.GetMethod("GetFakerObjectFromName");
            var fakerObject = getFakerObjectMethod.Invoke(random, new object[] { "Name" });
            Assert.AreEqual(n.GetType(), fakerObject.GetType());
        }

        [TestMethod]
        public void TestFakerFillIn()
        {
            string pattern = "@{Name.GetFirstName}";
            var randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var random = Activator.CreateInstance(randomFactoryType, null, LocaleType.en);
            var fillInRandomDataFromMethodMethod = randomFactoryType.GetMethod("FillInRandomDataFromMethod");

            List<string> names = new List<string>();
            var nameFactory = new Name();
            var nameType = nameFactory.GetType();
            var localeField = nameType.GetField("_locale", BindingFlags.NonPublic | BindingFlags.Instance);
            if (localeField != null)
            {
                var locale = localeField.GetValue(nameFactory);
                var firstNameProperty = locale.GetType().GetProperty("FirstName");
                if (firstNameProperty != null)
                {
                    var firstNames = (string[])firstNameProperty.GetValue(locale);
                    foreach (var n in firstNames) names.Add(n);
                }
            }
            //foreach (var n in en.MaleFirstName) names.Add(n);
            //foreach (var n in en.FemaleFirstName) names.Add(n);
            for (int i  = 0; i < 100000; i++)
            {
                var result = (string)fillInRandomDataFromMethodMethod.Invoke(random, new object[] { pattern });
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

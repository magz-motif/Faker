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
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, new object[] { d, LocaleType.en });
            var method = r.GetType().GetMethod("GetRandomItemFromProperty").MakeGenericMethod(typeof(int));
            var result = (int)method.Invoke(r, new object[] { "Test1", d });
            Assert.IsTrue(Array.Exists(d.Test1, n => n == result));
        }

        [TestMethod]
        public void TestRandomFillin()
        {
            int m = RandomProxy.Next();
            DummyClass d = new DummyClass(m);
            string format = @"#{Test1} #{Test2}";
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, new object[] { d, LocaleType.en });

            for (int i = 0; i < 100000; i++)
            {
                var method = r.GetType().GetMethod("FillInRandomData").MakeGenericMethod(typeof(int));
                var result = (string)method.Invoke(r, new object[] { format, d });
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
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, new object[] { d, LocaleType.en });
            for (int i = 0; i < 100000; i++)
            {
                var method = r.GetType().GetMethod("Next").MakeGenericMethod(typeof(int));
                var result = (string)method.Invoke(r, new object[] { format });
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
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var r = Activator.CreateInstance(randomFactoryType, new object[] { d, LocaleType.en });
            var method = r.GetType().GetMethod("Next").MakeGenericMethod(typeof(int));
            var result = (string)method.Invoke(r, new object[] { format });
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
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var random = Activator.CreateInstance(randomFactoryType, new object[] { null, LocaleType.en });
            var method = random.GetType().GetMethod("GetFakerObjectFromName");
            Assert.AreEqual(n.GetType(), method.Invoke(random, new object[] { "Name" }).GetType());
        }

        [TestMethod]
        public void TestFakerFillIn()
        {
            string pattern = "@{Name.GetFirstName}";
            Type randomFactoryType = typeof(RandomProxy).Assembly.GetType("Faker.Random.RandomFactory");
            var random = Activator.CreateInstance(randomFactoryType, new object[] { null, LocaleType.en });

            List<string> names = new List<string>();
            var localeType = typeof(RandomProxy).Assembly.GetType("Faker.Locales.En");
            var en = Activator.CreateInstance(localeType);
            var firstNameProp = localeType.GetProperty("FirstName");
            foreach (var n in (string[])firstNameProp.GetValue(en)) names.Add(n);
            //foreach (var n in en.MaleFirstName) names.Add(n);
            //foreach (var n in en.FemaleFirstName) names.Add(n);
            for (int i  = 0; i < 100000; i++)
            {
                var method = random.GetType().GetMethod("FillInRandomDataFromMethod");
                var result = (string)method.Invoke(random, new object[] { pattern });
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

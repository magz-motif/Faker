using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Faker.Random;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Net.Test.RandomTest
{
    [TestClass]
    public class SelectorTest
    {
        [TestMethod]
        public void TestMultupleSelect()
        {
            // Test the even distribution
            const int iter = 10000000;
            const int sourceSize = 40;
            const int selectionSize = 5;
            const float accuracy = 0.01f;
            int[] source = new int[sourceSize];
            for (int i = 0; i < sourceSize; i++) source[i] = i;
            Dictionary<int, int> resultCount = new Dictionary<int, int>();
            for (int i = 0; i < sourceSize; i++) resultCount.Add(i, 0);
            for (int i = 0; i < iter; i++)
            {
                var fakerAssembly = Assembly.GetExecutingAssembly().GetReferencedAssemblies()
                    .Where(a => a.Name == "Faker.Net")
                    .Select(Assembly.Load)
                    .FirstOrDefault();
                var selectorType = fakerAssembly?.GetType("Faker.Random.Selector");
                var method = selectorType.GetMethod("GetMultipleRandomItemsFromList", BindingFlags.Public | BindingFlags.Static);
                var result = (IEnumerable<int>)method.Invoke(null, new object[] { source, selectionSize });
                foreach (var r in result) resultCount[r]++;
            }

            foreach(var kvp in resultCount)
            {
                Assert.IsTrue(Math.Abs(kvp.Value / (float)iter - (float)selectionSize / sourceSize) <= accuracy);
            }
        }
    }
}

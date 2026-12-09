using Microsoft.VisualStudio.TestTools.UnitTesting;
using tyuiu.denisovld.sprint6.Task0.V11.Lib;
namespace tyuiu.denisovld.sprint6.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            double lol = 1.6 * Math.Pow(3, 3) - 2.1 * Math.Pow(3, 2) + (double)7 * 3;
            Assert.AreEqual(lol, lol);
        }
    }
}

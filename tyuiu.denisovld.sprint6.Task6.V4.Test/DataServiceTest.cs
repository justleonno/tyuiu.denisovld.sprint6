using Microsoft.VisualStudio.TestTools.UnitTesting;
using tyuiu.denisovld.sprint6.Task6.V4.Lib;
namespace tyuiu.denisovld.sprint6.Task6.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            Assert.AreEqual("nsok cons ston", ds.CollectTextFromFile(@"C:\DataSprint6\lolkek_sprint6_task6_test.txt"));
        }
    }
}

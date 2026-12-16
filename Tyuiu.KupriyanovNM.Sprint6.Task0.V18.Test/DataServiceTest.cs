using Tyuiu.KupriyanovNM.Sprint6.Task0.V18.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task0.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            double res = ds.Calculate(3);
            double wait = 1.056;

            Assert.AreEqual(wait, res);
        } //321
    }
}

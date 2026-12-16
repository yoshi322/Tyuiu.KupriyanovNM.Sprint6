using Tyuiu.KupriyanovNM.Sprint6.Task2.V6.Lib;

namespace Tyuiu.KupriyanovNM.Sprint6.Task2.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            double[] wait = new double[11];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double y = System.Math.Cos(x) / (x - 0.7) - System.Math.Sin(x) * 12 * x + 2;
                wait[count++] = System.Math.Round(y, 2);
            }

            CollectionAssert.AreEqual(wait, res);
        }
    }
}

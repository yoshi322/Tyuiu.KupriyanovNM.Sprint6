using Tyuiu.KupriyanovNM.Sprint6.Task1.V6.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task1.V6.Test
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
            wait[0] = 17.27;
            wait[1] = 14.08;
            wait[2] = 10.27;
            wait[3] = 6.65;
            wait[4] = 3.87;
            wait[5] = 2.00;
            wait[6] = -0.74;
            wait[7] = -3.71;
            wait[8] = -7.59;
            wait[9] = -11.55;
            wait[10] = -14.74;

            CollectionAssert.AreEqual(wait, res);
        }
    }
}

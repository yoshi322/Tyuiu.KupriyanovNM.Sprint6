using Tyuiu.KupriyanovNM.Sprint6.Task3.V1.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task3.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[5, 5] {
                { 25,  20,  28,   2,   6 },
                { 19,   9,  18,  -7,  24 },
                { 21,  16,   5,  -7,  -8 },
                { 30, -13,   1, -15,   2 },
                { 31,   9,  -3,  -9, -18 }
            };

            int[,] res = ds.Calculate(mtrx);

            // Ожидаемый результат (отсортировано по первому столбцу: 19, 21, 25, 30, 31)
            int[,] wait = new int[5, 5] {
                { 19,   9,  18,  -7,  24 },
                { 21,  16,   5,  -7,  -8 },
                { 25,  20,  28,   2,   6 },
                { 30, -13,   1, -15,   2 },
                { 31,   9,  -3,  -9, -18 }
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}

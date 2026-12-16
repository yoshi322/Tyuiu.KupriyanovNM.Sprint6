using Tyuiu.KupriyanovNM.Sprint6.Task5.V17.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task5.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(
                Path.GetTempPath(),
                "InPutFileTask5V17_Test.txt");

            string data = "-17\n0\n12\n-14,32\n5\n-7,84\n12,89\n-1,57\n-3,64\n-13,26\n-8,91\n-17,77\n35\n-9\n13,83\n12,76\n8,86\n0\n-1,49\n-7";
            File.WriteAllText(path, data);

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);

            double[] wait = { -17, -14.32, -7.84, -1.57, -3.64, -13.26, -8.91, -17.77, -9, -1.49, -7 };

            Assert.IsTrue(File.Exists(
path));
            CollectionAssert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}

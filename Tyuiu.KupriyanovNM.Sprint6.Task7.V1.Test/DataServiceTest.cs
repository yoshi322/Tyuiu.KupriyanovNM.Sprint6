using Tyuiu.KupriyanovNM.Sprint6.Task7.V1.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task7.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V10_Test.csv");

            string fileContent = "-14;-4;-18;15;-10;6;7;-11;-9;-19\n" +
                                "-4;-12;-6;4;-20;-13;-12;-19;10;2\n" +
                                "-11;1;7;-8;-17;-12;-2;-7;18;-2\n" +
                                "0;6;3;-14;13;-10;9;5;-3;19\n" +
                                "-8;13;-4;-14;-3;-7;-7;14;-11;-8\n" +
                                "-19;-1;-7;-6;16;-10;-10;20;-11;15\n" +
                                "-2;16;-1;20;3;-18;-8;11;-10;4\n" +
                                "-3;10;3;2;6;-8;4;13;-19;1\n" +
                                "1;9;-11;7;-3;-11;-4;4;-15;-13\n" +
                                "7;-10;10;-2;2;-8;-7;-18;13;15";

            File.WriteAllText(path, fileContent);

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            // В 5-й строке (-8;13;-4;-14;-3;-7;-7;14;-11;-8) четные заменены на 0
            int[,] wait = new int[10, 10] {
                { -14,  -4, -18,  15, -10,   6,   7, -11,  -9, -19 },
                {  -4, -12,  -6,   4, -20, -13, -12, -19,  10,   2 },
                { -11,   1,   7,  -8, -17, -12,  -2,  -7,  18,  -2 },
                {   0,   6,   3, -14,  13, -10,   9,   5,  -3,  19 },
                {   0,  13,   0,   0,  -3,  -7,  -7,   0, -11,   0 },
                { -19,  -1,  -7,  -6,  16, -10, -10,  20, -11,  15 },
                {  -2,  16,  -1,  20,   3, -18,  -8,  11, -10,   4 },
                {  -3,  10,   3,   2,   6,  -8,   4,  13, -19,   1 },
                {   1,   9, -11,   7,  -3, -11,  -4,   4, -15, -13 },
                {   7, -10,  10,  -2,   2,  -8,  -7, -18,  13,  15 }
            };

            CollectionAssert.AreEqual(wait, res);
            File.Delete(path);
        }
    }
}

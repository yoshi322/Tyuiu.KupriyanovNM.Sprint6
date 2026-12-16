using Tyuiu.KupriyanovNM.Sprint6.Task6.V18.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task6.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V18_Test.txt");

            string fileContent = "gMxrJi NEzHYMM cHshl VAYYbnhDwTg\n" +
                                "cqqToIKFd OmduE fGf m DdvgjSJAlQx\n" +
                                "OJQBG etujsEyNxkCsy bBYQQ TUczey\n" +
                                "NtFbXoZ sNnk pmYGtO CMmHkUlnNoZen\n" +
                                "rvzAEwiXzIsLRa WqU xakZKciG nqrB";

            File.WriteAllText(path, fileContent);

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);

            // Слова с буквой 'n' / 'N': NEzHYMM, VAYYbnhDwTg, etujsEyNxkCsy, NtFbXoZ, sNnk, CMmHkUlnNoZen, nqrB
            string wait = "NEzHYMM VAYYbnhDwTg etujsEyNxkCsy NtFbXoZ sNnk CMmHkUlnNoZen nqrB";

            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}

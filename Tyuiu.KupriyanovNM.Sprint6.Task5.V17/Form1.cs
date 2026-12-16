using Tyuiu.KupriyanovNM.Sprint6.Task5.V17.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task5.V17
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        string path = @"C:\Users\User\source\repos\Tyuiu.KupriyanovNM.Sprint6\Tyuiu.KupriyanovNM.Sprint6.Task5.V17\bin\Debug\net8.0-windows\InPutFileTask5V17.txt";

        private string GetInputFilePath()
        {
            if (File.Exists(path))
            {
                return path;
            }

            string tempPath = Path.Combine(Path.GetTempPath(), "InPutFileTask5V17.txt");
            if (!File.Exists(tempPath))
            {
                string data = "-17\r\n0\r\n12\r\n-14,32\r\n5\r\n-7,84\r\n12,89\r\n-1,57\r\n-3,64\r\n-13,26\r\n-8,91\r\n-17,77\r\n35\r\n-9\r\n13,83\r\n12,76\r\n8,86\r\n0\r\n-1,49\r\n-7";
                File.WriteAllText(tempPath, data);
            }

            return tempPath;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            dataGridViewNums.ColumnCount = 2;
            dataGridViewNums.Columns[0].Width = 20;
            dataGridViewNums.Columns[1].Width = 50;

            this.chartDiag.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartDiag.ChartAreas[0].AxisY.Title = "Ось Y";

            chartDiag.Series[0].Points.Clear();
            dataGridViewNums.Rows.Clear();

            string currentPath = GetInputFilePath();
            double[] numsMass = ds.LoadFromDataFile(currentPath);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiag.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = GetInputFilePath();
            txt.Start();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИБКСб-26-1 Куприянов Никита Максимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
}

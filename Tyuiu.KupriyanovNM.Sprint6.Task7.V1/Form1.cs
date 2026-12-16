using Tyuiu.KupriyanovNM.Sprint6.Task7.V1.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task7.V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string openFilePath;
        int rows;
        int columns;

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int rRows = lines.Length;
            int rColumns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rRows, rColumns];

            for (int r = 0; r < rRows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < rColumns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();
            openFilePath = openFileDialogTask.FileName;

            if (!string.IsNullOrEmpty(openFilePath))
            {
                int[,] arrayValues = LoadFromFileData(openFilePath);

                rows = arrayValues.GetUpperBound(0) + 1;
                columns = arrayValues.Length / rows;

                dataGridViewInMatrix.ColumnCount = columns;
                dataGridViewInMatrix.RowCount = rows;
                dataGridViewOutMatrix.ColumnCount = columns;
                dataGridViewOutMatrix.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewInMatrix.Columns[i].Width = 25;
                    dataGridViewOutMatrix.Columns[i].Width = 25;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewInMatrix.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOutMatrix.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile.Enabled = true;
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogMatrix.ShowDialog();

            string path = saveFileDialogMatrix.FileName;

            if (!string.IsNullOrEmpty(path))
            {
                FileInfo fileInfo = new FileInfo(path);
                if (fileInfo.Exists)
                {
                    File.Delete(path);
                }

                int rRows = dataGridViewOutMatrix.RowCount;
                int rColumns = dataGridViewOutMatrix.ColumnCount;

                string str = "";

                for (int i = 0; i < rRows; i++)
                {
                    for (int j = 0; j < rColumns; j++)
                    {
                        if (j != rColumns - 1)
                        {
                            str = str + dataGridViewOutMatrix.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewOutMatrix.Rows[i].Cells[j].Value;
                        }
                    }

                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИБКСб-26-1 Куприянов Никита Максимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
}

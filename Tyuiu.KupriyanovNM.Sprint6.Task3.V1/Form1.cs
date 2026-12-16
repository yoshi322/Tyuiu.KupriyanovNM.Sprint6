using Tyuiu.KupriyanovNM.Sprint6.Task3.V1.Lib;
namespace Tyuiu.KupriyanovNM.Sprint6.Task3.V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5] {
            { 25,  20,  28,   2,   6 },
            { 19,   9,  18,  -7,  24 },
            { 21,  16,   5,  -7,  -8 },
            { 30, -13,   1, -15,   2 },
            { 31,   9,  -3,  -9, -18 }
        };

        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;

            dataGridViewMatrix.ColumnCount = columns;
            dataGridViewMatrix.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 35;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] resMtrx = ds.Calculate(mtrx);

            int rows = resMtrx.GetUpperBound(0) + 1;
            int columns = resMtrx.Length / rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(resMtrx[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИБКСб-26-1 Куприянов Никита Максимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

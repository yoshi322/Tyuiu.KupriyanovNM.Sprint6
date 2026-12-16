using Tyuiu.KupriyanovNM.Sprint6.Task6.V18.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace Tyuiu.KupriyanovNM.Sprint6.Task6.V18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();
            openFilePath = openFileDialogTask.FileName;

            if (!string.IsNullOrEmpty(openFilePath))
            {
                textBoxIn.Text = File.ReadAllText(openFilePath);
                groupBoxIn.Text = groupBoxIn.Text + " " + openFileDialogTask.FileName;
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            textBoxOut.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИБКСб-26-1 Куприянов Никита Максимович", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

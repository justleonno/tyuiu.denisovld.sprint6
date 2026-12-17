using tyuiu.denisovld.sprint6.Task6.V4.Lib;
namespace tyuiu.denisovld.sprint6.Task6.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string openFilePath;

        private void buttonSave_DLD_Click(object sender, EventArgs e)
        {
            textBoxDone_DLD.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonAbout_DLD_Click(Object sender, EventArgs e)
        {
            FormAbout formabout = new FormAbout();
            formabout.ShowDialog();
        }

        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogTask6_DLD.ShowDialog();
                openFilePath = openFileDialogTask6_DLD.FileName;
                textBoxInitial_DLD.Text = File.ReadAllText(openFilePath);
                groupBoxDown_DLD.Text = groupBoxDown_DLD.Text + " " + openFileDialogTask6_DLD.FileName;
                buttonSave_DLD.Enabled = true;
            }
            catch { MessageBox.Show("Вы не выбрали файл!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
           

    }
}

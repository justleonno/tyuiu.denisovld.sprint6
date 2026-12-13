using tyuiu.denisovld.sprint6.Task4.V2.Lib;
namespace tyuiu.denisovld.sprint6.Task4.V2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStart_DLD.Text);
                int stop = Convert.ToInt32(textBoxStop_DLD.Text);

                int len = ds.GetMassFunction(start, stop).Length;
                double[] lol = new double[len];
                lol = ds.GetMassFunction(start, stop);

                this.chartTask4_DLD.ChartAreas[0].AxisX.Title = "X axis";
                this.chartTask4_DLD.ChartAreas[0].AxisY.Title = "Y axis";

                textBoxResult_DLD.Text = "";

                chartTask4_DLD.Series[0].Points.Clear();

                for (int i = 0; i < len; i++)
                {
                    this.chartTask4_DLD.Series[0].Points.AddXY(start, lol[i]);
                    textBoxResult_DLD.AppendText(lol[i] + Environment.NewLine);
                    start++;
                }
            }
            catch { MessageBox.Show("Incorrect Parameters", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void buttonDunno_DLD_Click(object sender, EventArgs e)
        {
            string pathe = Path.Combine(Path.GetTempPath(), "OutputChartTask4.txt");
            File.WriteAllText(pathe, textBoxResult_DLD.Text);
            DialogResult dialogResult = MessageBox.Show("Файл " + pathe  + " успешно сохранен! Хотите его открыть?", "Успех", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                System.Diagnostics.Process txt = new System.Diagnostics.Process();
                txt.StartInfo.FileName = "notepad.exe";
                txt.StartInfo.Arguments = pathe;
                txt.Start();
            }
        }
    }
}

using Microsoft.VisualBasic.Logging;
using tyuiu.denisovld.sprint6.Task5.V15.Lib;
namespace tyuiu.denisovld.sprint6.Task5.V15
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V15.txt";
        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {

            dataGridViewFunction_DLD.ColumnCount = 2;
            dataGridViewFunction_DLD.Columns[0].Width = 20;
            dataGridViewFunction_DLD.Columns[1].Width = 50;
            this.chartResult_DLD.ChartAreas[0].AxisX.Title = "X axis";
            this.chartResult_DLD.ChartAreas[0].AxisY.Title = "Y axis";



            chartResult_DLD.Series[0].Points.Clear();

            double[] lol = new double[ds.LoadFromDataFile(path).Length];
            lol = ds.LoadFromDataFile(path);

            for (int i = 0; i < lol.Length; i++)
            {
                dataGridViewFunction_DLD.Rows.Add(i, lol[i]);
                chartResult_DLD.Series[0].Points.AddXY(i, lol[i]);
            }
        }

        private void buttonSave_DLD_Click(object sender, EventArgs e)
        {

            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();

        }
    }
}

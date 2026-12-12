using System.Drawing.Text;
using tyuiu.denisovld.sprint6.Task1.V20.Lib;
namespace tyuiu.denisovld.sprint6.Task1.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void buttonResulttask1_DLD_Click(object sender, EventArgs e) 
            {
            try
            {
                int start = Convert.ToInt32(textBoxStartTask1_DLD.Text);
                int stop = Convert.ToInt32(textBoxStopTask1_DLD.Text);
                string lol;
                int len = ds.GetMassFunction(start, stop).Length;
                double[] valuearray;
                valuearray = new double[len];
                valuearray = ds.GetMassFunction(start, stop);
                textBoxResultTask1_DLD.AppendText("*         X       *        f(x)      *" + Environment.NewLine);
                for (int i = 0; i <= len -1; i++)
                {
                    lol = string.Format("*      {0, 5:d}      *     {1, 5:f2}     *", start, valuearray[i]);
                    textBoxResultTask1_DLD.AppendText(lol + Environment.NewLine);
                    start++;
                }
            }
            catch { MessageBox.Show("Incorrect Parameters", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            }
        }
    }


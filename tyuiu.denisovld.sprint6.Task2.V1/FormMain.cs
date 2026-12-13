using System.Linq.Expressions;
using tyuiu.denisovld.sprint6.Task2.V1.Lib;
namespace tyuiu.denisovld.sprint6.Task2.V1
{
    public partial class FormMain_DLD : Form
    {
        public FormMain_DLD()
        {
            InitializeComponent();
        }
        
        DataService ds = new DataService();
        private void FormMain_Load(object sender, EventArgs e)
        {

        }
        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {
            try
            {
                int start = Convert.ToInt32(textBoxStart_DLD.Text);
                int stop = Convert.ToInt32(textBoxStop_DLD.Text);
                int len = ds.GetMassFunction(start, stop).Length;
                double[] lol;
                lol = ds.GetMassFunction(start, stop);
                for (int i = 0; i < len; i++)
                {
                    this.dataGridViewTask_DLD.Rows.Add(Convert.ToString(start), Convert.ToString(lol[i]));
                    start++;


                }
            }
            catch
            {
                MessageBox.Show("Incorrect Parameters", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}

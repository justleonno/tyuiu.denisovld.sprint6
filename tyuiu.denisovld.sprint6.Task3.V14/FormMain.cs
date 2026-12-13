using tyuiu.denisovld.sprint6.Task3.V14.Lib;
namespace tyuiu.denisovld.sprint6.Task3.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load; 
        }
        DataService ds = new DataService();
        int[,] lol = new int[5, 5] {

            { 1, 4, -5, -12,  -8 },

            { -7, -20,  11, -13, 6 },

            { 2, -12,  1, -12, 3 },

            { -1, -7, -20, -6,  17 },

            { -3, 3, 2,  13, -17 } };
        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = lol.GetLength(0);
            int cols = lol.Length / rows;
            dataGridViewTask3_DLD.RowCount = rows;
            dataGridViewTask3_DLD.ColumnCount = cols;

            for (int i = 0; i < cols; i++)
            {
                dataGridViewTask3_DLD.Columns[i].Width = 25;
            }
            for (int i = 0;i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewTask3_DLD.Rows[i].Cells[j].Value = lol[i,j];
                }
            }
        }
        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {
            int[,] kek = ds.Calculate(lol);
            int rows = kek.GetLength(0);
            int cols = kek.Length / rows;
            dataGridViewResult_DLD.RowCount = rows;
            dataGridViewResult_DLD.ColumnCount = cols;

            for (int i = 0; i < cols; i++)
            {
                dataGridViewResult_DLD.Columns[i].Width = 25;
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewResult_DLD.Rows[i].Cells[j].Value = kek[i, j];
                }
            }
        }
    }
}

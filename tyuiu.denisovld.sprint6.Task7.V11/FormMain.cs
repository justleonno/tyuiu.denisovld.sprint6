using System.Security.AccessControl;
using tyuiu.denisovld.sprint6.Task7.V11.Lib;
namespace tyuiu.denisovld.sprint6.Task7.V11
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

        }

        static int rows;
        static int cols;
        static string openfilepath;
        DataService ds = new DataService();

        public static int[,] LoadFromFile(string filepath)
        {
            string filedata = File.ReadAllText(filepath);
            filedata = filedata.Replace('\n', '\r');
            string[] lines = filedata.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            cols = lines[0].Split(';').Length;
            int[,] values = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < cols; c++)
                {
                    values[r, c] = Convert.ToInt32(line_r[c]);
                }    
            }
            return values;
        }

        private void buttonDone_DLD_Click(object sender, EventArgs e)
        {
            int[,] values = new int[rows, cols];
            values = ds.GetMatrix(openfilepath);
            for (int r = 0;r < rows; r++)
            {
                for (int c = 0; c < cols;c++)
                {
                    dataGridViewDone_DLD.Rows[r].Cells[c].Value = values[r, c];
                }
            }
            buttonSave_DLD.Enabled = true;
        }

        private void buttonSave_DLD_Click(object sender, EventArgs e)
        {
            saveFileDialogTask7_DLD.FileName = "OutPutFileTask7.csv";
            saveFileDialogTask7_DLD.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialogTask7_DLD.ShowDialog();
            string path = saveFileDialogTask7_DLD.FileName;
            FileInfo fileinfo = new FileInfo(path);
            bool fexists = fileinfo.Exists;

            if (fexists) { File.Delete(path); }

            int rows = dataGridViewDone_DLD.RowCount;
            int cols = dataGridViewDone_DLD.ColumnCount;
            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (j != cols - 1)
                    {
                        str = str + dataGridViewDone_DLD.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewDone_DLD.Rows[i].Cells[j].Value;
                    }
                }
                File.AppendAllText(path, str + Environment.NewLine);
                str = "";
            }

        }
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialogTask7_DLD.ShowDialog();
            openfilepath = openFileDialogTask7_DLD.FileName;
            int[,] data = new int[rows, cols];
            data = LoadFromFile(openfilepath) ;

            dataGridViewInitial_DLD.RowCount = rows;
            dataGridViewInitial_DLD.ColumnCount = cols;
            dataGridViewDone_DLD.RowCount = rows;
            dataGridViewDone_DLD.ColumnCount = cols;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewInitial_DLD.Rows[i].Cells[j].Value = data[i, j];
                }
            }
            data = ds.GetMatrix(openfilepath);
            buttonDone_DLD.Enabled = true;

        }
    }
}

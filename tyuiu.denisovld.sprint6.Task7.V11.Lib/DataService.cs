using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task7.V11.Lib
{
    public class DataService : ISprint6Task7V11
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path)
                                 .Where(line => !string.IsNullOrWhiteSpace(line))
                                 .ToArray();

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }
            for (int i = 0; i < rows; i++)
            {
                if (matrix[5, i] < 0)
                {
                    matrix[5, i] = 9;
                }
            }
            return matrix;
        }
    }
}

using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task3.V14.Lib
{
    public class DataService : ISprint6Task3V14
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] res = matrix;
            int rows = matrix.GetLength(0);
            int cols = matrix.Length / rows;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if ((res[i, j] % 2 == 0) && (i == 1))
                    {
                        res[i, j] = 0;
                    }
                }
            }
            return res;
        }
    }
}

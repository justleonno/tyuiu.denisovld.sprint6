
using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task1.V20.Lib
{
    public class DataService : ISprint6Task1V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[] { -5, -4, -3, -2, -1, 0, 1, 2, 3, 4, 5 };
            int count = 0;
            for (int i = startValue; i < stopValue + 1; i++)
            {
                if ((Math.Cos(i) - 2 * i) != 0)
                {
                    double f = ((double)(2 * i - 3) / (double)(Math.Cos(i) - 2 * i)) + 5*i - Math.Sin(i);
                    result[count] = Math.Round(f, 2);
                    count++;
                }
                else
                {
                    result[count] = 0;
                    count++;
                }
            }
            return result;
        }
    }
}

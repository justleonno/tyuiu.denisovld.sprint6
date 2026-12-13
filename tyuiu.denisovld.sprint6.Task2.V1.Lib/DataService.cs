using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task2.V1.Lib
{
    public class DataService : ISprint6Task2V1
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[Math.Abs(startValue - stopValue) + 1];
            int count = 0;
            for (int i = startValue; i < stopValue + 1; i++)
            {
                if ((2 - 2 * i) != 0)
                {
                    double f = (Math.Cos(i) + (Math.Sin(i) / (2 - 2 * i)) - 4 * i);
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


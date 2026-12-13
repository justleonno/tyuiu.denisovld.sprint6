using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task4.V2.Lib
{
    public class DataService : ISprint6Task4V2
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[Math.Abs(startValue - stopValue) + 1];
            int count = 0;
            for (int i = startValue; i < stopValue + 1; i++)
            {
                if ((i - 0.7) != 0)
                {
                    double f = ((Math.Cos(i) / (i - 0.7)) - Math.Sin(i) * 12 * i + 2);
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

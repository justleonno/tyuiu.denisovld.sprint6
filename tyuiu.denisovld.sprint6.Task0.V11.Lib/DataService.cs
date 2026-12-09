using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task0.V11.Lib
{
    public class DataService : ISprint6Task0V11
    {
        public double Calculate(int x)
        {
            double f = 1.6 * (double)Math.Pow(x, 3) - 2.1 * (double)Math.Pow(x, 2) + (double)7 * x;
            f = Math.Round(f, 3);
            return f;
        }
    }
}

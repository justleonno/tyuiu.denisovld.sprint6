using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task5.V15.Lib
{
    public class DataService : ISprint6Task5V15
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lol = File.ReadAllLines(path);
            List<double> kek = new List<double>();
            for (int i = 0; i < lol.Length -1; i++)
            {
                if ((Convert.ToDouble(lol[i]) >= 2) && (Convert.ToDouble(lol[i]) <= 7))
                {
                    kek.Add((Convert.ToDouble(lol[i])));
                }
            }
            return kek.ToArray();
        }
    }
}

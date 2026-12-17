using tyuiu.cources.programming.interfaces.Sprint6;
namespace tyuiu.denisovld.sprint6.Task6.V4.Lib
{
    public class DataService : ISprint6Task6V4
    {
        public string CollectTextFromFile(string path)
        {
            char nen = 'n';
            string lol = File.ReadAllText(path);
            string res = "";

            List<string> kek = lol.Split(' ', '\n').ToList();
            for (int i = 0; i < kek.Count; i++)
            {
                if (kek[i].Contains(nen))
                {
                    res += kek[i] + " ";
                }
            }
            return res.Trim();



        }
    }
}

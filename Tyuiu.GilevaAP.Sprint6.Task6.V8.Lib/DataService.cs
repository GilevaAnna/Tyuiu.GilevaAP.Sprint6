using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;
namespace Tyuiu.GilevaAP.Sprint6.Task6.V8.Lib
{
    public class DataService : ISprint6Task6V8
    {
        public string CollectTextFromFile(string path)
        {
            string resstr = "";
            string fileContent = File.ReadAllText(path);
            char[] seporate = new char[] { ' ', '\n', '\r', '\t' };
            string[] words = fileContent.Split(seporate, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (word.Contains('z'))
                {
                    resstr += word + " ";
                }
            }
            return resstr.Trim();
        }
    }
}

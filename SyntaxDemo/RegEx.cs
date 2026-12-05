using System.Text.RegularExpressions;

namespace SyntaxDemo
{
    public class RegEx
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            RegEx.MatchFunction();
        }
        public static void MatchFunction()
        {
            
            Console.WriteLine(Regex.IsMatch("123", "123"));
        }
    }
}

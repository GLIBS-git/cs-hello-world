using System.Collections;

namespace SyntaxDemo
{
    public class CollectionsDemo
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            CollectionsDemo.Dict();
        }
        public static void Dict()
        {
            Console.WriteLine("====== Dictionary ======");
            Dictionary<int, string> d1 = new Dictionary<int, string>();
            Dictionary<int, string> d2 = new Dictionary<int, string>(){[1] = "One", [2] = "Two"};
            Dictionary<int, string> d3 = new Dictionary<int, string>(){{1, "One"}, {2, "Two"}};
            Dictionary<int, string> d4 = [];
            Dictionary<int, string> d5 = [];
            Dictionary<int, string> d6 = new(){[1] = "One", [2] = "Two"};
            Dictionary<int, string> d7 = new(){{1, "One"}, {2, "Two"}};
        }
    }
}

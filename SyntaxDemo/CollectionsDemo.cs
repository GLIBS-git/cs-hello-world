using System.Collections;

namespace SyntaxDemo
{
    public class CollectionsDemo
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            //CollectionsDemo.Dict();
            CollectionsDemo.Dict2();
        }
        public static void Dict()
        {
            Console.WriteLine("====== Init dictionary ======");
            Dictionary<int, string> d1 = new Dictionary<int, string>();
            Dictionary<int, string> d2 = new Dictionary<int, string>(){[1] = "One", [2] = "Two"};
            Dictionary<int, string> d3 = new Dictionary<int, string>(){{1, "One"}, {2, "Two"}};
            Dictionary<int, string> d4 = [];
            Dictionary<int, string> d5 = [];
            Dictionary<int, string> d6 = new(){[1] = "One", [2] = "Two"};
            Dictionary<int, string> d7 = new(){{1, "One"}, {2, "Two"}};
            Console.WriteLine("====== Dictionary get data ======");
            Dictionary<int, string> d8 = new(){{1, "One"}, {2, "Two"}, {3, "Three"}, {4, "Four"}, {5, "Five"}};
            Console.WriteLine($"d8.Count: {d8.Count}"); // d8.Count: 5
            Console.WriteLine($"d8[3]: {d8[3]}"); // d8[3]: Three
            d8[3] = "Three (updated)";
            Console.WriteLine($"d8[3]: {d8[3]}"); // d8[3]: Three (updated)
            //Console.WriteLine(d8[9]); // This will throw the KeyNotFoundException exception
        }
        public static void Dict2()
        {
            Console.WriteLine("====== Test ======");
            Dictionary<string, string> d9 = new(){{"A", "One"}, {"B", "Two"}, {"C", "Three"}, {"D", "Four"}, {"E", "Five"}};
            Console.WriteLine(d9.Values.ToArray()[1]); // Two
            Console.WriteLine(d9.Keys.ToArray()[1]); // B
        }
    }
}

using System.Collections;

namespace SyntaxDemo
{
    public class CollectionsDemo
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            //CollectionsDemo.Dict();
            //CollectionsDemo.DictInit();
            CollectionsDemo.DictGet();
            //CollectionsDemo.DictTest();
        }
        public static void DictInit()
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
        public class MyString
        {
            public string Value { get; set; }
            //public MyString(string value) { Value = value; }
            public MyString(string value) => Value = value;
        }
        public static void DictGet()
        {
            Console.WriteLine("====== Get values from the dictionary ======");
            Dictionary<int, string> d1 = new(){{1, "One"}, {2, "Two"}, {3, "Three"}, {4, "Four"}, {5, "Five"}};
            Console.WriteLine(d1.ContainsKey(3)); // True
            Console.WriteLine(d1.ContainsKey(9)); // False
            Console.WriteLine(d1.GetValueOrDefault(3)); // Three
            Console.WriteLine(d1.GetValueOrDefault(9)); // 
            Console.WriteLine(d1.GetValueOrDefault(9, "<default_value>")); // <default_value>
            d1.TryGetValue(3, out string? v1);
            Console.WriteLine(v1); // Three
            d1.TryGetValue(9, out string? v2);
            Console.WriteLine(v2); // 
            if (!d1.TryGetValue(9, out string? v3)) v3 = "<default_value>";
            Console.WriteLine(v3); // <default_value>
            if (!d1.TryGetValue(6, out string? v4)) d1[6] = "Six";
            Console.WriteLine(v4); // 
            Dictionary<int, string> d2 = new();
            string s0 = "0"; // Immutable string
            d2[0] = s0;
            s0 = "Zero"; // Like string s0 = new string(){"Zero"}; // New reference to the string object, but not changing the original string object
            Console.WriteLine(d2[0]); // 0
            d2[0] = s0;
            Dictionary<int, MyString> d3 = new();
            MyString ms0 = new MyString("0"); // Mutable object
            d3[0] = ms0;
            Console.WriteLine(d3[0].Value); // 0
            ms0.Value = "Zero"; // Changing the original object
            Console.WriteLine(d3[0].Value); // Zero
        }
        public static void DictTest()
        {
            Console.WriteLine("====== Test ======");
            Dictionary<string, string> d9 = new(){{"A", "One"}, {"B", "Two"}, {"C", "Three"}, {"D", "Four"}, {"E", "Five"}};
            Console.WriteLine(d9.Values.ToArray()[1]); // Two
            Console.WriteLine(d9.Keys.ToArray()[1]); // B
        }
    }
}

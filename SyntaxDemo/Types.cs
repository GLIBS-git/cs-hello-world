namespace SyntaxDemo
{
    public class Types
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            Types.NumberLiterals();
            //Types.StringFormatting();
            //Types.StringLiterals();
        }
        public static void NumberLiterals()
        {
            Console.WriteLine(0b1100); // 12
            Console.WriteLine(0b_0000_1110); // 14
            Console.WriteLine(0b00001111); // 15
            Console.WriteLine(0xFF); // 255
        }
        public static void StringFormatting()
        {
            Console.WriteLine("Test text!"); // Test text!
            Console.WriteLine($"1 + 1 = {1 + 1}"); // 1 + 1 = 2
            int a = 2;
            int b = 3;
            Console.WriteLine($"{a} + {b} = {a + b}"); // 2 + 3 = 5
            Console.WriteLine($"{14:D4}"); // 0014
            Console.WriteLine($"{14.123:F2}"); // 14.12
            Console.WriteLine(Convert.ToString(0b1100, 2)); // 1100
            Console.WriteLine(Convert.ToString(12, 2)); // 1100
            Console.WriteLine($"{12:X2}"); // 0C
            Console.WriteLine($"{12:X4}"); // 000C
        }
        public static void StringLiterals()
        {
            Console.WriteLine("====== String literals ======");
            // string s = "String: C:\python\name.txt"; // This will not compile because of the unrecognized escape sequence \p
            string s = @"Raw string: C:\python\name.txt"; // \ does not work as escape symbol
            Console.WriteLine(s); // Raw string: C:\python\name.txt          
            s = @"Multiline text not comfortable 1!
Multiline text not comfortable 2!";
            Console.WriteLine(s); // Multiline text not comfortable 1!
                                  // Multiline text not comfortable 2!
            s = """
                Multiline text more comfortable 1!
                Multiline text more comfortable 2!
                """;
            Console.WriteLine(s); // Multiline text more comfortable 1!
                                  // Multiline text more comfortable 2!
        } 
    }
}

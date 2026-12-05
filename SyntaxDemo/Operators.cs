namespace SyntaxDemo
{
    public class Operators
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            Operators.Bitwise();
        }
        public static void Bitwise()
        {
            Console.WriteLine("==== Bitwise operations: ====");
            Console.WriteLine(Convert.ToString(0b1010 & 0b0010, 2)); // 10
            Console.WriteLine(Convert.ToString(0b1010 | 0b0100, 2)); // 1110
            Console.WriteLine(Convert.ToString(0b1010 ^ 0b0010, 2)); // 1000
            Console.WriteLine(Convert.ToString(0b1010 << 2, 2)); // 101000
            Console.WriteLine(Convert.ToString(0b1010 >> 2, 2)); // 10
        }
    }
}

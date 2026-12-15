namespace SyntaxDemo
{
    public class Operators
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            //Operators.Assignment();
            Operators.Bitwise();
        }
        public static void Assignment()
        {
            Console.WriteLine("==== Assignment operations: ====");
            int a = 5;
            a += 3; // a = a + 3
            Console.WriteLine(a); // 8
            int x;
            int y = x = 10; // y = 10, y = x
            Console.WriteLine(x); // 10
            Console.WriteLine(y); // 10
            int b, c;
            Console.WriteLine(b = c = 20); // 20
            Console.WriteLine(b); // 20
            Console.WriteLine(c); // 20
        }
        public static void Bitwise()
        {
            Console.WriteLine("==== Bitwise operations: ====");
            Console.WriteLine(Convert.ToString(0b1010 & 0b0010, 2)); // 10
            Console.WriteLine(Convert.ToString(0b1010 | 0b0100, 2)); // 1110
            Console.WriteLine(Convert.ToString(0b1010 ^ 0b0010, 2)); // 1000
            Console.WriteLine(Convert.ToString(0b1010 << 2, 2)); // 101000
            Console.WriteLine(Convert.ToString(0b1010 >> 2, 2)); // 10
            Console.WriteLine("==== Left shifting circling: ====");
            Console.WriteLine(Convert.ToString(1U, 2)); // 1
            Console.WriteLine(Convert.ToString(1U << 1, 2)); // 10
            Console.WriteLine(Convert.ToString(1U << 30, 2)); // 1000000000000000000000000000000
            Console.WriteLine(Convert.ToString(1U << 31, 2)); // 10000000000000000000000000000000
            Console.WriteLine(Convert.ToString(1U << 32, 2)); // 1
            Console.WriteLine(Convert.ToString(1U >> 1, 2)); // 0
            Console.WriteLine(Convert.ToString(1U >> 2, 2)); // 0
            Console.WriteLine(Convert.ToString(0b10101010 & 0b00100010 & 0b11001010, 2)); // 10
        }
    }
}

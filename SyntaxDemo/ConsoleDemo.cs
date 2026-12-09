namespace SyntaxDemo
{
    public class ConsoleDemo
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            ConsoleDemo.ConsoleInput();
            //ConsoleDemo.Streams();
        }
        public static void ConsoleInput()
        {
            Console.WriteLine("==== Console input: ====");
            Console.Write("Enter your name: ");
            string? name = Console.ReadLine();
            Console.WriteLine($"Hello, {name}!");
        }
        public static void Streams()
        {
            Console.WriteLine("==== Streams: ====");
            Console.WriteLine("Hello world!"); // stdout (default)
            Console.Out.WriteLine("Out: Hello world!"); // stdout (explicit)
            Console.Error.WriteLine("Error: Hello world!"); // stderr
        }
    }
}

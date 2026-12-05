namespace SyntaxDemo
{
    public class YieldDemo
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            YieldDemo.Test_1();            
        }
        public static void Test_1()
        {
            Console.WriteLine("====== A-la the Python Range() function & the yield operator ======");
            IEnumerable<int> r1 = YieldDemo.A_la_py_range(10);
            foreach (int i in r1)
            {
                Console.WriteLine(i);
            }
        }        
        public static IEnumerable<int> A_la_py_range(int to)
        {
            for (int i = 0; i < to; i++)
            {
                yield return i;   
            }
        }
        public static IEnumerable<int> A_la_py_range(int from, int to)
        {
            for (int i = from; i < to; i++)
            {
                yield return i;   
            }
        }
        public static IEnumerable<int> A_la_py_range(int from, int to, int step)
        {
            for (int i = from; i < to; i += step)
            {
                yield return i;   
            }
        }
    }
}

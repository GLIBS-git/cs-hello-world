using System.Collections;

namespace SyntaxDemo
{
    public class Arrays
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            //Arrays.BitArrays();
            Arrays.CreateArrays();
        }
        public static void BitArrays()
        {
            Console.WriteLine("====== Bit arrays ======");
            BitArray ba1 = new BitArray(8); // 8 is length
            ba1[0] = false;
            ba1[1] = true;
            Console.WriteLine(ba1[0]);  // False         
            Console.WriteLine(ba1[1]);  // True         
            BitArray ba2 = new BitArray(8); // 8 is length
            ba2[0] = true;
            ba2[1] = true;
            Console.WriteLine(ba2[0]);  // True         
            Console.WriteLine(ba2[1]);  // True      
            //ba1.And(ba2); // ba1 = ba1 & ba2
            BitArray ba3 = new BitArray(ba2).And(ba1); // ba3 = ba1 & ba2 // ba1 & ba2 must be the same length or an exception will be thrown
            Console.WriteLine(ba3[0]);  // False    
            Console.WriteLine(ba3[1]);  // True    
            Console.WriteLine(ba2[0]);  // True         
            Console.WriteLine(ba2[1]);  // True      
            BitArray ba4 = new BitArray(new bool[] { true, false, true, false, true, false, true, false }); // 8 is length
            Console.WriteLine(ba4[0]);  // True         
            Console.WriteLine(ba4[1]);  // False      
            BitArray ba5 = new BitArray([ true, false, true, false, true, false, true, false ]); // 8 is length
            Console.WriteLine(ba5[0]);  // True         
            Console.WriteLine(ba5[1]);  // False
        }
        public static void CreateArrays()
        {
            Console.WriteLine("====== Arrays ======");
            int[] ints_1 = new int[]{};            
            int[] ints_2 = new int[]{1, 2, 3};            
            int[] ints_3 = [1, 2, 3];            
        }
    }
}

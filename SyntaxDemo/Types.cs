namespace SyntaxDemo
{
    public class Types
    {
        public static void Menu()
        {
            // Uncomment the test you want to run:
            //Types.BooleanType();
            //Types.Defaults();
            //Types.Nulls();
            //Types.NumericFunctions();
            Types.NumericLiterals();
            //Types.NumbersConversion();
            //Types.StringFormatting();
            //Types.StringFunctions();
            //Types.StringLiterals();
            //Types.Variables();
        }
        public static void BooleanType()
        {
            Console.WriteLine("====== Boolean types ======");
            bool t = true;
            bool f = false;
            Console.WriteLine(t); // True
            Console.WriteLine(f); // False
        }
        public static void Defaults()
        {
            Console.WriteLine("====== Defaults for different types ======");
            Console.WriteLine((int)default); // 0
            Console.WriteLine((double)default); // 0
            Console.WriteLine((decimal)default); // 0
            Console.WriteLine("|" + (string)default! + "|"); // ||
            Console.WriteLine(default(string) is null); // True
            Console.WriteLine(default(string[]) is null); // True
        }
        public static void Nulls()
        {
            Console.WriteLine("====== Nulls ======");
            string? s = null;
            Console.WriteLine(s ?? "Default value"); // Default value
            s ??= "Default value"; // if (s is null) s = "Default value";
            Console.WriteLine(s); // Default value
            
        }
        public static void NumericFunctions()
        {
            Console.WriteLine("====== Numeric functions ======");
            Console.WriteLine(double.Floor(123.11)); // 123
            Console.WriteLine(double.Ceiling(123.11)); // 124
        }
        public static void NumericLiterals()
        {
            Console.WriteLine("====== Numeric literals ======");
            Console.WriteLine(0b1100); // 12
            Console.WriteLine(0b_0000_1110); // 14
            Console.WriteLine(0b00001111); // 15
            Console.WriteLine(0xFF); // 255
            var i = 10; // 10
            Console.WriteLine(i.GetType()); // System.Int32
            Console.WriteLine(i.GetType().Name); // Int32
            var ui = 10U; // 10
            Console.WriteLine(ui.GetType()); // System.UInt32
            Console.WriteLine(ui.GetType().Name); // UInt32
            var l = 10L; // 10
            Console.WriteLine(l.GetType()); // System.Int64
            Console.WriteLine(l.GetType().Name); // Int64
            var ul = 10UL; // 10
            Console.WriteLine(ul.GetType()); // System.UInt64
            Console.WriteLine(ul.GetType().Name); // UInt64
            var f = 10.0f; // 10
            Console.WriteLine(f.GetType()); // Single  
            Console.WriteLine(f.GetType().Name); // Single  
            var d = 10.0; // 10
            Console.WriteLine(d.GetType()); // System.Double    
            Console.WriteLine(d.GetType().Name); // Double
            Console.WriteLine(10UL.GetType() == typeof(ulong)); // True
            Console.WriteLine(10UL.GetType() == typeof(long)); // False
            var d2 = 1.111D;
            Console.WriteLine(d2.GetType()); // System.Double    
            Console.WriteLine(d2.GetType().Name); // Double
            var m = 1.111M;
            Console.WriteLine(m.GetType()); // System.Decimal    
            Console.WriteLine(m.GetType().Name); // Decimal
            // _ is just for readability
            Console.WriteLine(10_000_000); // 10000000
            // short & ushort are not default types, so you need to cast them
            var s = (short)10; // 10
            Console.WriteLine(s.GetType()); // System.Int16
            Console.WriteLine(s.GetType().Name); // Int16
            var us = (ushort)10; // 10
            Console.WriteLine(us.GetType()); // System.UInt16
            Console.WriteLine(us.GetType().Name); // UInt16
            short s2 = (short)10; // 10
            Console.WriteLine(s2.GetType()); // System.Int16
            Console.WriteLine(s2.GetType().Name); // Int16
            ushort us2 = (ushort)10; // 10
            Console.WriteLine(us2.GetType()); // System.UInt16
            Console.WriteLine(us2.GetType().Name); // UInt16
        }
        public static void NumbersConversion()
        {
            Console.WriteLine("====== Number conversion ======");
            int i = 10;
            double d = (double)i;
            Console.WriteLine(i); // 10
            Console.WriteLine(d); // 10
            d = 10.5;
            i = (int)d;
            Console.WriteLine(d); // 10.5
            Console.WriteLine(i); // 10
        }
        public static void StringFormatting()
        {
            Console.WriteLine("====== String formatting ======");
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
            Console.WriteLine($"{2 * 2}"); // 4
            Console.WriteLine($"{{2}} * {{2}}"); // {2} * {2}
            Console.WriteLine(Convert.ToString(10, 2)); // 1010
        }
        public static void StringFunctions()
        {
            Console.WriteLine("====== String functions ======");
            string s = "Test string";
            Console.WriteLine(s.Length); // 11
            Console.WriteLine(s.ToUpper()); // TEST STRING
            Console.WriteLine(s.ToLower()); // test string
            Console.WriteLine(s.Contains("st")); // True
            Console.WriteLine(s.Contains("St")); // False
            Console.WriteLine(s.StartsWith("Te")); // True
            Console.WriteLine(s.EndsWith("ng")); // True
            Console.WriteLine(s.IndexOf("st")); // 2
            Console.WriteLine(s.IndexOf("St")); // -1
            Console.WriteLine(s[0]); // T
            Console.WriteLine(s[2..5]); // st
            Console.WriteLine(s[2..]); // st string
            Console.WriteLine(s[..6]); // Test s
            Console.WriteLine(s[^3..]); // ing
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
                                  //             Multiline text not comfortable 2!
            s = """
                Multiline text more comfortable 1!
                Multiline text more comfortable 2!
                "Test"
                """;
            Console.WriteLine(s); // Multiline text more comfortable 1!
                                  // Multiline text more comfortable 2!
                                  // "Test"
            Console.WriteLine("\x78"); // x
            Console.WriteLine("\x6C"); // l
            Console.WriteLine("\u0078"); // x
            Console.WriteLine("\u006C"); // l
        } 
        public static void Variables()
        {
            Console.WriteLine("====== Variables ======");
            const string SERV_ADDR = "TestSql";
            //SERV_ADDR = "123"; // Compiler error
            Console.WriteLine(SERV_ADDR);
            //readonly string DbName = "TestDb"; // Compiler error
        }
    }
}

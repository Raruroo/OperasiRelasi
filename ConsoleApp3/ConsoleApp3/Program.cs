using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Masukkan Nilai a : ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Masukkan Nilai b : ");
            int b = int.Parse(Console.ReadLine());

            int c = a + b;
            int d = a - b;
            int e = a * b;
            int f = a / b;

            Console.WriteLine();
            Console.WriteLine($"c = hasil pertambahan a + b adalah {c}");
            Console.WriteLine($"d = hasil pengurangan a - b adalah {d}");
            Console.WriteLine($"e = hasil perkalian a x b adalah {e}");
            Console.WriteLine($"f = hasil pembagian a : b adalah {f}");
            Console.WriteLine();

            Console.WriteLine($"maka c < e adalah {c < e}");
            Console.WriteLine($"maka c > e adalah {c > e}");
            Console.WriteLine($"maka d <= f adalah {d <= f}");
            Console.WriteLine($"maka d >= f adalah {d >= f}");
            Console.WriteLine($"maka c == e adalah {c == e}");
            Console.WriteLine($"maka d != f adalah {d != f}");

            Console.WriteLine("\nTekan Enter untuk keluar...");
            Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Refactory_60ExtractSubclass_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BEFORE REFACTORING: Extract Subclass ===");

            Employee e1 = new Employee("Alice", true);
            Employee e2 = new Employee("Bob", false);

            e1.PrintInfo();
            e2.PrintInfo();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}

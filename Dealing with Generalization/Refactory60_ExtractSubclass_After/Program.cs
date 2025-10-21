using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Refactory_60ExtractSubclass_After
{
    namespace ExtractSubclass_After
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("=== AFTER REFACTORING: Extract Subclass ===");

                Employee engineer = new Employee("Bob");
                Salesman salesman = new Salesman("Alice");

                engineer.PrintInfo();
                salesman.PrintInfo();

                Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
                Console.ReadKey();
            }
        }
    }
}

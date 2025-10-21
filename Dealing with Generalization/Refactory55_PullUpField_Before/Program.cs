using System;

namespace Refactory_65PullUpField_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BEFORE REFACTORING: Pull Up Field ===");

            FullTimeEmployee emp1 = new FullTimeEmployee("Alice", 5000);
            PartTimeEmployee emp2 = new PartTimeEmployee("Bob", 2000);

            emp1.ShowInfo();
            emp2.ShowInfo();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}

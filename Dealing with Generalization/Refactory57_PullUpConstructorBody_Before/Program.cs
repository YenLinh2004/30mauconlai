using System;

namespace Refactory_63PullUpConstructorBody_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BEFORE REFACTORING: Pull Up Constructor Body ===");

            Salesman s1 = new Salesman("Alice", 5000);
            Engineer e1 = new Engineer("Bob", 6000);

            s1.PrintInfo();
            e1.PrintInfo();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}

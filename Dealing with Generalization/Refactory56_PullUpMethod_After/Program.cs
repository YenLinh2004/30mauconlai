using System;

namespace Refactory_64PullUpMethod_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== AFTER REFACTORING: Pull Up Method ===");

            Salesman s1 = new Salesman("Alice", 5000);
            Engineer e1 = new Engineer("Bob", 6000);

            s1.PrintInfo();
            e1.PrintInfo();

            s1.CalculateAnnualBonus();
            e1.CalculateAnnualBonus();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}

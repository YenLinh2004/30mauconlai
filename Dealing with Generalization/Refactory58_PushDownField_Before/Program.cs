using System;

namespace Refactory_62PushDownField_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BEFORE REFACTORING: Push Down Field ===");

            Employee e1 = new Employee("Alice");
            Salesman s1 = new Salesman("Bob");

            e1.PrintInfo();
            s1.PrintInfo();

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}

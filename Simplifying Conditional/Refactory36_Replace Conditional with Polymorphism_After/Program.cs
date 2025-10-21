using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory36_Replace_Conditional_with_Polymorphism_After
{
    internal class Program
    {
        static void Main()
        {
            Bird european = new European();
            Bird african = new African(2);
            Bird norwegian = new NorwegianBlue(3, false);

            Console.WriteLine($"European speed: {european.GetSpeed()}");
            Console.WriteLine($"African speed: {african.GetSpeed()}");
            Console.WriteLine($"Norwegian Blue speed: {norwegian.GetSpeed()}");
        }
    }
}
